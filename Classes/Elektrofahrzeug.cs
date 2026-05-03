namespace UI_FleetManagement_Assignment02_vs01


{
    /// <summary>
    /// Repräsentiert ein elektrisch betriebenes Fahrzeug.
    /// </summary>
    public class Elektrofahrzeug : Fahrzeug, IElectricVehicle
    {
        /// <summary>
        /// Maximale Batteriekapazität in kWh.
        /// </summary>
        public double BatteryCapacity { get; private set; }

        /// <summary>
        /// Aktueller Batterieladestand in kWh.
        /// </summary>
        public double BatteryLevel { get; private set; }

        /// <summary>
        /// Aktuelle Reichweite in Kilometern.
        /// </summary>
        public double RangeKm => (BatteryLevel / BatteryCapacity) * 300;

        /// <summary>
        /// Erstellt ein neues Elektrofahrzeug.
        /// </summary>
        public Elektrofahrzeug(
            string kennzeichen,
            string hersteller,
            string modell,
            int baujahr,
            IMotor motor,
            double batteryCapacity)
            : base(kennzeichen, hersteller, modell, baujahr, motor)
        {
            BatteryCapacity = batteryCapacity;
            BatteryLevel = batteryCapacity;
        }

        /// <summary>
        /// Lädt die Batterie um die angegebene Energiemenge.
        /// </summary>
        public void Charge(double kwh)
        {
            BatteryLevel += kwh;

            if (BatteryLevel > BatteryCapacity)
                BatteryLevel = BatteryCapacity;

            // 🔔 Observer informieren (optional)
            Notify($"Fahrzeug {Kennzeichen} wurde geladen. Aktueller Stand: {BatteryLevel:F1} kWh");
        }

        /// <summary>
        /// Fährt die angegebene Strecke und verbraucht Batterie.
        /// </summary>
        public override void Fahren(double kilometer)
        {
            if (kilometer > RangeKm)
                throw new InvalidOperationException("Nicht genug Batterie für diese Strecke");

            Kilometerstand += kilometer;
            BatteryLevel -= (kilometer / 300) * BatteryCapacity;

            Console.WriteLine(
                $"{GetFahrzeugInfo()} fährt {kilometer} km, verbleibende Batterie: {BatteryLevel:F1} kWh");

            // 🔔 WICHTIG: Batterie prüfen nach Fahrt
            CheckBattery();
        }

        /// <summary>
        /// Prüft den Batteriestand und benachrichtigt Observer.
        /// </summary>
        public void CheckBattery()
        {
            if (BatteryLevel < 20)
            {
                Notify($"⚠ Fahrzeug {Kennzeichen}: Batterie kritisch niedrig ({BatteryLevel:F1} kWh)");
            }
        }

        /// <summary>
        /// Berechnet den Energieverbrauch in kWh.
        /// </summary>
        public override double BerechneVerbrauch(double kilometer)
        {
            return (kilometer / 100) * (BatteryCapacity / 300) * 100;
        }

        /// <summary>
        /// Gibt eine Kurzbeschreibung des Fahrzeugs zurück.
        /// </summary>
        public override string GetFahrzeugInfo()
        {
            return $"Elektrofahrzeug {Hersteller} {Modell}, Kennzeichen {Kennzeichen}, " +
                   $"Batterie: {BatteryLevel:F1}/{BatteryCapacity} kWh";
        }
    }
}

