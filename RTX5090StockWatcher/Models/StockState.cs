namespace RTX5090StockWatcher.Models
{
    public class StockState
    {
        public bool IsInStock { get; set; }

        public DateTime LastCheckedUtc { get; set; }

        public DateTime LastUpdatedUtc { get; set; }
    }
}
