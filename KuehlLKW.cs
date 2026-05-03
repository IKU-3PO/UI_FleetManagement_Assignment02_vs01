namespace UI_FleetManagement_Assignment02_vs01;


{
    /// <summary>
    /// Kühl-LKW mit einstellbarer Temperatur.
    /// </summary>
    public class KuehlLKW : LKW, IRefridgerated
    
    {
        /// <summary>Zieltemperatur in °C.</summary>
        public double TargetTemperature { get; set; }

        /// <summary>Aktuelle Temperatur im Fahrzeug in °C.</summary>
        public double CurrentTemperature { get; private set; }

        /// <summary>Gibt an, ob die Kühlung aktiv ist.</summary>
        public bool IsRefrigerationActive { get; private set; }

        /// <summary>
        /// Erstellt einen neuen Kühl-LKW.
        /// </summary>
        /// <param name="kennzeichen">Fahrzeugkennzeichen</param>
        /// <param name="hersteller">Hersteller</param>
        /// <param name="modell">Modell</param>
        /// <param name="baujahr">Baujahr</param>
        /// <param name="motor">Motor des Fahrzeugs</param>
        /// <param name="maxLadegewicht">Maximales Ladegewicht in Tonnen</param>
        public KuehlLKW(string kennzeichen, string hersteller, string modell,
            int baujahr, IMotor motor, double maxLadegewicht)
            : base(kennzeichen, hersteller, modell, baujahr, motor, maxLadegewicht)
        {
        }

        /// <summary>Stellt die Kühltemperatur ein.</summary>
        /// <param name="celsius">Temperatur in °C</param>
        public void SetTemperature(double celsius)
        {
            if (celsius < -30 || celsius > 10)
                throw new ArgumentException("Temperatur außerhalb des Bereichs");

            TargetTemperature = celsius;
            CurrentTemperature = celsius;
            IsRefrigerationActive = true;
        }

        /// <summary>Liefert eine textuelle Beschreibung des Kühl-LKWs.</summary>
        public override string GetFahrzeugInfo()
        {
            return $"Kühl-LKW: {Hersteller} {Modell} ({Baujahr}) | Kennzeichen: {Kennzeichen}\n" +
                   $"Motor: {Motor.Typ} {Motor.LeistungKW}kW | Kilometerstand: {Kilometerstand:N0} km\n" +
                   $"Max. Ladegewicht: {MaxLadegewichtTonnen}t | Aktuelle Ladung: {AktuelleLadung.GewichtTonnen}t\n" +
                   $"Kühltemperatur: {TargetTemperature}°C | Kühlung: {(IsRefrigerationActive ? "Aktiv" : "Aus")}";
        }
    }
}
