namespace UI_FleetManagement_Assignment02_vs01;

{
    /// <summary>
    /// Schnittstelle für Elektrofahrzeuge.
    /// </summary>
    public interface IElectricVehicle
    {
        /// <summary>Maximale Batteriekapazität (kWh).</summary>
        double BatteryCapacity { get; }

        /// <summary>Aktueller Batteriestand (kWh).</summary>
        double BatteryLevel { get; }

        /// <summary>Reichweite in km basierend auf Batteriestand.</summary>
        double RangeKm { get; }

        /// <summary>Lädt die Batterie um die angegebene kWh.</summary>
        void Charge(double kwh);
    }
}