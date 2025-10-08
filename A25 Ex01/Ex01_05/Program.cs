using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ex01_04;

namespace Ex01_05
{
    class Program
    {
        public static void Main()
        {
            numberStatistics();
        }

        private static void numberStatistics()
        {
            Console.Write("Please enter a number with 9 digits: ");
            string userInput = Console.ReadLine();

            while (!isValidInput(userInput))
            {
                Console.WriteLine("Invalid input. Please enter a number with 9 digits.");
                userInput = Console.ReadLine();
            }

            countDigitsGreaterThanUnitsDigit(userInput);
            countDigitsThatDividedByFour(userInput);
            calculateMaxMinDigitRatio(userInput);
            calculateDigitCombinations(userInput);
        }

        private static bool isValidInput(string i_userInput)
        {
            bool isValidInput = true;

            if (i_userInput.Length != 9 || !(Ex01_04.Program.IsContainsOnlyDigits(i_userInput)))
            {
                isValidInput = false;
            }

            return isValidInput;
        }

        private static void countDigitsGreaterThanUnitsDigit(string i_userInput)
        {
            int count = 0;
            int unitsDigit = i_userInput[i_userInput.Length - 1];

            for (int i = 0; i < i_userInput.Length - 1; i++)
            {
                if (i_userInput[i] > unitsDigit)
                {
                    count++;
                }
            }

            Console.WriteLine($"The count of digits greater than the units digit in {i_userInput} is {count}");
        }

        private static void countDigitsThatDividedByFour(string i_userInput)
        {
            int count = 0;

            foreach (char digit in i_userInput)
            {
                if ((digit - '0') % 4 == 0)
                {
                    count++;
                }
            }

            Console.WriteLine($"The count of digits that are divisible by four in {i_userInput} is {count}");
        }

        private static void calculateMaxMinDigitRatio(string i_userInput)
        {
            int minDigit = 9, maxDigit = 1;

            foreach (char digit in i_userInput)
            {
                int currentDigit = digit - '0';
                if (currentDigit > 0)
                {
                    minDigit = Math.Min(minDigit, currentDigit);
                    maxDigit = Math.Max(maxDigit, currentDigit);
                }
            }

            Console.WriteLine($"The ratio between the max digit and min digit in {i_userInput} is {((double)maxDigit / minDigit):F2}");
        }

        private static void calculateDigitCombinations(string i_userInput)
        {
            int[] digitCount = new int[10];
            int count = 0;

            foreach (char digit in i_userInput)
            {
                digitCount[digit - '0']++;
            }

            for (int i = 0; i < 10; i++)
            {
                count += calculateCombinationsOfTwo(digitCount[i]);
            }

            Console.WriteLine($"The number of pairs of identical digits in {i_userInput} is {count}");

        }

        private static int calculateCombinationsOfTwo(int i_numberOfOptions)
        {
            return (i_numberOfOptions < 2) ? 0 : (i_numberOfOptions * (i_numberOfOptions - 1)) / 2;
        }
    }
}