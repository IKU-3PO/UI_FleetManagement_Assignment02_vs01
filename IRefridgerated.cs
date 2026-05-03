namespace UI_FleetManagement_Assignment02_vs01;

{
    /// <summary>
    /// Schnittstelle für Kühlfahrzeuge.
    /// </summary>
    public interface IRefridgerated
    {
        /// <summary>Zieltemperatur in °C.</summary>
        double TargetTemperature { get; set; }

        /// <summary>Aktuelle Temperatur im Fahrzeug in °C.</summary>
        double CurrentTemperature { get; }

        /// <summary>Gibt an, ob die Kühlung aktiv ist.</summary>
        bool IsRefrigerationActive { get; }

        /// <summary>Temperatur auf einen bestimmten Wert einstellen.</summary>
        /// <param name="celsius">Zieltemperatur in Grad Celsius</param>
        void SetTemperature(double celsius);
    }
}