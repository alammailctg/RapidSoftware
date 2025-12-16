using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;
using RapidEFCoreProject.Features.WolverineComandQuery.Commands;

namespace RapidEFCoreProject.Features.WolverineComandQuery.WolverineHandlers
{
    public class CreatePurchaseOrderHandler
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IItemRepository _itemRepository;
        private readonly IUnitRepository _unitRepository;
        private readonly ISupplierRepository _supplierRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreatePurchaseOrderHandler(
            IPurchaseOrderRepository purchaseOrderRepository,
            IItemRepository itemRepository,
            IUnitRepository unitRepository,
            ISupplierRepository supplierRepository,
            IUnitOfWork unitOfWork)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
            _itemRepository = itemRepository;
            _unitRepository = unitRepository;
            _supplierRepository = supplierRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(CreatePurchaseOrderCommand request)
        {
            var purchaseOrder = new PurchaseOrder
            {
                TenantId = request.TenantId,
                StatusTypeId = request.StatusTypeId,
                OrderType = request.OrderType,
                SupplierId = request.SupplierId,
                DocumentNumber = request.DocumentNumber,
                DocumentDate = request.DocumentDate,
                OrderNumber = request.OrderNumber,
                OrderDate = request.OrderDate,
                Notes = request.Notes,
                Subtotal = request.Subtotal,
                Discount = request.Discount,
                NetTotal = request.NetTotal,
            };

            var supplier = await _supplierRepository.GetByIdAsync(request.SupplierId)
                           ?? throw new Exception("Supplier not found");

            foreach (var detailDto in request.PurchaseOrderDetails)
            {
                var item = await _itemRepository.GetByIdAsync(detailDto.ItemId)
                           ?? throw new Exception("Item not found");

                var unit = await _unitRepository.GetByIdAsync(detailDto.UnitId)
                           ?? throw new Exception("Unit not found");

                purchaseOrder.AddPurchaseOrderDetail(item, unit, detailDto.Qty, detailDto.Cost, detailDto.Amount);

                purchaseOrder.AddPurchaseOrderHistory(
                    supplier,
                    item,
                    unit,
                    detailDto.OrderType,
                    qty: detailDto.Qty,
                    cost: detailDto.Cost,
                    amount: detailDto.Amount,
                    detailDto.ActionTypeId,
                    detailDto.ActionBy,
                    detailDto.Browser ?? string.Empty,
                    detailDto.Location ?? string.Empty,
                    detailDto.DeviceIP ?? string.Empty,
                    detailDto.DeviceName ?? string.Empty,
                    detailDto.MapURL ?? string.Empty,
                    detailDto.Latitude,
                    detailDto.Longitude,
                    detailDto.ExportMediaId,
                    detailDto.ExportMediaType,
                    detailDto.ExportMediaURL

                );
            }

            await _purchaseOrderRepository.AddAsync(purchaseOrder);
            await _unitOfWork.SaveAsync();

            return purchaseOrder.Id;
        }
    }

}
