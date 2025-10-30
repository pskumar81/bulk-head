using System;
using System.Collections.Generic;

namespace MutualFundOrderManagement.Common.Models
{
    public class Portfolio
    {
        public string ClientId { get; set; } = string.Empty;
        public List<Holding> Holdings { get; set; } = new();
        public decimal TotalValue { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    public class Holding
    {
        public string FundSymbol { get; set; } = string.Empty;
        public decimal Shares { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal MarketValue => Shares * CurrentPrice;
        public decimal CostBasis { get; set; }
        public decimal UnrealizedGainLoss => MarketValue - CostBasis;
        public DateTime LastUpdated { get; set; }
    }
}