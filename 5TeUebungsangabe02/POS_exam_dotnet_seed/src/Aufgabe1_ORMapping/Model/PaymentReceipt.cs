namespace Aufgabe1_ORMapping.Model;

public class PaymentReceipt
{
    public int Id { get;private  set; }
    public string ReceiptNumber { get; set; }
    public DateTime PaymentDate { get; set; }
    public Money AmountReceived { get; set; }

    public PaymentReceipt(string receiptNumber, DateTime paymentDate, Money amountRecceived)
    {
        ReceiptNumber = receiptNumber ?? throw new ArgumentNullException(nameof(receiptNumber));
        PaymentDate = paymentDate;
        AmountReceived = amountRecceived ?? throw new ArgumentNullException(nameof(amountRecceived));
    }
}