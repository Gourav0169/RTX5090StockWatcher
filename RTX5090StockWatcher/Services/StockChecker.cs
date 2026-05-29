using HtmlAgilityPack;

namespace RTX5090StockWatcher.Services
{
    public class StockChecker
    {
        private readonly HttpClient _httpClient;

        public StockChecker(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> IsInStockAsync(string url)
        {
            var html = await _httpClient.GetStringAsync(url);

            var document = new HtmlDocument();

            document.LoadHtml(html);

            var stockNode = document.DocumentNode.SelectSingleNode("//p[contains(@class,'stock')]");

            if (stockNode == null)
                return false;

            var classValue = stockNode.GetAttributeValue("class", "");

            return classValue.Contains("in-stock", StringComparison.OrdinalIgnoreCase);
        }
    }
}
