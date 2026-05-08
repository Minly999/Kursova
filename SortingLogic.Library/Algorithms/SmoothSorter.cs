using System;
using System.Diagnostics;
using SortingLogic.Library.Enums;
using SortingLogic.Library.Interfaces;
using SortingLogic.Library.Models;

namespace SortingLogic.Library.Algorithms
{
    public class SmoothSorter : ISorter
    {
        private long _comparisons;
        private long _swaps;
        private SortOrder _currentOrder;

        private static readonly int[] LeonardoNumbers = {
            1, 1, 3, 5, 9, 15, 25, 41, 67, 109, 177, 287, 465, 753,
            1219, 1973, 3193, 5167, 8361, 13529, 21891, 35421, 57313,
            92735, 150049, 242785, 392835, 635621, 1028457, 1664079,
            2692537, 4356617, 7049155, 11405773, 18454929, 29860703,
            48315633, 78176337, 126491971, 204668309, 331160281, 535828591,
            866988873, 1402817465
        };

        public SortMetrics Sort(int[] array, SortOrder order)
        {
            _comparisons = 0;
            _swaps = 0;
            _currentOrder = order;

            var stopwatch = Stopwatch.StartNew();

            if (array.Length > 1)
            {
                PerformSmoothSort(array);
            }

            stopwatch.Stop();

            return new SortMetrics
            {
                ExecutionTime = stopwatch.Elapsed,
                Comparisons = _comparisons,
                Swaps = _swaps
            };
        }

        private void PerformSmoothSort(int[] array)
        {
            int n = array.Length;
            int[] sizes = new int[64];
            int top = 0;

            for (int i = 0; i < n; i++)
            {
                if (top >= 2 && sizes[top - 2] == sizes[top - 1] + 1)
                {
                    top--;
                    sizes[top - 1]++;
                }
                else
                {
                    if (top >= 1 && sizes[top - 1] == 1)
                    {
                        sizes[top] = 0;
                    }
                    else
                    {
                        sizes[top] = 1;
                    }
                    top++;
                }
                Trinkle(array, i, sizes, top);
            }

            for (int i = n - 1; i > 0; i--)
            {
                int currentSizeIdx = sizes[top - 1];
                top--;

                if (currentSizeIdx >= 2)
                {
                    int rightChildSizeIdx = currentSizeIdx - 2;
                    int leftChildSizeIdx = currentSizeIdx - 1;

                    int rightChild = i - 1;
                    int leftChild = i - 1 - LeonardoNumbers[rightChildSizeIdx];

                    sizes[top] = leftChildSizeIdx;
                    top++;
                    Trinkle(array, leftChild, sizes, top);

                    sizes[top] = rightChildSizeIdx;
                    top++;
                    Trinkle(array, rightChild, sizes, top);
                }
            }
        }

        private void Trinkle(int[] array, int rootIndex, int[] sizes, int top)
        {
            int activeTreeIdx = top - 1;
            int currentRoot = rootIndex;

            while (activeTreeIdx > 0)
            {
                int currentSizeIdx = sizes[activeTreeIdx];
                int prevRoot = currentRoot - LeonardoNumbers[currentSizeIdx];

                _comparisons++;
                if (IsPriority(array[prevRoot], array[currentRoot]))
                {
                    bool swapWithPrev = true;

                    if (currentSizeIdx >= 2)
                    {
                        int rightChild = currentRoot - 1;
                        int leftChild = currentRoot - 1 - LeonardoNumbers[currentSizeIdx - 2];

                        _comparisons++;
                        if (IsPriority(array[leftChild], array[prevRoot]))
                        {
                            swapWithPrev = false;
                        }
                        else
                        {
                            _comparisons++;
                            if (IsPriority(array[rightChild], array[prevRoot]))
                            {
                                swapWithPrev = false;
                            }
                        }
                    }

                    if (swapWithPrev)
                    {
                        Swap(array, currentRoot, prevRoot);
                        currentRoot = prevRoot;
                        activeTreeIdx--;
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    break;
                }
            }
            Sift(array, currentRoot, sizes[activeTreeIdx]);
        }

        private void Sift(int[] array, int root, int sizeIdx)
        {
            int currentRoot = root;
            while (sizeIdx >= 2)
            {
                int rightChild = currentRoot - 1;
                int leftChild = currentRoot - 1 - LeonardoNumbers[sizeIdx - 2];

                int largerChild = leftChild;
                int nextSizeIdx = sizeIdx - 1;

                _comparisons++;
                if (IsPriority(array[rightChild], array[leftChild]))
                {
                    largerChild = rightChild;
                    nextSizeIdx = sizeIdx - 2;
                }

                _comparisons++;
                if (IsPriority(array[largerChild], array[currentRoot]))
                {
                    Swap(array, currentRoot, largerChild);
                    currentRoot = largerChild;
                    sizeIdx = nextSizeIdx;
                }
                else
                {
                    break;
                }
            }
        }

        private bool IsPriority(int elementA, int elementB)
        {
            return _currentOrder == SortOrder.Ascending ? elementA > elementB : elementA < elementB;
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