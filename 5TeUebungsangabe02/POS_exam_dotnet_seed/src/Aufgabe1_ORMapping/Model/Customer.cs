namespace Aufgabe1_ORMapping.Model;

public class Customer
{
    public int Id { get;private  set; }
    public string CompanyName { get; set; }
    public string LegalForm { get; set; }
    public string VatId { get; set; }
    public CustomerTier CustomerTier { get; set; }
    public List<SalesInvoice> SalesInvoices { get; set; } = new();

    public Customer(string companyName, string legalForm, string vatId, CustomerTier customerTier)
    {
        CompanyName = companyName ?? throw new ArgumentNullException(nameof(companyName));
        LegalForm = legalForm ?? throw new ArgumentNullException(nameof(legalForm));
        VatId = vatId ?? throw new ArgumentNullException(nameof(vatId));
        CustomerTier = customerTier;
    }
}