using System;
using System.Collections.Generic;
using System.Text;

namespace RTX5090StockWatcher.Models
{
    public class EmailOptions
    {
        public string SenderEmail { get; set; } = string.Empty;
        public string ReceiverEmail { get; set; } = string.Empty;
        public string AppPassword { get; set; } = string.Empty;
    }
}
