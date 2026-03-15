using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Clients.Queries.GetClients;

public record GetClientsQuery : IRequest<List<Client>>;

public class GetClientsQueryHandler : IRequestHandler<GetClientsQuery, List<Client>>
{
    private readonly IApplicationDbContext _context;

    public GetClientsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Client>> Handle(GetClientsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Clients
            .AsNoTracking()
            .OrderBy(c => c.BusinessName)
            .ToListAsync(cancellationToken);
    }
}