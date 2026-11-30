using Aufgabe1_ORMapping.Model;
using Bogus;
using Bogus.DataSets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe1_ORMapping.Infrastructure;


public class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    
    public DbSet<PaymentReceipt> PaymentReceipts => Set<PaymentReceipt>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<SalesInvoice> SalesInvoices => Set<SalesInvoice>();

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>()
            .HasMany(c => c.SalesInvoices)
            .WithOne(s => s.Customer)
            .IsRequired();
        
        modelBuilder.Entity<SalesInvoice>()
            .HasMany(s => s.PaymentReceipt)
            .WithOne()
            .IsRequired();

        modelBuilder.Entity<PaymentReceipt>()
            .OwnsOne(p => p.AmountReceived);

        modelBuilder.Entity<SalesInvoice>()
            .OwnsOne(s => s.TotalAmount);

        modelBuilder.Entity<SalesInvoice>()
            .Property(s => s.Status)
            .HasConversion<string>();
        
        modelBuilder.Entity<Customer>()
            .Property(c => c.CustomerTier)
            .HasConversion(
                v => v == CustomerTier.Standard ? "S" :
                    v == CustomerTier.Gold ? "G" : "P",
                
                v => v == "S" ? CustomerTier.Standard :
                    v == "G" ? CustomerTier.Gold :
                    CustomerTier.Platinum
                );
        
    }

    public List<SalesInvoice> GetOverDueInvoices(int customerId, DateTime referanceDate)
    {
        return SalesInvoices
            .Include(s => s.PaymentReceipt)
            .Where(s => s.Customer.Id == customerId)
            .Where(s => s.Status == InvoiceStatus.OPEN)
            .Where(s => s.DueDate < referanceDate)
            .Where(s => s.PaymentReceipt.Sum(p => p.AmountReceived.AmountInCents) < s.TotalAmount.AmountInCents)
            .ToList();
    }

}