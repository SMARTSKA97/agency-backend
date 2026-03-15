using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Invoices.Commands.CreateInvoice;

// 1. DTO for the line items coming from the frontend
public record InvoiceItemDto(string Description, int Quantity, decimal UnitPrice);

// 2. The main command request
public record CreateInvoiceCommand(
    Guid ClientId, 
    DateTime IssueDate, 
    DateTime DueDate, 
    string? Notes, 
    List<InvoiceItemDto> Items) : IRequest<Guid>;

// 3. The Handler containing our business logic
public class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateInvoiceCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        // 1. Generate Auto-Number (e.g., INV-2026-001)
        var currentYear = DateTime.UtcNow.Year;
        var prefix = $"INV-{currentYear}-";
        
        var lastInvoice = await _context.Invoices
            .Where(i => i.InvoiceNumber.StartsWith(prefix))
            .OrderByDescending(i => i.InvoiceNumber)
            .FirstOrDefaultAsync(cancellationToken);

        int nextSequence = 1;
        if (lastInvoice != null)
        {
            var lastSequenceString = lastInvoice.InvoiceNumber.Substring(prefix.Length);
            if (int.TryParse(lastSequenceString, out int parsedSequence))
            {
                nextSequence = parsedSequence + 1;
            }
        }
        
        var invoiceNumber = $"{prefix}{nextSequence:D3}";

        // 2. Calculate Totals Securely on the Backend
        decimal subtotal = request.Items.Sum(i => i.Quantity * i.UnitPrice);
        decimal taxAmount = 0; // You can add tax logic here later if needed
        decimal totalAmount = subtotal + taxAmount;

        // 3. Create the Invoice Entity
        var invoice = new Invoice
        {
            ClientId = request.ClientId,
            InvoiceNumber = invoiceNumber,
            Status = "Pending",
            IssueDate = request.IssueDate.ToUniversalTime(),
            DueDate = request.DueDate.ToUniversalTime(),
            Subtotal = subtotal,
            TaxAmount = taxAmount,
            TotalAmount = totalAmount,
            Notes = request.Notes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Items = request.Items.Select(i => new InvoiceItem
            {
                Description = i.Description,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                Total = i.Quantity * i.UnitPrice
            }).ToList()
        };

        // 4. Save to Database
        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync(cancellationToken);

        return invoice.Id;
    }
}