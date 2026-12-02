using System;
using System.IO;

namespace C_Sharp_ExamPrep {
    class Program {
        private static int[] ReadArrayFromFile(string fileName) {
            string content = File.ReadAllText(fileName);

            if (content.Length == 0) {
                return new int[0];
            }

            string[] elements = content.Split(',', StringSplitOptions.RemoveEmptyEntries);

            int[] array = new int[elements.Length];

            for (int i = 0; i < elements.Length; i++) {
                array[i] = int.Parse(elements[i]);
            }

            return array;
        }

        private static int SecondHighest(int[] array) {
            int highest = 0;
            int secondHighest = 0;

            bool hasHighest = false;
            bool hasSecondHighest = false;

            for (int i = 0; i < array.Length; i++) {
                if (!hasHighest) {
                    highest = array[i];
                    hasHighest = true;
                }
                else if (array[i] > highest) {
                    secondHighest = highest;
                    hasSecondHighest = true;

                    highest = array[i];
                }
                else if (array[i] < highest) {
                    if (!hasSecondHighest || array[i] > secondHighest) {
                        secondHighest = array[i];
                        hasSecondHighest = true;
                    }
                }
            }

            if (hasSecondHighest) {
                return secondHighest;
            }

            return highest;
        }

        private static void PrintRange(long start, long end) {
            if (start == end) {
                Console.WriteLine(start);
            }
            else {
                Console.WriteLine(start + " - " + end);
            }
        }

        static void PrintMissingRanges(int[] array) {
            if (array.Length < 2) {
                return;
            }

            int[] sorted = new int[array.Length];

            for (int i = 0; i < array.Length; i++) {
                sorted[i] = array[i];
            }

            for (int i = 0; i < sorted.Length - 1; i++) {
                for (int j = 0; j < sorted.Length - 1 - i; j++) {
                    if (sorted[j] > sorted[j + 1]) {
                        int temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
                }
            }

            long nextExpected = (long)sorted[0] + 1;

            for (int i = 1; i < sorted.Length; i++) {
                long current = sorted[i];

                if (current > nextExpected) {
                    PrintRange(nextExpected, current - 1);
                }

                if (current >= nextExpected) {
                    nextExpected = current + 1;
                }
            }
        }

        internal static void Main(string[] args) {
            Console.Write("Enter the name of the file: ");
            string fileName = Console.ReadLine()!;
            int[] array = ReadArrayFromFile(fileName);

            if (array.Length == 0) {
                Console.WriteLine("Array is empty.");
                return;
            }

            Console.WriteLine("Second highest number: "
                + SecondHighest(array));

            Console.WriteLine("Missing ranges:");

            PrintMissingRanges(array);
        }
    }
}
