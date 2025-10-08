using System;
using Ex04.Menus.Interfaces;

namespace Ex04.Menus.Test
{
    public class ShowVersion : IActionItem
    {
        public static void ShowVersionAction()
        {
            Console.WriteLine($"> App Version: 25.1.4.5480{Environment.NewLine}");
        }

        public void Execute()
        {
            ShowVersionAction();
        }
    }
}
