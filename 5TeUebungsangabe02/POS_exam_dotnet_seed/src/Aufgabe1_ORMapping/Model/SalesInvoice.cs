namespace Aufgabe1_ORMapping.Model;

public class SalesInvoice
{
    public int Id { get;private  set; }
    public string DocumentNumber { get; set; }
    public DateTime InvoiceDate { get; set; }
    public DateTime DueDate { get; set; }
    public Money TotalAmount { get; set; }
    public InvoiceStatus Status { get; set; }
    public Customer Customer { get; set; }
    public List<PaymentReceipt> PaymentReceipt { get; set; } = new();

    private SalesInvoice() { }
    
    public SalesInvoice(string documentNumber, DateTime invoiceDate, DateTime dueDate, Money totalAmount,
        InvoiceStatus status, Customer customer)
    {
        DocumentNumber = documentNumber ?? throw new ArgumentNullException(nameof(documentNumber));
        InvoiceDate = invoiceDate;
        DueDate = dueDate;
        TotalAmount = totalAmount ?? throw new ArgumentNullException(nameof(totalAmount));
        Status = status;
        Customer = customer ?? throw new ArgumentNullException(nameof(customer));
    }
}