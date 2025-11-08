namespace lab10api.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }
        public DateTime Date { get; set; }
        public float Amount { get; set; }

        // Clave foránea y navegación
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
    }
}
