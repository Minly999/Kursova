using System;
using System.Diagnostics;
using SortingLogic.Library.Enums;
using SortingLogic.Library.Interfaces;
using SortingLogic.Library.Models;

namespace SortingLogic.Library.Algorithms
{
    public class HeapSorter : ISorter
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
            int n = array.Length;

            for (int i = n / 2 - 1; i >= 0; i--)
            {
                Heapify(array, n, i);
            }

            for (int i = n - 1; i > 0; i--)
            {
                Swap(array, 0, i);
                Heapify(array, i, 0);
            }

            stopwatch.Stop();

            return new SortMetrics
            {
                ExecutionTime = stopwatch.Elapsed,
                Comparisons = _comparisons,
                Swaps = _swaps
            };
        }

        private void Heapify(int[] array, int n, int i)
        {
            int target = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < n)
            {
                _comparisons++;
                bool isPriority = _currentOrder == SortOrder.Ascending
                    ? array[left] > array[target]
                    : array[left] < array[target];

                if (isPriority) target = left;
            }

            if (right < n)
            {
                _comparisons++;
                bool isPriority = _currentOrder == SortOrder.Ascending
                    ? array[right] > array[target]
                    : array[right] < array[target];

                if (isPriority) target = right;
            }

            if (target != i)
            {
                Swap(array, i, target);
                Heapify(array, n, target);
            }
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