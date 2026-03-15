using Application.Common.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Explicitly map entities to your PostgreSQL schemas and tables
        modelBuilder.Entity<User>().ToTable("users", "identity");
        
        modelBuilder.Entity<Lead>().ToTable("leads", "crm");

        modelBuilder.Entity<Client>().ToTable("clients", "crm");

        modelBuilder.Entity<Invoice>().ToTable("invoices", "billing");
        
        modelBuilder.Entity<InvoiceItem>().ToTable("invoice_items", "billing");
    }
}