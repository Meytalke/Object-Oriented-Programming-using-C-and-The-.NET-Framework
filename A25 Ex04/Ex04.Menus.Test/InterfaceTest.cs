using Ex04.Menus.Interfaces;

namespace Ex04.Menus.Test
{
    public class InterfaceTest
    {
        public void InitializeMenu()
        {
            MainMenu mainMenu = new MainMenu("Interface Main Menu");

            mainMenu.AddNewSubMenuItem(createLettersAndVersionMenu());
            mainMenu.AddNewSubMenuItem(createCurrentDateTimeMenu());
            mainMenu.Show();
        }

        private SubMenu createLettersAndVersionMenu()
        {
            SubMenu subMenu = new SubMenu("Letters and Version");

            subMenu.AddMenuItem("Show Version", new ShowVersion());
            subMenu.AddMenuItem("Count Lowercase Letters", new ShowCountLowercaseLetters());

            return subMenu;
        }

        private SubMenu createCurrentDateTimeMenu()
        {
            SubMenu subMenu = new SubMenu("Show Current Date/Time");

            subMenu.AddMenuItem("Show Current Time", new ShowCurrentTime());
            subMenu.AddMenuItem("Show Current Date", new ShowCurrentDate());

            return subMenu;
        }
    }
}
