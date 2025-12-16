using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RapidEFCoreProject.Features.CommandQuery.Commands;
using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;
using System.Linq;

namespace RapidEFCoreProject.Features.CommandQuery.Handlers
{
    public class UpdatePurchaseOrderHandler
     : IRequestHandler<UpdatePurchaseOrderCommand, int>
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IItemRepository _itemRepository;
        private readonly IUnitRepository _unitRepository;
        private readonly ISupplierRepository _supplierRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdatePurchaseOrderHandler(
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

        public async Task<int> Handle(
            UpdatePurchaseOrderCommand request,
            CancellationToken cancellationToken)
        {
            var purchaseOrder = await _purchaseOrderRepository
                .GetByIdAsync(
                    request.Id,
                    p => p.PurchaseOrderDetails!,
                    p => p.Histories!);

            if (purchaseOrder == null)
                throw new Exception("Purchase order not found");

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

                purchaseOrder.AddPurchaseOrderHistory(
                    supplier: supplier,
                    item: item,
                    unit: unit,
                    orderType: dto.OrderType,
                    qty: dto.Qty,
                    cost: dto.Cost,
                    amount: dto.Amount,
                    actionTypeId: dto.ActionTypeId,
                    actionBy: dto.ActionBy,
                    browser: dto.Browser! ,
                    location: dto.Location!,
                    deviceIP: dto.DeviceIP!,
                    deviceName: dto.DeviceName!,
                    mapURL: dto.MapURL!,
                    latitude: dto.Latitude,
                    longitude: dto.Longitude,
                    exportMediaId: dto.ExportMediaId,
                    exportMediaType: dto.ExportMediaType,
                    exportMediaURL: dto.ExportMediaURL
                );
            }




            bool isUpdated = await _purchaseOrderRepository
                .UpdateAsync(request.Id, purchaseOrder, p => p.PurchaseOrderDetails!, p => p.Histories);

            if (!isUpdated)
                throw new Exception("Purchase order update failed");

            await _unitOfWork.SaveAsync(cancellationToken);

            return purchaseOrder.Id;
        }
    }


}
