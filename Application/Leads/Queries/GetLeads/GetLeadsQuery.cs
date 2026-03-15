using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Leads.Queries.GetLeads;

// The Request (No parameters needed to just get all leads)
public record GetLeadsQuery : IRequest<List<Lead>>;

// The Handler (Fetches data)
public class GetLeadsQueryHandler : IRequestHandler<GetLeadsQuery, List<Lead>>
{
    private readonly IApplicationDbContext _context;

    public GetLeadsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Lead>> Handle(GetLeadsQuery request, CancellationToken cancellationToken)
    {
        // For reads, we use AsNoTracking() to make the query much faster
        return await _context.Leads
            .AsNoTracking()
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}