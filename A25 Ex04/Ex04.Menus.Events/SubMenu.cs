namespace Ex04.Menus.Events
{
    public class SubMenu : BaseMenu
    {
        public SubMenu(string i_Title) : base(i_Title)
        {
        }

        protected override void OnActionTriggered()
        {
            Show();
        }

        protected override string GetExitOptionText()
        {
            return "Back";
        }
    }
}
