using Aufgabe1_ORMapping.Infrastructure;
using Aufgabe1_ORMapping.Model;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe1_ORMapping.Test;

[CollectionDefinition("Sequential")]
public class SequentialCollection {
    // Intentionally empty. Using a fixture type is optional here.
    // The presence of this definition allows using [Collection("Sequential")] on test classes.
}

// Tests within the same collection never run in parallel!
[Collection("Sequential")]
public class Aufgabe1Test
{
    private readonly ITestOutputHelper output;

    public Aufgabe1Test(ITestOutputHelper output)
    {
        this.output = output;
    }

    private AppDbContext GetEmptyDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(@"Data Source=app.db")
            .LogTo(output.WriteLine)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors()
            .Options;

        var db = new AppDbContext(options);
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
        return db;
    }

    [Fact]
    public void CreateDatabaseTest()
    {
        using var db = GetEmptyDbContext();
    }
    
    [Fact]
    public void PersistAndLoadCustomerTest()
    {
        using var db = GetEmptyDbContext();

        var customer = new Customer(
            "John Doe",
            "Ayri",
            "marek",
            CustomerTier.Platinum);
        
        db.Customers.Add(customer);
        db.SaveChanges();
        
        var id = customer.Id;
        
        db.ChangeTracker.Clear();
        
        var loaded = db.Customers.Single(x => x.Id == id);
        
        Assert.NotNull(loaded);
        Assert.True(loaded.Id > 0);
        Assert.Equal(customer.CompanyName, loaded.CompanyName);
        Assert.Equal(customer.CustomerTier, loaded.CustomerTier);
    }

    [Theory]
    [InlineData(CustomerTier.Standard, "S")]
    [InlineData(CustomerTier.Gold, "G")]
    [InlineData(CustomerTier.Platinum, "P")]
    public void EnumConversionTest(
        CustomerTier tier, string expected)
    {
        using var db = GetEmptyDbContext();

        // Arrange
        var customer = new Customer(
            "John Doe", "Ayri", "marek", tier
        );

        // Act
        db.Customers.Add(customer);
        db.SaveChanges();
        db.ChangeTracker.Clear();

        var loaded = db.Customers.Single();

        // Assert
        Assert.Equal(tier, loaded.CustomerTier);

        // Tatsächlichen Datenbankwert überprüfen
        db.Database.OpenConnection();

        using var command = db.Database
            .GetDbConnection().CreateCommand();

        command.CommandText =
            "SELECT CustomerTier FROM Customers";

        Assert.Equal(expected, (string)command.ExecuteScalar()!);
    }

    [Theory]
[InlineData(InvoiceStatus.OPEN, -10, 0, true, true)]
[InlineData(InvoiceStatus.OPEN, -10, 3000, true, true)]
[InlineData(InvoiceStatus.OPEN, -10, 10000, true, false)]
[InlineData(InvoiceStatus.OPEN, -10, 11000, true, false)]
[InlineData(InvoiceStatus.PAID, -10, 3000, true, false)]
[InlineData(InvoiceStatus.CANCELLED, -10, 0, true, false)]
[InlineData(InvoiceStatus.ESCALATED_TO_LEGAL, -10, 0, true, false)]
[InlineData(InvoiceStatus.OPEN, 0, 0, true, false)]
[InlineData(InvoiceStatus.OPEN, 10, 0, true, false)]
[InlineData(InvoiceStatus.OPEN, -10, 0, false, false)]
public void GetOverdueInvoicesTest(
    InvoiceStatus status,
    int dueDateOffset,
    long paidAmount,
    bool sameCustomer,
    bool expected)
{
    using var db = GetEmptyDbContext();

    // Arrange
    var referenceDate = new DateTime(2026, 6, 1);

    var customer = new Customer(
        "John Doe", "GmbH", "ATU12345678",
        CustomerTier.Gold
    );

    var invoiceCustomer = sameCustomer
        ? customer
        : new Customer(
            "Other Customer", "GmbH", "ATU87654321",
            CustomerTier.Standard
        );

    var invoice = new SalesInvoice(
        "INV-001",
        referenceDate.AddDays(-30),
        referenceDate.AddDays(dueDateOffset),
        new Money(10000, "EUR"),
        status,
        invoiceCustomer
    );

    if (paidAmount > 0)
    {
        invoice.PaymentReceipt.Add(new PaymentReceipt(
            "PAY-001",
            referenceDate.AddDays(-15),
            new Money(paidAmount / 2, "EUR")
        ));

        invoice.PaymentReceipt.Add(new PaymentReceipt(
            "PAY-002",
            referenceDate.AddDays(-5),
            new Money(paidAmount - paidAmount / 2, "EUR")
        ));
    }

    db.Customers.Add(customer);
    db.SalesInvoices.Add(invoice);

    db.SaveChanges();
    db.ChangeTracker.Clear();

    // Act
    var result = db.GetOverDueInvoices(
        customer.Id, referenceDate
    );

    // Assert
    if (expected)
    {
        var loaded = Assert.Single(result);

        Assert.Equal(invoice.Id, loaded.Id);
        Assert.Equal(
            paidAmount > 0 ? 2 : 0,
            loaded.PaymentReceipt.Count
        );
    }
    else
    {
        Assert.Empty(result);
    }
}
}
