namespace RapidEFCoreProject.Features.DomainModel.PurchaseOrders
{
    public static class PurchaseOrderHistoryFactory
    {
        public static PurchaseOrderHistory Create(
                PurchaseOrder order,
                Supplier supplier,
                Item? item,
                Unit unit,
                byte orderType,
                decimal qty,
                decimal cost,
                decimal amount,
                byte actionTypeId,
                int actionBy,
                string browser,
                string location,
                string deviceIP,
                string deviceName,
                string mapURL,
                decimal latitude,
                decimal longitude,
                byte? exportMediaId = null,
                string? exportMediaType = null,
                string? exportMediaURL = null)
        {
            return new PurchaseOrderHistory(
                purchaseOrder: order,      
                supplier: supplier,
                unit: unit,
                item: item,
                orderType: orderType,
                qty: qty,                       
                cost: cost,
                amount: amount,
                actionTypeId: actionTypeId,
                actionBy: actionBy,
                browser: browser,
                location: location,
                deviceIP: deviceIP,
                deviceName: deviceName,
                mapURL: mapURL,
                latitude: latitude,
                longitude: longitude,
                exportMediaId: exportMediaId,
                exportMediaType: exportMediaType,
                exportMediaURL: exportMediaURL
            );
        }

    }
}
