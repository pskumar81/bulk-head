using Microsoft.AspNetCore.Mvc;
using PortfolioManagementService.Services;
using MutualFundOrderManagement.Common.Models;

namespace PortfolioManagementService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        private readonly IPortfolioService _portfolioService;
        private readonly ILogger<PortfolioController> _logger;

        public PortfolioController(IPortfolioService portfolioService, ILogger<PortfolioController> logger)
        {
            _portfolioService = portfolioService;
            _logger = logger;
        }

        [HttpGet("{clientId}")]
        public async Task<ActionResult<Portfolio>> GetPortfolio(string clientId)
        {
            try
            {
                var portfolio = await _portfolioService.GetPortfolioAsync(clientId);
                return Ok(portfolio);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving portfolio for client {ClientId}", clientId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{clientId}/holdings")]
        public async Task<ActionResult<IEnumerable<Holding>>> GetHoldings(string clientId)
        {
            try
            {
                var holdings = await _portfolioService.GetHoldingsAsync(clientId);
                return Ok(holdings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving holdings for client {ClientId}", clientId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{clientId}/value")]
        public async Task<ActionResult<decimal>> GetPortfolioValue(string clientId)
        {
            try
            {
                var value = await _portfolioService.GetPortfolioValueAsync(clientId);
                return Ok(new { ClientId = clientId, TotalValue = value });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving portfolio value for client {ClientId}", clientId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{clientId}/holdings/{fundSymbol}")]
        public async Task<ActionResult<Portfolio>> UpdateHolding(string clientId, string fundSymbol, [FromBody] UpdateHoldingRequest request)
        {
            try
            {
                var portfolio = await _portfolioService.UpdateHoldingAsync(clientId, fundSymbol, request.Shares, request.Price);
                return Ok(portfolio);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating holding for client {ClientId}, fund {FundSymbol}", clientId, fundSymbol);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("{clientId}/trades")]
        public async Task<ActionResult> ProcessTrade(string clientId, [FromBody] ProcessTradeRequest request)
        {
            try
            {
                var result = await _portfolioService.ProcessTradeAsync(clientId, request.FundSymbol, request.Shares, request.Price, request.IsBuy);
                
                if (result)
                    return Ok(new { Message = "Trade processed successfully" });
                else
                    return BadRequest("Trade could not be processed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing trade for client {ClientId}", clientId);
                return StatusCode(500, "Internal server error");
            }
        }
    }

    public class UpdateHoldingRequest
    {
        public decimal Shares { get; set; }
        public decimal Price { get; set; }
    }

    public class ProcessTradeRequest
    {
        public string FundSymbol { get; set; } = string.Empty;
        public decimal Shares { get; set; }
        public decimal Price { get; set; }
        public bool IsBuy { get; set; }
    }
}