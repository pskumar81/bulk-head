using System;

namespace MutualFundOrderManagement.Common.Models
{
    public class ComplianceCheck
    {
        public Guid OrderId { get; set; }
        public string ClientId { get; set; } = string.Empty;
        public string CheckType { get; set; } = string.Empty;
        public ComplianceStatus Status { get; set; }
        public string? Details { get; set; }
        public DateTime CheckedAt { get; set; }
        public string CheckedBy { get; set; } = string.Empty;
    }

    public enum ComplianceStatus
    {
        Pending,
        Approved,
        Rejected,
        RequiresReview
    }
}