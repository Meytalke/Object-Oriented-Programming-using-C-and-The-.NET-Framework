using System;
using System.Collections.Generic;

namespace Ex04.Menus.Interfaces
{
    public abstract class BaseMenu : MenuItem
    {
        private readonly List<MenuItem> r_MenuItems;

        public BaseMenu(string i_Title) : base(i_Title)
        {
            this.r_MenuItems = new List<MenuItem>();
        }

        public List<MenuItem> MenuItems
        {
            get
            {
                return this.r_MenuItems;
            }
        }

        public void AddMenuItem(string i_ItemName, IActionItem i_Action)
        {
            r_MenuItems.Add(new ActionItem(i_ItemName, i_Action));
        }

        public void AddNewSubMenuItem(SubMenu i_SubMenu)
        {
            r_MenuItems.Add(i_SubMenu);
        }

        public override void Show()
        {
            Console.Clear();
            bool exit = false;

            while (!exit)
            {
                displayMenu();
                int userInput = getValidInput(r_MenuItems.Count);

                exit = handleUserChoice(userInput);
            }
        }

        private void displayMenu()
        {
            Console.WriteLine($"** {ItemName} **");
            Console.WriteLine(new string('-', ItemName.Length + 6));
            for (int i = 0; i < r_MenuItems.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {r_MenuItems[i].ItemName}");
            }

            Console.WriteLine($"0. {GetExitOptionText()}");
        }

        private bool handleUserChoice(int i_UserInput)
        {
            bool isExit = i_UserInput == 0;

            if (!isExit)
            {
                r_MenuItems[i_UserInput - 1].Show();
            }
            else
            {
                Console.Clear();
            }

            return isExit;
        }

        protected abstract string GetExitOptionText();

        private int getValidInput(int i_MaxOption)
        {
            int userInput;

            Console.WriteLine($"Please enter your choice (1-{i_MaxOption} or 0 to go back):");
            Console.Write(">> ");
            while (!int.TryParse(Console.ReadLine(), out userInput) || userInput < 0 || userInput > i_MaxOption)
            {
                Console.WriteLine($"Invalid input. Enter a number between 0 and {i_MaxOption}.");
            }

            return userInput;
        }
    }
}
