using System;

namespace MutualFundOrderManagement.Common.Models
{
    public class Settlement
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public string ClientId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime SettlementDate { get; set; }
        public SettlementStatus Status { get; set; }
        public string? ClearingHouse { get; set; }
        public string? ConfirmationNumber { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public enum SettlementStatus
    {
        Pending,
        InProgress,
        Completed,
        Failed,
        Cancelled
    }
}