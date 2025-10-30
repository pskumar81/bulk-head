using System;
using System.ComponentModel.DataAnnotations;

namespace MutualFundOrderManagement.Common.Models
{
    public class Order
    {
        public Guid Id { get; set; }
        public string ClientId { get; set; } = string.Empty;
        public string FundSymbol { get; set; } = string.Empty;
        public OrderType OrderType { get; set; }
        public decimal Amount { get; set; }
        public decimal? Shares { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ExecutedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string? RejectReason { get; set; }
        public decimal? ExecutionPrice { get; set; }
    }

    public enum OrderType
    {
        Buy,
        Sell,
        Exchange
    }

    public enum OrderStatus
    {
        Pending,
        Validated,
        Submitted,
        Executed,
        Rejected,
        Cancelled,
        PartiallyFilled
    }
}