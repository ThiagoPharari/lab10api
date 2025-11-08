namespace lab10api.Models
{
    public class InvoiceCreateDto
    {
        public DateTime Date { get; set; }
        public float Amount { get; set; }
        public int CustomerId { get; set; }
    }
}