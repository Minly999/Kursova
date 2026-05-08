using System;
using System.IO;

namespace SortingApp.UI.IO
{
    public static class FileManager
    {
        /// <summary>
        /// Saves an integer array to a text file, with elements separated by spaces.
        /// </summary>
        public static void SaveArrayToFile(string filePath, int[] array)
        {
            if (array == null || array.Length == 0)
            {
                throw new ArgumentException("Cannot save an empty or null array.");
            }

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                for (int i = 0; i < array.Length; i++)
                {
                    writer.Write(array[i]);

                    if (i < array.Length - 1)
                    {
                        writer.Write(" ");
                    }
                }
            }
        }

        /// <summary>
        /// Loads and parses an integer array from a text file.
        /// </summary>
        public static int[] LoadArrayFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("The specified file does not exist.");
            }

            string content = File.ReadAllText(filePath);

            string[] stringNumbers = content.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            int[] array = new int[stringNumbers.Length];

            for (int i = 0; i < stringNumbers.Length; i++)
            {
                if (!int.TryParse(stringNumbers[i], out int parsedNumber))
                {
                    throw new FormatException($"Invalid data format in file. '{stringNumbers[i]}' is not a valid integer.");
                }
                array[i] = parsedNumber;
            }

            return array;
        }
    }
}