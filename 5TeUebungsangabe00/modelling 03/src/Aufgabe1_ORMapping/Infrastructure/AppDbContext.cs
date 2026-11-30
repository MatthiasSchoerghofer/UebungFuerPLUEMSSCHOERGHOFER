using Aufgabe1_ORMapping.Model;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Aufgabe1_ORMapping.Infrastructure;


public class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Rack> Racks => Set<Rack>();
    public DbSet<Server> Servers => Set<Server>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Website> Websites => Set<Website>();
    public DbSet<Application> Applications => Set<Application>();
    public DbSet<Database> Databases => Set<Database>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder.Properties<IP4Address>().HaveConversion<IpAddressConverter>();
        configurationBuilder.Properties<Port>().HaveConversion<PortConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Rack>()
            .HasMany(r => r.Servers)
            .WithOne(s => s.Rack)
            .HasForeignKey("RackKey")
            .IsRequired();

        modelBuilder.Entity<Server>()
            .HasMany(s => s.Services)
            .WithOne(s => s.Server)
            .HasForeignKey("ServerID")
            .IsRequired();

        modelBuilder.Entity<Website>()
            .HasOne(w => w.Backend)
            .WithOne(a => a.Website)
            .HasForeignKey<Website>("BackendID")
            .IsRequired(false);

        modelBuilder.Entity<Application>()
            .HasMany(a => a.Databases)
            .WithOne(d => d.Application)
            .HasForeignKey("ApplicationID")
            .IsRequired();

        modelBuilder.Entity<Database>()
            .OwnsMany(d => d.Schemas, schemas =>
            {
                schemas.Property<int>("Id").ValueGeneratedOnAdd();
                schemas.HasKey("Id");
            });

        ConfigureEnums(modelBuilder);

        modelBuilder.Entity<Server>()
            .PrimitiveCollection(server => server.IpAddresses)
            .ElementType()
            .HasConversion<IpAddressConverter>();

        modelBuilder.Entity<Service>()
            .PrimitiveCollection(service => service.Ports)
            .ElementType()
            .HasConversion<PortConverter>();
    }

    public static void ConfigureEnums(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Server>()
            .Property(s => s.Distro)
            .HasConversion(EnumCodes(
                (Distro.RHE, "R"),
                (Distro.SUSE, "S"),
                (Distro.DEBIAN, "D")
                ));

        modelBuilder.Entity<Server>()
            .Property(s => s.Stage)
            .HasConversion(EnumCodes(
                (Stage.DEVELOPMENT, "D"),
                (Stage.TEST, "T"),
                (Stage.QUALITY, "Q"),
                (Stage.PRODUCTION, "P")
                ));

        modelBuilder.Entity<Database>()
            .Property(d => d.Vendor)
            .HasConversion(EnumCodes(
                (Vendor.POSTGRESQL, "PG"),
                (Vendor.MYSQL, "MY"),
                (Vendor.MSSQL, "MS"),
                (Vendor.ORACLE, "O")));
    }

    public List<Server> GetServersByDistro(Distro distro)
    {
        return Servers.Where(s => s.Distro == distro).ToList();
    }

    public List<Server> GetServersByDatabaseVendor(Vendor vendor)
    {
        return Servers
            .Where(server => Databases.Any(database =>
                database.Server.Id == server.Id && database.Vendor == vendor))
            .ToList();
    }

    public List<Server> GetServersWithServices()
    {
        return Servers.AsNoTracking().Include(s => s.Services).ToList();
    }

    public List<string> GetServerCountsByDistro()
    {
        var counts = Servers
            .GroupBy(server => server.Distro)
            .Select(group => new { Distro = group.Key, Count = group.Count() });

        return counts.AsEnumerable()
            .Select(entry => $"{entry.Distro}: {entry.Count}")
            .ToList();
    }
    
    public sealed class IpAddressConverter : ValueConverter<IP4Address, string>
    {
        public IpAddressConverter()
            : base(address => address.ToString(), text => ParseAddress(text))
        {
        }

        private static IP4Address ParseAddress(string text)
        {
            int[] octets = text.Split('.')
                .Select(part => int.Parse(part, CultureInfo.InvariantCulture))
                .ToArray();

            return new IP4Address(octets);
        }
    }

    public sealed class PortConverter : ValueConverter<Port, string>
    {
        public PortConverter()
            : base(port => port.Value, text => new Port(text))
        {
        }
    }

    private static ValueConverter<TEnum, string> EnumCodes<TEnum>(
        params (TEnum Value, string Code)[] pairs)
        where TEnum : struct, Enum
    {
        var toCode = pairs.ToDictionary(pair => pair.Value, pair => pair.Code);
        var fromCode = pairs.ToDictionary(pair => pair.Code, pair => pair.Value);

        return new ValueConverter<TEnum, string>(
            value => toCode[value],
            code => fromCode[code]);
    }
}
