using chatApp.Application.Common.Interfaces;
using chatApp.Domain.Entities;

namespace chatApp.Application.Messages.Queries;
public record GetMessagesQuery : IRequest<List<Message>>;

public class GetMessagesQueryHandler : IRequestHandler<GetMessagesQuery, List<Message>>
{
    private readonly IApplicationDbContext _context;

    public GetMessagesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Message>> Handle(GetMessagesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Messages
            .OrderBy(m => m.SentAt) // order by date
            .ToListAsync(cancellationToken);
    }
}
