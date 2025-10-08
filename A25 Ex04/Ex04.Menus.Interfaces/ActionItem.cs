namespace Ex04.Menus.Interfaces
{
    public class ActionItem : MenuItem
    {
        private readonly IActionItem r_Action;

        public ActionItem(string i_ItemName, IActionItem i_Action) : base(i_ItemName)
        {
            this.r_Action = i_Action;
        }

        public override void Show()
        {
            r_Action.Execute();
        }
    }
}
