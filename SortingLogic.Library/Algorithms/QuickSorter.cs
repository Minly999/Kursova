using System;
using System.Diagnostics;
using SortingLogic.Library.Enums;
using SortingLogic.Library.Interfaces;
using SortingLogic.Library.Models;

namespace SortingLogic.Library.Algorithms
{
    public class QuickSorter : ISorter
    {
        private long _comparisons;
        private long _swaps;
        private SortOrder _currentOrder;

        public SortMetrics Sort(int[] array, SortOrder order)
        {
            _comparisons = 0;
            _swaps = 0;
            _currentOrder = order;

            var stopwatch = Stopwatch.StartNew();

            if (array.Length > 1)
            {
                SortRecursively(array, 0, array.Length - 1);
            }

            stopwatch.Stop();

            return new SortMetrics
            {
                ExecutionTime = stopwatch.Elapsed,
                Comparisons = _comparisons,
                Swaps = _swaps
            };
        }

        private void SortRecursively(int[] array, int left, int right, int depth = 0)
        {
            if (depth > 3000)
            {
                throw new InvalidOperationException("Recursion limit exceeded. Array is too unbalanced for QuickSort.");
            }

            if (left < right)
            {
                int q = Partition(array, left, right);
                SortRecursively(array, left, q - 1, depth + 1);
                SortRecursively(array, q + 1, right, depth + 1);
            }
        }

        private int Partition(int[] array, int left, int right)
        {
            int pivot = array[right];
            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                _comparisons++;

                bool shouldSwap = _currentOrder == SortOrder.Ascending
                    ? array[j] <= pivot
                    : array[j] >= pivot;

                if (shouldSwap)
                {
                    i++;
                    Swap(array, i, j);
                }
            }

            Swap(array, i + 1, right);
            return i + 1;
        }

        private void Swap(int[] array, int i, int j)
        {
            if (i != j)
            {
                int temp = array[i];
                array[i] = array[j];
                array[j] = temp;
                _swaps++;
            }
        }
    }
}