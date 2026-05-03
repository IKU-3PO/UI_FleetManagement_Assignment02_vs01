using UI_FleetManagement_Assignment02_vs01;

class Program
{
    static void Main(string[] args)
    {
        // ===== COMPOSITION ROOT =====

        // Services
        IFahrzeugReport report = new ConsoleReport();
        var werkstatt = new Werkstatt();

        // Factory
        IFahrzeugFactory factory = new FahrzeugFactory();

        // Flottenmanager
        var flottenManager = new FlottenManager(factory, report, werkstatt);

        // Start
        flottenManager.Starten();
    }
}