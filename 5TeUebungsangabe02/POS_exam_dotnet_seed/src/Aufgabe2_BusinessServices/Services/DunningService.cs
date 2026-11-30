using Aufgabe1_ORMapping.Model;
using Aufgabe2_BusinessServices.DTOs;
using Aufgabe2_BusinessServices.Model;

namespace Aufgabe2_BusinessServices.Services;

public class DunningService : IDunningService
{
    private readonly List<SalesInvoice> _invoices;

    public DunningService(List<SalesInvoice> invoices)
    {
        _invoices = invoices;
    }
    
    public List<DunningProcess> GetDunningProcessesForOverdueInvoices(
        DateTime referenceDate)
    {
        return _invoices
            .Where(i => i.Status == InvoiceStatus.OPEN)

            .Where(i => i.DueDate.Date < referenceDate.Date)

            .Select(i => new
            {
                Invoice = i,
                OutstandingAmount = CalculateOutstandingAmount(
                    i, referenceDate
                )
            })

            .Where(x => x.OutstandingAmount > 0)

            .Select(x => CreateDunningProcess(
                x.Invoice,
                referenceDate,
                x.OutstandingAmount
            ))

            .ToList();
    }
    
    
    private int CalculateOverdueDays(
        SalesInvoice invoice,
        DateTime referenceDate)
    {
        return (referenceDate.Date - invoice.DueDate.Date).Days;
    }

    private long CalculateOutstandingAmount(SalesInvoice invoice, DateTime referenceDate)
    {
        long paid = invoice.PaymentReceipt
            .Where(p => p.PaymentDate <= referenceDate)
            .Sum(p => p.AmountReceived.AmountInCents);
        
        return invoice.TotalAmount.AmountInCents-paid;
    }
    
    private DunningLevel CalculateDunningLevel(
        CustomerTier tier,
        int overdueDays)
    {
        int interval = tier switch
        {
            CustomerTier.Standard => 30,
            CustomerTier.Gold => 45,
            CustomerTier.Platinum => 60,

            _ => throw new ArgumentOutOfRangeException(nameof(tier))
        };

        if (overdueDays >= interval * 3)
            return DunningLevel.LEGAL_STEPS;

        if (overdueDays >= interval * 2)
            return DunningLevel.FORMAL_NOTICE;

        if (overdueDays >= interval)
            return DunningLevel.REMINDER;

        return DunningLevel.NONE;
    }
    
    private long CalculatePenalty(
        CustomerTier tier,
        long outstandingAmount)
    {
        decimal rate = tier switch
        {
            CustomerTier.Standard => 0.05m,
            CustomerTier.Gold => 0.03m,
            CustomerTier.Platinum => 0.01m,

            _ => throw new ArgumentOutOfRangeException(nameof(tier))
        };

        return (long)Math.Round(
            outstandingAmount * rate,
            0,
            MidpointRounding.AwayFromZero
        );
    }
    
    private DunningProcess CreateDunningProcess(
        SalesInvoice invoice,
        DateTime referenceDate,
        long outstandingAmount)
    {
        int overdueDays = CalculateOverdueDays(
            invoice, referenceDate
        );

        CustomerTier tier = invoice.Customer.CustomerTier;

        DunningLevel level = CalculateDunningLevel(
            tier, overdueDays
        );

        long penalty = CalculatePenalty(
            tier, outstandingAmount
        );

        string currency = invoice.TotalAmount.CurrencyCode;

        return new DunningProcess(
            invoice,
            overdueDays,
            new Money(outstandingAmount, currency),
            level,
            new Money(penalty, currency)
        );
    }
    
}