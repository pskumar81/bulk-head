using System;

namespace MutualFundOrderManagement.Common.Models
{
    public class Notification
    {
        public Guid Id { get; set; }
        public string Recipient { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? SentAt { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public enum NotificationType
    {
        Email,
        SMS,
        InApp,
        Push
    }

    public enum NotificationStatus
    {
        Pending,
        Sent,
        Failed,
        Delivered
    }
}