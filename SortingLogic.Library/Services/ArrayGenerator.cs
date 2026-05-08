using System;
using SortingLogic.Library.Enums;

namespace SortingLogic.Library.Services
{
    public static class ArrayGenerator
    {
        private static readonly Random _random = new Random();

        public static int[] Generate(int size, GenerationMode mode, int min = -10000, int max = 10000)
        {
            if (size < 100 || size > 50000)
            {
                throw new ArgumentOutOfRangeException(nameof(size), "Array size must be strictly between 100 and 50000.");
            }

            if (min > max)
            {
                throw new ArgumentException("Minimum value must be less than the maximum value.");
            }

            int[] array = new int[size];

            for (int i = 0; i < size; i++)
            {
                array[i] = _random.Next(min, max + 1);
            }

            switch (mode)
            {
                case GenerationMode.Sorted:
                    Array.Sort(array);
                    break;
                case GenerationMode.Reversed:
                    Array.Sort(array);
                    Array.Reverse(array);
                    break;
                case GenerationMode.Random:
                default:
                    break;
            }

            return array;
        }
    }
}