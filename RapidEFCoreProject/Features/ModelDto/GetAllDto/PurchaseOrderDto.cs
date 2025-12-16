namespace RapidEFCoreProject.Features.ModelDto.GetAllDto
{
    public class PurchaseOrderDto
    {
        public int Id { get; set; }
        public string? DocumentNumber { get; set; }
        public DateTime DocumentDate { get; set; }
        public string? OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal NetTotal { get; set; }

        public List<PurchaseOrderDetailDto> Details { get; set; } = new();
        public List<PurchaseOrderHistoryDto> HistoryDtos { get; set; } = new();

    }
}
