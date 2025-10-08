using System;
using Ex04.Menus.Interfaces;

namespace Ex04.Menus.Test
{
    public class ShowCurrentTime : IActionItem
    {
        public static void ShowCurrentTimeAction()
        {
            Console.WriteLine($"> Current Time is {DateTime.Now:HH:mm:ss}{Environment.NewLine}");
        }

        public void Execute()
        {
            ShowCurrentTimeAction();
        }
    }
}
