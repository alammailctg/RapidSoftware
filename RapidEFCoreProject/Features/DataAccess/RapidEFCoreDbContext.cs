using Microsoft.EntityFrameworkCore;
using RapidEFCoreProject.Features.DataAccess.EntityTypeConfig;
using RapidEFCoreProject.Features.DomainModel;
using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;

namespace RapidEFCoreProject.Features.DataAccess
{
    public class RapidEFCoreDbContext : DbContext
    {
        public RapidEFCoreDbContext(DbContextOptions<RapidEFCoreDbContext> options) : base(options)
        {

        }
        public DbSet<Language> Languages { get; set; }
        public DbSet<StatusType> StatusTypes { get; set; }
        public DbSet<SizeMaster> SizeMasters { get; set; }
        public DbSet<SizeHistory> SizeHistories { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }
        public DbSet<PurchaseOrderHistory> PurchaseOrderHistories { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Tenant> Tenants { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new LanguageConfiguration());
            modelBuilder.ApplyConfiguration(new StatusTypeConfiguration());
            modelBuilder.ApplyConfiguration(new SizeMasterConfiguration());
            modelBuilder.ApplyConfiguration(new SizeHistoryConfiguration());
            modelBuilder.ApplyConfiguration(new ItemConfiguration());
            modelBuilder.ApplyConfiguration(new UnitConfiguration());
            modelBuilder.ApplyConfiguration(new SupplierConfiguration());
            modelBuilder.ApplyConfiguration(new TenantConfiguration());
            modelBuilder.ApplyConfiguration(new PurchaseOrderConfiguration());
            modelBuilder.ApplyConfiguration(new PurchaseOrderDetailConfiguration());
            modelBuilder.ApplyConfiguration(new PurchaseOrderHistoryConfiguration());
            
        }

       
    }
}
