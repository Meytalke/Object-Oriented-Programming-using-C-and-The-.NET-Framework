namespace Ex04.Menus.Events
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
