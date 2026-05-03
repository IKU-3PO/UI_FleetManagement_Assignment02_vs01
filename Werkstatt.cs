namespace UI_FleetManagement_Assignment02_vs01

{
    public class Werkstatt : IObserver
    {
        public void Update(string message)
        {
            Console.WriteLine("🔧 Werkstatt: " + message);
        }
    }
}