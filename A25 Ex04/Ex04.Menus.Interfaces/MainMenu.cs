namespace Ex04.Menus.Interfaces
{
    public class MainMenu : BaseMenu
    {
        public MainMenu(string i_Title) : base(i_Title)
        {
        }

        protected override string GetExitOptionText()
        {
            return "Exit";
        }
    }
}
