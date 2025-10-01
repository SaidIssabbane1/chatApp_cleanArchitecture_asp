namespace chatApp.Application.Common.Interfaces;

public interface IChatNotifier
{
    Task BroadcastMessageAsync(string? user, string? text, DateTime sentAt, CancellationToken cancellationToken);
}
