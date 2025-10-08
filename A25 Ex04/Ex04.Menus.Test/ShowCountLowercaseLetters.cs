using System;
using System.Linq;
using Ex04.Menus.Interfaces;

namespace Ex04.Menus.Test
{
    public class ShowCountLowercaseLetters : IActionItem
    {
        public static void ShowCountLowercaseLettersAction()
        {
            string userInput = Console.ReadLine();
            int lowercaseLettersCount = userInput.Count(char.IsLower);

            Console.WriteLine($"> There are {lowercaseLettersCount} lowercase letters in you text{Environment.NewLine}");
        }

        public void Execute()
        {
            ShowCountLowercaseLettersAction();
        }
    }
}
