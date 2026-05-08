using SortingLogic.Library.Enums;
using SortingLogic.Library.Models;

namespace SortingLogic.Library.Interfaces
{
    public interface ISorter
    {
        SortMetrics Sort(int[] array, SortOrder order);
    }
}