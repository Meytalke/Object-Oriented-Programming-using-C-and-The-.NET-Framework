using Ex04.Menus.Events;

namespace Ex04.Menus.Test
{
    public class EventsTest
    {
        public void InitializeMenu()
        {
            MainMenu mainMenu = new MainMenu("Delegates Main Menu");

            mainMenu.AddNewSubMenuItem(createLettersAndVersionMenu());
            mainMenu.AddNewSubMenuItem(createCurrentDateTimeMenu());
            mainMenu.Show();
        }

        private SubMenu createLettersAndVersionMenu()
        {
            SubMenu subMenu = new SubMenu("Letters and Version");

            subMenu.AddNewMenuItem("Show Version");
            subMenu.MenuItemList[0].ActionTriggered += ShowVersion.ShowVersionAction;
            subMenu.AddNewMenuItem("Count Lowercase Letters");
            subMenu.MenuItemList[1].ActionTriggered += ShowCountLowercaseLetters.ShowCountLowercaseLettersAction;

            return subMenu;
        }

        private SubMenu createCurrentDateTimeMenu()
        {
            SubMenu subMenu = new SubMenu("Show Current Date/Time");

            subMenu.AddNewMenuItem("Show Current Time");
            subMenu.MenuItemList[0].ActionTriggered += ShowCurrentTime.ShowCurrentTimeAction;
            subMenu.AddNewMenuItem("Show Current Date");
            subMenu.MenuItemList[1].ActionTriggered += ShowCurrentDate.ShowCurrentDateAction;

            return subMenu;
        }
    }
}
