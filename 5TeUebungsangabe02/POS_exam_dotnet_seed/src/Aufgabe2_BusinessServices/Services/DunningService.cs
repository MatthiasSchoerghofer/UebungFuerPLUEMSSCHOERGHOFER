using Aufgabe1_ORMapping.Model;
using Aufgabe2_BusinessServices.DTOs;

namespace Aufgabe2_BusinessServices.Services;

public class DunningService : IDunningService
{
    private readonly List<SalesInvoice> _invoices;

    public DunningService(List<SalesInvoice> invoices)
    {
        _invoices = invoices;
    }
    
    public List<DunningProcess> GetDunningProcessesForOverdueInvoices(DateTime referenceDate)
    {
        throw new NotImplementedException();
    }
}