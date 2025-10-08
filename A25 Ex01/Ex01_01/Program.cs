using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex01_01
{
    class Program
    {
        public static void Main()
        {
            binarySeries();
        }

        private static void binarySeries()
        {
            int amountOfNumbers = 3, amountOfDigitsInBinaryNumber = 8, maxLongestSequence = 0;
            string binaryNumberWithLongestSequence = string.Empty;
            int[] decimalNumberArray = new int[amountOfNumbers];
            string[] binaryNumberArray = new string[amountOfNumbers];

            readBinaryNumbers(amountOfNumbers, amountOfDigitsInBinaryNumber, ref decimalNumberArray, ref binaryNumberArray, ref maxLongestSequence, ref binaryNumberWithLongestSequence);
            Array.Sort(decimalNumberArray);
            printdecimalNumberArray(decimalNumberArray);
            printTheAvarageOfdecimalNumberArray(decimalNumberArray);
            printLongestSequence(maxLongestSequence, binaryNumberWithLongestSequence);
            countTransitionsForArray(binaryNumberArray);
            findBinaryWithMostZerosAndLeastOnes(binaryNumberArray);
        }

        private static void readBinaryNumbers(int i_amountOfNumbers, int i_amountOfDigitsInBinaryNumber, ref int[] io_decimalNumberArray, ref string[] io_binaryNumberArray, ref int io_maxLongestSequence, ref string io_binaryNumberWithLongestSequence)
        {
            string binaryNumber = string.Empty;
            int indexForWhile = 0;

            Console.WriteLine($"Please enter {i_amountOfNumbers} binary numbers with {i_amountOfDigitsInBinaryNumber} digits");
            while (indexForWhile < i_amountOfNumbers)
            {
                binaryNumber = Console.ReadLine();

                if (isValidBinaryNumber(binaryNumber, i_amountOfDigitsInBinaryNumber))
                {
                    io_binaryNumberArray[indexForWhile] = binaryNumber;
                    int currentNumberOfLongestSequence = findLongestSequenceOfZerosOrOnes(binaryNumber);

                    if (io_maxLongestSequence < currentNumberOfLongestSequence)
                    {
                        io_maxLongestSequence = currentNumberOfLongestSequence;
                        io_binaryNumberWithLongestSequence = binaryNumber;
                    }
                    io_decimalNumberArray[indexForWhile++] = convertBinaryNumberToDecimalNumber(binaryNumber);
                }
                else
                {
                    Console.WriteLine($"The number {binaryNumber} is invalid, Please enter binary numbers with {i_amountOfDigitsInBinaryNumber} digits");
                }
            }
        }

        private static bool isValidBinaryNumber(string i_BinaryNumber, int i_amountOfDigitsInBinaryNumber)
        {
            bool isValidNumber = true;

            if (i_BinaryNumber.Length != i_amountOfDigitsInBinaryNumber)
            {
                isValidNumber = false;
            }

            for (int i = 0; i < i_BinaryNumber.Length; i++)
            {
                if (i_BinaryNumber[i] != '0' && i_BinaryNumber[i] != '1')
                {
                    isValidNumber = false;
                }
            }

            return isValidNumber;
        }

        private static int convertBinaryNumberToDecimalNumber(string i_BinaryNumber)
        {
            int decimalNumber = 0;

            for (int i = 0; i < i_BinaryNumber.Length; i++)
            {
                if (i_BinaryNumber[i] == '1')
                {
                    decimalNumber += (int)Math.Pow(2, i_BinaryNumber.Length - i - 1);
                }
            }

            return decimalNumber;
        }

        private static void printdecimalNumberArray(int[] i_decimalNumberArray)
        {
            StringBuilder builderForPrintDecimalNumberArray = new StringBuilder("The ascending order of decimal number array is: ");

            for (int i = 0; i < i_decimalNumberArray.Length; i++)
            {
                builderForPrintDecimalNumberArray.Append(i_decimalNumberArray[i]);
                if (i < i_decimalNumberArray.Length - 1)
                {
                    builderForPrintDecimalNumberArray.Append(", ");
                }
            }

            Console.WriteLine(builderForPrintDecimalNumberArray.ToString());
        }

        private static void printTheAvarageOfdecimalNumberArray(int[] i_decimalNumberArray)
        {
            double sumOfdecimalNumberArray = 0;

            for (int i = 0; i < i_decimalNumberArray.Length; i++)
            {
                sumOfdecimalNumberArray += i_decimalNumberArray[i];
            }

            Console.WriteLine(string.Format("The average of decimal number array is {0:F2}", sumOfdecimalNumberArray / i_decimalNumberArray.Length));
        }

        private static void printLongestSequence(int i_maxLongestSequence, string i_binaryNumberWithLongestSequence)
        {
            Console.WriteLine($"The longest sequence of zeros or ones is {i_maxLongestSequence} ({i_binaryNumberWithLongestSequence})");
        }

        private static int findLongestSequenceOfZerosOrOnes(string i_BinaryNumber)
        {
            int maxSequence = 1, currentCount = 1;

            for (int i = 1; i < i_BinaryNumber.Length; i++)
            {
                if (i_BinaryNumber[i] == i_BinaryNumber[i - 1])
                {
                    currentCount++;
                }
                else
                {
                    maxSequence = Math.Max(maxSequence, currentCount);
                    currentCount = 1;
                }
            }

            return Math.Max(maxSequence, currentCount);
        }

        private static int countBinaryTransitions(string i_BinaryNumber)
        {
            int countTransitions = 0;

            for (int i = 1; i < i_BinaryNumber.Length; i++)
            {
                if (i_BinaryNumber[i - 1] != i_BinaryNumber[i])
                {
                    countTransitions++;
                }
            }

            return countTransitions;
        }

        private static void countTransitionsForArray(string[] i_BinaryNumbersArray)
        {
            StringBuilder builderForTransitions = new StringBuilder("Number of transitions: ");

            for (int i = 0; i < i_BinaryNumbersArray.Length; i++)
            {
                int transitions = countBinaryTransitions(i_BinaryNumbersArray[i]);

                builderForTransitions.Append(string.Format("{0}({1})", transitions, i_BinaryNumbersArray[i]));
                if (i < i_BinaryNumbersArray.Length - 1)
                {
                    builderForTransitions.Append(", ");
                }
            }

            Console.WriteLine(builderForTransitions.ToString());
        }

        private static void amountOfZeroAndOnes(string i_BinaryNumber, ref int io_AmountOfZero, ref int io_AmoutOfOnes)
        {
            for (int i = 0; i < i_BinaryNumber.Length; i++)
            {
                if (i_BinaryNumber[i] == '0')
                {
                    io_AmountOfZero++;
                }
                else
                {
                    io_AmoutOfOnes++;
                }
            }
        }

        private static void findBinaryWithMostZerosAndLeastOnes(string[] i_BinaryNumbers)
        {
            int maxZeros = -1, minOnes = i_BinaryNumbers.Length + 1, decimalResult = -1;
            string binaryResult = string.Empty;

            for (int i = 0; i < i_BinaryNumbers.Length; i++)
            {
                int amountOfZero = 0, amountOfOnes = 0;

                amountOfZeroAndOnes(i_BinaryNumbers[i], ref amountOfZero, ref amountOfOnes);
                if (amountOfZero > maxZeros)
                {
                    maxZeros = amountOfZero;
                    minOnes = amountOfOnes;
                    binaryResult = i_BinaryNumbers[i];
                }
            }

            decimalResult = convertBinaryNumberToDecimalNumber(binaryResult);
            Console.WriteLine($"The number with most zeros and least ones is {decimalResult} (Binary: {binaryResult})");
        }
    }
}