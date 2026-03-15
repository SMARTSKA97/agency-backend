using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Leads.Commands.CreateLead;

// 1. The Request Object (What the API sends in)
public record CreateLeadCommand(string RestaurantName, string? ContactPerson, string? Phone) : IRequest<Guid>;

// 2. The Handler (The business logic that executes the command)
public class CreateLeadCommandHandler : IRequestHandler<CreateLeadCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateLeadCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateLeadCommand request, CancellationToken cancellationToken)
    {
        var entity = new Lead
        {
            RestaurantName = request.RestaurantName,
            ContactPerson = request.ContactPerson,
            Phone = request.Phone,
            Status = "new lead",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Leads.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id; // Return the new UUID
    }
}