using System;
using Ex04.Menus.Interfaces;

namespace Ex04.Menus.Test
{
    public class ShowCurrentDate : IActionItem
    {
        public static void ShowCurrentDateAction()
        {
            Console.WriteLine($"> Current Time is {DateTime.Now:dd/MM/yyyy}{Environment.NewLine}");
        }

        public void Execute()
        {
            ShowCurrentDateAction();
        }
    }
}
