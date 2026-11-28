namespace M02.XUnitBasics;

public abstract record Notification(string Recipient);

public sealed record EmailNotification(string Recipient, string Subject) : Notification(Recipient);

public sealed record SmsNotification(string Recipient, string Text) : Notification(Recipient);

public static class NotificationFactory
{
    public static Notification Create(string recipient, string channel) => channel switch
    {
        "email" => new EmailNotification(recipient, "Siparişiniz hazırlanıyor"),
        "sms" => new SmsNotification(recipient, "Siparişiniz hazırlanıyor"),
        _ => throw new ArgumentException($"Bilinmeyen kanal: {channel}", nameof(channel)),
    };
}
