


namespace UI_FleetManagement_Assignment02_vs01
{
    class Program
    {
        static void Main(string[] args)
        {
            var fuhrpark = new List<Fahrzeug>();

            // === Factory Pattern verwenden ===
            fuhrpark.Add(FahrzeugFactory.CreateFahrzeug("PKW"));
            fuhrpark.Add(FahrzeugFactory.CreateFahrzeug("LKW"));
            fuhrpark.Add(FahrzeugFactory.CreateFahrzeug("ELEKTRO"));

            // === Zusätzliche Fahrzeuge (optional direkt erstellt) ===
            fuhrpark.Add(new KuehlLKW(
                "S-IJ 7890", "Mercedes", "Actros", 2021,
                new DieselMotor(320, 27),
                25));

            fuhrpark.Add(new GefahrgutLKW(
                "S-MN 6789",
                "MAN",
                "TGS",
                2020,
                new DieselMotor(400, 30),
                35,
                "Klasse A",
                true,
                new DateTime(2023, 6, 15)
            ));

            Console.WriteLine("=== ALPENLOGISTIK FUHRPARK-VERWALTUNG ===\n");

            // === Observer erstellen ===
            var werkstatt = new Werkstatt();

            // === Fahrzeuge ausgeben & Aktionen ===
            foreach (var fahrzeug in fuhrpark)
            {
                // Observer anhängen
                fahrzeug.Attach(werkstatt);

                Console.WriteLine(fahrzeug.GetFahrzeugInfo());

                // Aktion 1: Fahren
                fahrzeug.Fahren(150);

                // Aktion 2: Verbrauch
                double verbrauch = fahrzeug.BerechneVerbrauch(150);
                string einheit = fahrzeug.Motor.Typ == "Elektro" ? "kWh" : "Liter";
                Console.WriteLine($"Verbrauch für 150km: {verbrauch:F2} {einheit}");

                // Aktion 3: Typ-spezifisch
                switch (fahrzeug)
                {
                    case IRefridgerated kuehl:
                        kuehl.SetTemperature(-18);
                        Console.WriteLine(
                            $"Kühltemperatur: {kuehl.TargetTemperature}°C | Kühlung: " +
                            $"{(kuehl.IsRefrigerationActive ? "Aktiv" : "Aus")}");
                        break;

                    case IElectricVehicle eAuto:
                        eAuto.Charge(10);
                        Console.WriteLine(
                            $"Batterie: {eAuto.BatteryLevel:F1} kWh | Reichweite: {eAuto.RangeKm:F1} km");

                        // === Observer auslösen ===
                        if (fahrzeug is Elektrofahrzeug ef)
                        {
                            ef.CheckBattery();
                        }
                        break;

                    case LKW lkw:
                        lkw.AktuelleLadung.Beladen(15.5, "Stückgut");
                        Console.WriteLine($"Beladen: {lkw.AktuelleLadung.GewichtTonnen} t");
                        break;
                }

                Console.WriteLine(new string('-', 60));
            }

            ZeigeStatistiken(fuhrpark);
        }

        static void ZeigeStatistiken(List<Fahrzeug> fuhrpark)
        {
            Console.WriteLine("\n=== STATISTIKEN ===");
            Console.WriteLine($"Gesamte Fahrzeuge: {fuhrpark.Count}");
            Console.WriteLine($"Durchschnittliches Baujahr: {fuhrpark.Average(f => f.Baujahr):F0}");
            Console.WriteLine($"Gesamtkilometer: {fuhrpark.Sum(f => f.Kilometerstand):N0} km");

            Console.WriteLine($"Kühlfahrzeuge: {fuhrpark.OfType<IRefridgerated>().Count()}");
            Console.WriteLine($"Elektrofahrzeuge: {fuhrpark.OfType<IElectricVehicle>().Count()}");
        }
    }
}

