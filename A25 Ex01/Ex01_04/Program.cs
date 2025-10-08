using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex01_04
{
    public class Program
    {
        public static void Main()
        {
            stringAnalysis();
        }

        private static void stringAnalysis()
        {
            Console.Write("Please enter a string of length 10 that contains only digits or only letters: ");
            string userInput = Console.ReadLine();

            while (!isValidInput(userInput))
            {
                Console.WriteLine("Invalid input. Please enter a string of length 10 that contains only digits or only letters.");
                userInput = Console.ReadLine();
            }

            bool palindrome = isPalindrome(userInput, 0);
            Console.WriteLine($"The {userInput} is {(palindrome ? "" : "not ")}palindrome");

            if (IsContainsOnlyDigits(userInput))
            {
                isNumberDividedByFour(userInput);
            }

            if (isContainsOnlyLetters(userInput))
            {
                countOfLowCaseInString(userInput);
                isDescendingOrder(userInput);
            }
        }

        private static bool isValidInput(string i_userInput)
        {
            bool isValidInput = true;

            if (i_userInput.Length != 10 || !IsContainsOnlyDigits(i_userInput) && !isContainsOnlyLetters(i_userInput))
            {
                isValidInput = false;
            }

            return isValidInput;
        }

        public static bool IsContainsOnlyDigits(string i_userInput)
        {
            bool isContains = true;

            foreach (char c in i_userInput)
            {
                if (char.IsDigit(c) == false)
                {
                    isContains = false;
                }
            }

            return isContains;
        }

        private static bool isContainsOnlyLetters(string i_userInput)
        {
            bool isContains = true;

            foreach (char c in i_userInput)
            {
                if (!(char.IsUpper(c) || char.IsLower(c)))
                {
                    isContains = false;
                }
            }

            return isContains;
        }

        private static bool isPalindrome(string i_UserInput, int i_Index)
        {
            bool isValidPalindrome = true;

            if (i_Index < i_UserInput.Length / 2)
            {
                if (i_UserInput[i_Index] == i_UserInput[i_UserInput.Length - i_Index - 1])
                {
                    isValidPalindrome = isPalindrome(i_UserInput, i_Index + 1);
                }
                else
                {
                    isValidPalindrome = false;
                }
            }

            return isValidPalindrome;
        }

        private static void isNumberDividedByFour(string i_UserInput)
        {
            bool result = long.Parse(i_UserInput) % 4 == 0;
            Console.WriteLine($"The number {i_UserInput} is {(result ? "" : "not ")}divided by 4");
        }

        private static void countOfLowCaseInString(string i_UserInput)
        {
            int countOfLowCase = 0;

            foreach (char c in i_UserInput)
            {
                if (char.IsLower(c))
                {
                    countOfLowCase++;
                }
            }

            Console.WriteLine($"The number of lowercase letters in {i_UserInput} is {countOfLowCase}");
        }

        private static void isDescendingOrder(string i_UserInput)
        {
            bool isDescending = true;

            for (int i = 0; i < i_UserInput.Length - 1; i++)
            {
                if (i_UserInput[i] < i_UserInput[i + 1])
                {
                    isDescending = false;
                }
            }

            Console.WriteLine($"The number {i_UserInput} is { (isDescending ? "" : "not ") }in descending order");
        }
    }
}