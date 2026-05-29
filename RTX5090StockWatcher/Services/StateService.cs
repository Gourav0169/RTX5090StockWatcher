using RTX5090StockWatcher.Models;
using System.Text.Json;

namespace RTX5090StockWatcher.Services
{
    public class StateService
    {
        private const string FileName = "stockstate.json";

        public StockState GetState()
        {
            if (!File.Exists(FileName))
            {
                return new StockState
                {
                    IsInStock = false
                };
            }

            var json = File.ReadAllText(FileName);

            return JsonSerializer.Deserialize<StockState>(json) ?? new StockState();
        }

        public void SaveState(StockState state)
        {
            var json = JsonSerializer.Serialize(state);

            File.WriteAllText(FileName, json);
        }
    }
}
