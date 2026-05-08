using System;
using System.Diagnostics;
using SortingLogic.Library.Enums;
using SortingLogic.Library.Interfaces;
using SortingLogic.Library.Models;

namespace SortingLogic.Library.Algorithms
{
    public class IntroSorter : ISorter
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
                int depthLimit = 2 * (int)Math.Floor(Math.Log2(array.Length));
                IntroSortLoop(array, 0, array.Length - 1, depthLimit);
            }

            stopwatch.Stop();

            return new SortMetrics
            {
                ExecutionTime = stopwatch.Elapsed,
                Comparisons = _comparisons,
                Swaps = _swaps
            };
        }

        private void IntroSortLoop(int[] array, int left, int right, int depthLimit)
        {
            int size = right - left + 1;

            if (size < 16)
            {
                InsertionSort(array, left, right);
                return;
            }

            if (depthLimit == 0)
            {
                HeapSortSubarray(array, left, right);
                return;
            }

            int pivotIndex = Partition(array, left, right);
            IntroSortLoop(array, left, pivotIndex - 1, depthLimit - 1);
            IntroSortLoop(array, pivotIndex + 1, right, depthLimit - 1);
        }

        private void InsertionSort(int[] array, int left, int right)
        {
            for (int i = left + 1; i <= right; i++)
            {
                int key = array[i];
                int j = i - 1;

                while (j >= left)
                {
                    _comparisons++;
                    bool shouldShift = _currentOrder == SortOrder.Ascending ? array[j] > key : array[j] < key;

                    if (!shouldShift) break;

                    array[j + 1] = array[j];
                    _swaps++;
                    j--;
                }
                array[j + 1] = key;
            }
        }

        private void HeapSortSubarray(int[] array, int left, int right)
        {
            int n = right - left + 1;

            for (int i = n / 2 - 1; i >= 0; i--)
            {
                Heapify(array, n, i, left);
            }

            for (int i = n - 1; i >= 0; i--)
            {
                Swap(array, left, left + i);
                Heapify(array, i, 0, left);
            }
        }

        private void Heapify(int[] array, int n, int i, int offset)
        {
            int largest = i;
            int leftNode = 2 * i + 1;
            int rightNode = 2 * i + 2;

            if (leftNode < n)
            {
                _comparisons++;
                bool isGreater = _currentOrder == SortOrder.Ascending
                    ? array[offset + leftNode] > array[offset + largest]
                    : array[offset + leftNode] < array[offset + largest];

                if (isGreater) largest = leftNode;
            }

            if (rightNode < n)
            {
                _comparisons++;
                bool isGreater = _currentOrder == SortOrder.Ascending
                    ? array[offset + rightNode] > array[offset + largest]
                    : array[offset + rightNode] < array[offset + largest];

                if (isGreater) largest = rightNode;
            }

            if (largest != i)
            {
                Swap(array, offset + i, offset + largest);
                Heapify(array, n, largest, offset);
            }
        }

        private int Partition(int[] array, int left, int right)
        {
            int pivot = array[right];
            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                _comparisons++;
                bool shouldSwap = _currentOrder == SortOrder.Ascending ? array[j] <= pivot : array[j] >= pivot;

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