using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Clients.Commands.CreateClient;

public record CreateClientCommand(
    string BusinessName, 
    string? ContactPerson, 
    string? Email, 
    string? Phone, 
    string? Website) : IRequest<Guid>;

public class CreateClientCommandHandler : IRequestHandler<CreateClientCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateClientCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateClientCommand request, CancellationToken cancellationToken)
    {
        var entity = new Client
        {
            BusinessName = request.BusinessName,
            ContactPerson = request.ContactPerson,
            Email = request.Email,
            Phone = request.Phone,
            Website = request.Website,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Clients.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}