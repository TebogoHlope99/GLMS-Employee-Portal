using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Net.Http;

namespace GLMS.Services.Currency
{
    public interface ICurrencyConversionStrategy
    {
        Task<decimal> ConvertToZAR(decimal usdAmount);
        string StrategyName { get; }
    }
    public class LiveExchangeRateStrategy : ICurrencyConversionStrategy
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<LiveExchangeRateStrategy> _logger;
        private readonly string _apiUrl;
        private readonly IConfiguration _configuration;
        private readonly decimal _fallbackRate = 18.50m;

        public LiveExchangeRateStrategy(HttpClient httpClient,
                                        IConfiguration configuration,
                                        ILogger<LiveExchangeRateStrategy> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _apiUrl = configuration["ExchangeRateApi:BaseUrl"] ??
                      "https://api.exchangerate-api.com/v4/latest/USD";
            _configuration = configuration;
        }

        public string StrategyName => "Live Exchange Rate API";

        public async Task<decimal> ConvertToZAR(decimal usdAmount)
        {
            // Try multiple API endpoints
            var apiUrls = new[]
            {
                _configuration["ExchangeRateApi:BaseUrl"] ?? "https://api.exchangerate-api.com/v4/latest/USD",
                _configuration["ExchangeRateApi:AlternativeUrl"] ?? "https://open.er-api.com/v6/latest/USD",
                _configuration["ExchangeRateApi:BackupUrl"] ?? "https://api.frankfurter.app/latest?from=USD"
            };

            decimal? rate = null;
            Exception lastException = null;

            foreach (var apiUrl in apiUrls)
            {
                try
                {
                    _logger.LogInformation($"Attempting to fetch exchange rate from: {apiUrl}");
                    rate = await FetchExchangeRate(apiUrl);
                    if (rate.HasValue)
                    {
                        _logger.LogInformation($"Successfully fetched rate: 1 USD = {rate.Value} ZAR from {apiUrl}");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    _logger.LogWarning($"Failed to fetch from {apiUrl}: {ex.Message}");
                }
            }

            // Use fallback rate if all APIs fail
            if (!rate.HasValue)
            {
                _logger.LogWarning($"All APIs failed. Using fallback rate: 1 USD = {_fallbackRate} ZAR");
                rate = _fallbackRate;
            }

            var result = Math.Round(usdAmount * rate.Value, 2);
            _logger.LogInformation($"Converted {usdAmount} USD to {result} ZAR at rate {rate.Value}");
            return result;
        }

        private async Task<decimal?> FetchExchangeRate(string apiUrl)
        {
            try
            {
                var response = await _httpClient.GetAsync(apiUrl);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"API returned {response.StatusCode}: {apiUrl}");
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                _logger.LogDebug($"API Response: {json}");

                // Try to parse different API response formats
                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;

                // Format 1: ExchangeRate-API (rates.ZAR)
                if (root.TryGetProperty("rates", out var rates) && rates.TryGetProperty("ZAR", out var zarRate))
                {
                    return zarRate.GetDecimal();
                }

                // Format 2: Open Exchange Rates (rates.ZAR)
                if (root.TryGetProperty("rates", out var rates2) && rates2.TryGetProperty("ZAR", out var zarRate2))
                {
                    return zarRate2.GetDecimal();
                }

                // Format 3: Frankfurter API (rates.ZAR)
                if (root.TryGetProperty("rates", out var rates3) && rates3.TryGetProperty("ZAR", out var zarRate3))
                {
                    return zarRate3.GetDecimal();
                }

                // Format 4: Alternative structure
                if (root.TryGetProperty("conversion_rates", out var convRates) && convRates.TryGetProperty("ZAR", out var zarRate4))
                {
                    return zarRate4.GetDecimal();
                }

                _logger.LogWarning($"Could not find ZAR rate in response from {apiUrl}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error parsing API response from {apiUrl}");
                return null;
            }
        }
    }

    public class ExchangeRateResponse
    {
        public Dictionary<string, decimal> Rates { get; set; } = new();
    }
}
