namespace RapidEFCoreProject.Features.DomainModel.PurchaseOrders
{
    public class Supplier
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public string SupplierName { get; set; } = null!;
        public string? ContactPerson { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public Tenant Tenant { get; set; } = null!;
        public List<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
    }

}
