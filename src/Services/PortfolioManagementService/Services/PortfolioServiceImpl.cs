using MutualFundOrderManagement.Common.Models;
using MutualFundOrderManagement.Common.Infrastructure;
using System.Collections.Concurrent;

namespace PortfolioManagementService.Services
{
    /// <summary>
    /// Portfolio management service implementing bulk head pattern
    /// Isolated from other services with dedicated resources
    /// </summary>
    public interface IPortfolioService
    {
        Task<Portfolio> GetPortfolioAsync(string clientId);
        Task<Portfolio> UpdateHoldingAsync(string clientId, string fundSymbol, decimal shares, decimal price);
        Task<IEnumerable<Holding>> GetHoldingsAsync(string clientId);
        Task<decimal> GetPortfolioValueAsync(string clientId);
        Task<bool> ProcessTradeAsync(string clientId, string fundSymbol, decimal shares, decimal price, bool isBuy);
    }

    public class PortfolioServiceImpl : IPortfolioService
    {
        private readonly BulkHeadExecutor _bulkHeadExecutor;
        private readonly CircuitBreaker _circuitBreaker;
        private readonly ConcurrentDictionary<string, Portfolio> _portfolios;
        private readonly ILogger<PortfolioServiceImpl> _logger;

        public PortfolioServiceImpl(ILogger<PortfolioServiceImpl> logger)
        {
            _logger = logger;
            _bulkHeadExecutor = new BulkHeadExecutor(
                MutualFundOrderManagement.Common.Constants.PortfolioManagementServiceName,
                MutualFundOrderManagement.Common.Constants.BulkHeadSettings.PortfolioManagementMaxConcurrency);
            _circuitBreaker = new CircuitBreaker(failureThreshold: 3, timeout: TimeSpan.FromMinutes(2));
            _portfolios = new ConcurrentDictionary<string, Portfolio>();
            
            // Initialize with sample data
            InitializeSamplePortfolios();
        }

        public async Task<Portfolio> GetPortfolioAsync(string clientId)
        {
            return await _bulkHeadExecutor.ExecuteAsync(async () =>
            {
                return await _circuitBreaker.ExecuteAsync(async () =>
                {
                    _logger.LogInformation("Retrieving portfolio for client {ClientId}", clientId);
                    
                    await Task.Delay(30); // Simulate database lookup
                    
                    if (_portfolios.TryGetValue(clientId, out var portfolio))
                    {
                        // Update portfolio value
                        portfolio.TotalValue = portfolio.Holdings.Sum(h => h.MarketValue);
                        portfolio.LastUpdated = DateTime.UtcNow;
                        return portfolio;
                    }
                    
                    // Create new portfolio if not exists
                    var newPortfolio = new Portfolio
                    {
                        ClientId = clientId,
                        Holdings = new List<Holding>(),
                        TotalValue = 0,
                        LastUpdated = DateTime.UtcNow
                    };
                    
                    _portfolios.TryAdd(clientId, newPortfolio);
                    return newPortfolio;
                });
            });
        }

        public async Task<Portfolio> UpdateHoldingAsync(string clientId, string fundSymbol, decimal shares, decimal price)
        {
            return await _bulkHeadExecutor.ExecuteAsync(async () =>
            {
                return await _circuitBreaker.ExecuteAsync(async () =>
                {
                    _logger.LogInformation("Updating holding for client {ClientId}, fund {FundSymbol}", clientId, fundSymbol);
                    
                    var portfolio = await GetPortfolioAsync(clientId);
                    var holding = portfolio.Holdings.FirstOrDefault(h => h.FundSymbol == fundSymbol);
                    
                    if (holding != null)
                    {
                        holding.Shares = shares;
                        holding.CurrentPrice = price;
                        holding.LastUpdated = DateTime.UtcNow;
                    }
                    else
                    {
                        portfolio.Holdings.Add(new Holding
                        {
                            FundSymbol = fundSymbol,
                            Shares = shares,
                            CurrentPrice = price,
                            CostBasis = shares * price,
                            LastUpdated = DateTime.UtcNow
                        });
                    }
                    
                    portfolio.TotalValue = portfolio.Holdings.Sum(h => h.MarketValue);
                    portfolio.LastUpdated = DateTime.UtcNow;
                    
                    await Task.Delay(50); // Simulate database update
                    
                    return portfolio;
                });
            });
        }

        public async Task<IEnumerable<Holding>> GetHoldingsAsync(string clientId)
        {
            return await _bulkHeadExecutor.ExecuteAsync(async () =>
            {
                var portfolio = await GetPortfolioAsync(clientId);
                return portfolio.Holdings;
            });
        }

        public async Task<decimal> GetPortfolioValueAsync(string clientId)
        {
            return await _bulkHeadExecutor.ExecuteAsync(async () =>
            {
                var portfolio = await GetPortfolioAsync(clientId);
                return portfolio.TotalValue;
            });
        }

        public async Task<bool> ProcessTradeAsync(string clientId, string fundSymbol, decimal shares, decimal price, bool isBuy)
        {
            return await _bulkHeadExecutor.ExecuteAsync(async () =>
            {
                return await _circuitBreaker.ExecuteAsync(async () =>
                {
                    _logger.LogInformation("Processing trade for client {ClientId}: {Action} {Shares} shares of {FundSymbol}", 
                        clientId, isBuy ? "Buy" : "Sell", shares, fundSymbol);
                    
                    var portfolio = await GetPortfolioAsync(clientId);
                    var holding = portfolio.Holdings.FirstOrDefault(h => h.FundSymbol == fundSymbol);
                    
                    if (isBuy)
                    {
                        if (holding != null)
                        {
                            // Update existing holding
                            var newTotalShares = holding.Shares + shares;
                            var newCostBasis = holding.CostBasis + (shares * price);
                            
                            holding.Shares = newTotalShares;
                            holding.CostBasis = newCostBasis;
                            holding.CurrentPrice = price;
                            holding.LastUpdated = DateTime.UtcNow;
                        }
                        else
                        {
                            // Create new holding
                            portfolio.Holdings.Add(new Holding
                            {
                                FundSymbol = fundSymbol,
                                Shares = shares,
                                CurrentPrice = price,
                                CostBasis = shares * price,
                                LastUpdated = DateTime.UtcNow
                            });
                        }
                    }
                    else // Sell
                    {
                        if (holding == null || holding.Shares < shares)
                        {
                            _logger.LogWarning("Insufficient shares for sale: client {ClientId}, fund {FundSymbol}", 
                                clientId, fundSymbol);
                            return false;
                        }
                        
                        holding.Shares -= shares;
                        holding.CurrentPrice = price;
                        holding.LastUpdated = DateTime.UtcNow;
                        
                        // Remove holding if no shares left
                        if (holding.Shares == 0)
                        {
                            portfolio.Holdings.Remove(holding);
                        }
                    }
                    
                    portfolio.TotalValue = portfolio.Holdings.Sum(h => h.MarketValue);
                    portfolio.LastUpdated = DateTime.UtcNow;
                    
                    await Task.Delay(40); // Simulate database update
                    
                    return true;
                });
            });
        }

        private void InitializeSamplePortfolios()
        {
            // Sample portfolio data
            var samplePortfolio = new Portfolio
            {
                ClientId = "CLIENT001",
                Holdings = new List<Holding>
                {
                    new Holding
                    {
                        FundSymbol = "VANGUARD500",
                        Shares = 100,
                        CurrentPrice = 350.00m,
                        CostBasis = 30000.00m,
                        LastUpdated = DateTime.UtcNow.AddDays(-1)
                    },
                    new Holding
                    {
                        FundSymbol = "FIDELITYBOND",
                        Shares = 50,
                        CurrentPrice = 110.00m,
                        CostBasis = 5000.00m,
                        LastUpdated = DateTime.UtcNow.AddDays(-2)
                    }
                },
                TotalValue = 40500.00m,
                LastUpdated = DateTime.UtcNow
            };
            
            _portfolios.TryAdd("CLIENT001", samplePortfolio);
        }
    }
}