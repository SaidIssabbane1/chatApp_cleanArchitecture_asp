using chatApp.Application.Common.Interfaces;
using chatApp.Domain.Entities;
using MediatR;

namespace chatApp.Application.Messages.Commands.SendMessage;
public record SendMessageCommand : IRequest<int>
{
    public string? User { get; set; }
    public string? Text { get; set; }

}
public class SendMessageCommandHandler : IRequestHandler<SendMessageCommand, int>
{
    private readonly IApplicationDbContext _context;
    private readonly IChatNotifier _notifier;

    public SendMessageCommandHandler(IApplicationDbContext context, IChatNotifier notifier)
    {
        _context = context;
        _notifier = notifier;
    }

    public async Task<int> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        var message = new Message
        {
            User = request.User,
            Text = request.Text,
            SentAt = DateTime.UtcNow
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync(cancellationToken);

        await _notifier.BroadcastMessageAsync(message.User, message.Text, message.SentAt, cancellationToken);

        return message.Id;
    }
}
