using Aufgabe1_ORMapping.Model;
using Aufgabe2_BusinessServices.Model;

namespace Aufgabe2_BusinessServices.DTOs;

public record DunningProcess(SalesInvoice Invoice,
    int OverdueDays,
    Money OutstandingAmount,
    DunningLevel Level,
    Money Penalty);