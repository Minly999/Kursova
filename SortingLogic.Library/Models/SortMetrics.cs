using System;

namespace SortingLogic.Library.Models
{
    public class SortMetrics
    {
        public TimeSpan ExecutionTime { get; set; }
        public long Comparisons { get; set; }
        public long Swaps { get; set; }
    }
}