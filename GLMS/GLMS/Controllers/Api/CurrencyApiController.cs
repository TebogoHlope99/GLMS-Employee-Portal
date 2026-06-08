using Microsoft.AspNetCore.Mvc;
using GLMS.Services.Currency;

namespace GLMS.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrencyController : ControllerBase
    {
        private readonly ICurrencyConversionStrategy _currencyStrategy;

        public CurrencyController(ICurrencyConversionStrategy currencyStrategy)
        {
            _currencyStrategy = currencyStrategy;
        }

        [HttpGet("convert")]
        public async Task<ActionResult<decimal>> Convert([FromQuery] decimal usd)
        {
            try
            {
                var zar = await _currencyStrategy.ConvertToZAR(usd);
                return Ok(zar);
            }
            catch (Exception ex)
            {
                return StatusCode(503, $"Currency service unavailable: {ex.Message}");
            }
        }

        [HttpGet("rate-info")]
        public async Task<ActionResult> GetRateInfo()
        {
            return Ok(new
            {
                Strategy = _currencyStrategy.StrategyName,
                Timestamp = DateTime.UtcNow
            });
        }
    }
}