namespace RapidEFCoreProject.Features.ModelDto.GetAllDto
{
    public class PurchaseOrderDetailDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ItemId { get; set; }
        public int UnitId { get; set; }
        public decimal Qty { get; set; }
        public decimal Cost { get; set; }
        public decimal Amount { get; set; }
       
    }

}
