using Aufgabe2_BusinessServices.DTOs;

namespace Aufgabe2_BusinessServices.Services;

public interface IDunningService
{
    List<DunningProcess> GetDunningProcessesForOverdueInvoices(
        DateTime referenceDate
    );
}