namespace Ex04.Menus.Interfaces
{
    public abstract class MenuItem : IMenuItem
    {
        protected readonly string r_ItemName;

        protected MenuItem(string i_ItemName)
        {
            this.r_ItemName = i_ItemName;
        }

        public string ItemName
        {
            get
            {
                return this.r_ItemName;
            }
        }

        public abstract void Show();
    }
}
