using System;
using System.Collections.Generic;

namespace Ex04.Menus.Events
{
    public abstract class BaseMenu : MenuItem
    {
        protected readonly List<MenuItem> r_MenuItemList;

        public BaseMenu(string i_Title) : base(i_Title)
        {
            this.r_MenuItemList = new List<MenuItem>();
        }

        public List<MenuItem> MenuItemList
        {
            get
            {
                return this.r_MenuItemList;
            }
        }

        public void AddNewSubMenuItem(SubMenu i_SubMenu)
        {
            this.r_MenuItemList.Add(i_SubMenu);
        }

        public void AddNewMenuItem(string i_MenuItemName)
        {
            this.r_MenuItemList.Add(new MenuItem(i_MenuItemName));
        }

        public void Show()
        {
            Console.Clear();
            bool exit = false;

            while (!exit)
            {
                displayMenu();
                int userInput = getValidInput(r_MenuItemList.Count);

                if (userInput == 0)
                {
                    exit = true;
                    Console.Clear();
                }
                else
                {
                    handleMenuItemSelection(userInput - 1);
                }
            }
        }

        private void displayMenu()
        {
            Console.WriteLine($"** {ItemName} **");
            Console.WriteLine(new string('-', ItemName.Length + 6));
            for (int i = 0; i < r_MenuItemList.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {r_MenuItemList[i].ItemName}");
            }

            Console.WriteLine($"0. {GetExitOptionText()}");
        }

        private void handleMenuItemSelection(int i_Index)
        {
            r_MenuItemList[i_Index].OnChosen();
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
