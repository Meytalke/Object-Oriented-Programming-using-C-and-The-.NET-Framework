using System;

namespace Ex04.Menus.Events
{
    public class MenuItem
    {
        protected readonly string r_ItemName;
        public event Action ActionTriggered;

        public MenuItem(string i_MenuItemName)
        {
            r_ItemName = i_MenuItemName;
        }

        public string ItemName
        {
            get
            {
                return this.r_ItemName;
            }
        }

        protected virtual void OnActionTriggered()
        {
            ActionTriggered?.Invoke();
        }

        public void OnChosen()
        {
            OnActionTriggered();
        }
    }
}
