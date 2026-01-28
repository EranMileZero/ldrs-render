using MassTransit;
using Shared.Core.Events;

namespace NotificationService;

public class MessageSentConsumer : IConsumer<MessageSent>
{
    private readonly ILogger<MessageSentConsumer> _logger;

    public MessageSentConsumer(ILogger<MessageSentConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<MessageSent> context)
    {
        _logger.LogInformation("Notification Sent: Message {MessageId} from User {SenderId} in Chat {ChatId} received. Text: {Text}",
            context.Message.MessageId, context.Message.SenderId, context.Message.ChatId, context.Message.Text);

        // Simulate sending push notification
        Console.WriteLine($"[NOTIFICATION] New message in chat {context.Message.ChatId} from {context.Message.SenderId}: {context.Message.Text}");

        return Task.CompletedTask;
    }
}
