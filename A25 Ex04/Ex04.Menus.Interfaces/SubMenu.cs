namespace Ex04.Menus.Interfaces
{
    public class SubMenu : BaseMenu
    {
        public SubMenu(string i_Title) : base(i_Title)
        {
        }

        protected override string GetExitOptionText()
        {
            return "Back";
        }
    }
}
