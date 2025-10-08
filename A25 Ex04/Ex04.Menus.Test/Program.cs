namespace Ex04.Menus.Test
{
    class Program
    {
        public static void Main()
        {
            InterfaceTest interfaceTest = new InterfaceTest();
            EventsTest eventsTest = new EventsTest();

            interfaceTest.InitializeMenu();
            eventsTest.InitializeMenu();
        }
    }
}
