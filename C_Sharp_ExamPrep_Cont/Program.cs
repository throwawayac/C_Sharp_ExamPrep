using System;

namespace C_Sharp_ExamPrep_Cont {
    public class Program {
        private static char FirstNonRepeated(string text) {
            for (int i = 0; i < text.Length; i++) {
                int count = 0;

                for (int j = 0; j < text.Length; j++) {
                    if (text[i] == text[j]) {
                        count++;
                    }
                }

                if (count == 1) {
                    return text[i];
                }
            }

            return '\0';
        }

        private static string StringCompression(string text) {
            string result = "";

            int i = 0;

            while (i < text.Length) {
                char current = text[i];
                int count = 1;

                while (i + count < text.Length &&
                       text[i + count] == current) {
                    count++;
                }

                if (count > 1) {
                    result += count + "" + current;
                }
                else {
                    result += current;
                }

                i += count;
            }

            return result;
        }

        private static bool IsLetter(char c) {
            if ((c >= 'a' && c <= 'z') ||
                (c >= 'A' && c <= 'Z')) {
                return true;
            }

            return false;
        }

        private static string RemoveDuplicateWords(string text) {
            string result = "";
            string separator = "";

            int previousStart = -1;
            int previousLength = 0;

            int i = 0;

            while (i < text.Length) {
                if (!IsLetter(text[i])) {
                    separator += text[i];
                    i++;
                }
                else {
                    int start = i;

                    while (i < text.Length && IsLetter(text[i])) {
                        i++;
                    }

                    int wordLength = i - start;

                    bool isDuplicate = false;

                    if (previousStart != -1 &&
                        separator.Length == 1 &&
                        separator[0] == ' ' &&
                        wordLength == previousLength) {
                        bool equal = true;

                        for (int j = 0; j < wordLength; j++) {
                            if (text[previousStart + j] != text[start + j]) {
                                equal = false;
                                break;
                            }
                        }

                        if (equal) {
                            isDuplicate = true;
                        }
                    }

                    if (!isDuplicate) {
                        result += separator;

                        for (int j = start; j < i; j++) {
                            result += text[j];
                        }
                    }

                    previousStart = start;
                    previousLength = wordLength;
                    separator = "";
                }
            }

            result += separator;

            return result;
        }

        internal static void Main(string[] args) {
            string line = Console.ReadLine()!;

            while (line != null && line.Length > 0) {
                char first = FirstNonRepeated(line);

                if (first == '\0') {
                    Console.WriteLine("FirstNonRepeated: \\0");
                }
                else {
                    Console.WriteLine("FirstNonRepeated: '" + first + "'");
                }

                Console.WriteLine("StringCompression: "
                    + StringCompression(line));

                Console.WriteLine("RemoveDuplicateWords: "
                    + RemoveDuplicateWords(line));

                Console.WriteLine();

                line = Console.ReadLine()!;
            }
        }
    }
}
