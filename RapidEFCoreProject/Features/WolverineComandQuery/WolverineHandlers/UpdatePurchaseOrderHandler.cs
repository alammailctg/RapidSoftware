using MediatR;
using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;
using RapidEFCoreProject.Features.WolverineComandQuery.Commands;

namespace RapidEFCoreProject.Features.WolverineComandQuery.WolverineHandlers
{
    public class UpdatePurchaseOrderHandler
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IItemRepository _itemRepository;
        private readonly IUnitRepository _unitRepository;
        private readonly ISupplierRepository _supplierRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPurchaseOrderHistoryRepository _purchaseOrderHistoryRepository;

        public UpdatePurchaseOrderHandler(
            IPurchaseOrderRepository purchaseOrderRepository,
            IItemRepository itemRepository,
            IUnitRepository unitRepository,
            ISupplierRepository supplierRepository,
            IUnitOfWork unitOfWork,
            IPurchaseOrderHistoryRepository purchaseOrderHistoryRepository)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
            _itemRepository = itemRepository;
            _unitRepository = unitRepository;
            _supplierRepository = supplierRepository;
            _unitOfWork = unitOfWork;
            _purchaseOrderHistoryRepository = purchaseOrderHistoryRepository;
        }

        public async Task<int> Handle(UpdatePurchaseOrderCommand message, CancellationToken cancellationToken)
        {
            var request = message;

            var purchaseOrder = await _purchaseOrderRepository
                .GetByIdAsync(request.Id, p => p.PurchaseOrderDetails!);

            if (purchaseOrder == null)
                throw new Exception("Purchase order not found");

            // 🔹 Update master
            purchaseOrder.TenantId = request.TenantId;
            purchaseOrder.StatusTypeId = request.StatusTypeId;
            purchaseOrder.OrderType = request.OrderType;
            purchaseOrder.SupplierId = request.SupplierId;
            purchaseOrder.DocumentNumber = request.DocumentNumber;
            purchaseOrder.DocumentDate = request.DocumentDate;
            purchaseOrder.OrderNumber = request.OrderNumber;
            purchaseOrder.OrderDate = request.OrderDate;
            purchaseOrder.Notes = request.Notes;
            purchaseOrder.Subtotal = request.Subtotal;
            purchaseOrder.Discount = request.Discount;
            purchaseOrder.NetTotal = request.NetTotal;

            var detailDict = purchaseOrder.PurchaseOrderDetails!
                .ToDictionary(d => d.Id, d => d);

            var supplier = await _supplierRepository.GetByIdAsync(request.SupplierId)
                ?? throw new Exception("Supplier not found");

            foreach (var dto in request.PurchaseOrderDetails)
            {
                var item = await _itemRepository.GetByIdAsync(dto.ItemId)
                    ?? throw new Exception("Item not found");

                var unit = await _unitRepository.GetByIdAsync(dto.UnitId)
                    ?? throw new Exception("Unit not found");

                PurchaseOrderDetail detail;

                if (dto.Id > 0 && detailDict.TryGetValue(dto.Id, out var existing))
                {
                    existing.ItemId = item.Id;
                    existing.UnitId = unit.Id;
                    existing.Qty = dto.Qty;
                    existing.Cost = dto.Cost;
                    existing.Amount = dto.Amount;

                    detail = existing;
                }
                else
                {
                    detail = purchaseOrder.AddPurchaseOrderDetail(
                        item: item,
                        unit: unit,
                        qty: dto.Qty,
                        cost: dto.Cost,
                        amount: dto.Amount
                    );
                }

                var history = new PurchaseOrderHistory
                {
                    OrderId = purchaseOrder.Id,
                    PurchaseOrder = purchaseOrder,
                    SupplierId = supplier.Id,
                    DocumentNumber = purchaseOrder.DocumentNumber,
                    DocumentDate = purchaseOrder.DocumentDate,
                    OrderNumber = purchaseOrder.OrderNumber,
                    Notes = purchaseOrder.Notes,
                    Subtotal = purchaseOrder.Subtotal,
                    Discount = purchaseOrder.Discount,
                    NetTotal = purchaseOrder.NetTotal,
                    OrderDate = purchaseOrder.OrderDate,
                    ItemId = item.Id,
                    UnitId = unit.Id,
                    OrderType = dto.OrderType,
                    Qty = dto.Qty,
                    Cost = dto.Cost,
                    Amount = dto.Amount,
                    ActionTypeId = dto.ActionTypeId,
                    ActionBy = dto.ActionBy,
                    Browser = dto.Browser!,
                    Location = dto.Location!,
                    DeviceIP = dto.DeviceIP!,
                    DeviceName = dto.DeviceName!,
                    MapURL = dto.MapURL!,
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude,
                    ExportMediaId = dto.ExportMediaId,
                    ExportMediaType = dto.ExportMediaType,
                    ExportMediaURL = dto.ExportMediaURL
                };

                await _purchaseOrderHistoryRepository.AddAsync(history);
            }

            bool isUpdated = await _purchaseOrderRepository
                .UpdatePurchaseOrderAsync(request.Id, purchaseOrder);

            if (!isUpdated)
                throw new Exception("Purchase order update failed");

            await _unitOfWork.SaveAsync(cancellationToken);

            return purchaseOrder.Id;
        }

    }

}
