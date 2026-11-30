namespace Aufgabe1_ORMapping.Model;

public class PaymentReceipt
{
    public int Id { get;private  set; }
    public string ReceiptNumber { get; set; }
    public DateTime PaymentDate { get; set; }
    public Money AmountReceived { get; set; }

    private PaymentReceipt() { }
    
    public PaymentReceipt(string receiptNumber, DateTime paymentDate, Money amountReceived)
    {
        ReceiptNumber = receiptNumber ?? throw new ArgumentNullException(nameof(receiptNumber));
        PaymentDate = paymentDate;
        AmountReceived = amountReceived ?? throw new ArgumentNullException(nameof(amountReceived));
    }
}