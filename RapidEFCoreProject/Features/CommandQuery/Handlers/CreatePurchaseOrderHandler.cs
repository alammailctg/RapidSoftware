using MediatR;
using RapidEFCoreProject.Features.CommandQuery.Commands;
using RapidEFCoreProject.Features.DataAccess;
using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;

namespace RapidEFCoreProject.Features.CommandQuery.Handlers
{
    public class CreatePurchaseOrderHandler : IRequestHandler<CreatePurchaseOrderCommand, int>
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

        public async Task<int> Handle(CreatePurchaseOrderCommand request, CancellationToken cancellationToken)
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
                PurchaseOrderDetails = new List<PurchaseOrderDetail>(),
                Histories = new List<PurchaseOrderHistory>()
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
                    detailDto.Browser!,
                    detailDto.Location!,
                    detailDto.DeviceIP!,
                    detailDto.DeviceName!,
                    detailDto.MapURL!,
                    detailDto.Latitude,
                    detailDto.Longitude,
                    detailDto.ExportMediaId,
                    detailDto.ExportMediaType,
                    detailDto.ExportMediaURL
                    
                );
            }




            await _purchaseOrderRepository.AddAsync(purchaseOrder);
            await _unitOfWork.SaveAsync(cancellationToken);

            return purchaseOrder.Id;
        }

    }
}
