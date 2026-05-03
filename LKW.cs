namespace UI_FleetManagement_Assignment02_vs01


{
    /// <summary>
    /// Lastkraftwagen (LKW) mit Ladefunktionalität.
    /// </summary>
    public class LKW : Fahrzeug
    {
        /// <summary>
        /// Maximales Ladegewicht in Tonnen.
        /// </summary>
        public double MaxLadegewichtTonnen { get; private set; }

        /// <summary>
        /// Aktuelle Ladung des Fahrzeugs.
        /// </summary>
        public Ladung AktuelleLadung { get; private set; }

        /// <summary>
        /// Erstellt einen neuen LKW.
        /// </summary>
        /// <param name="kennzeichen">Kennzeichen des Fahrzeugs</param>
        /// <param name="hersteller">Hersteller</param>
        /// <param name="modell">Modellbezeichnung</param>
        /// <param name="baujahr">Baujahr</param>
        /// <param name="motor">Motor des Fahrzeugs</param>
        /// <param name="maxLadegewicht">Maximales Ladegewicht in Tonnen</param>
        public LKW(string kennzeichen, string hersteller, string modell,
            int baujahr, IMotor motor, double maxLadegewicht)
            : base(kennzeichen, hersteller, modell, baujahr, motor)
        {
            MaxLadegewichtTonnen = maxLadegewicht;
            AktuelleLadung = new Ladung(maxLadegewicht);
        }

        /// <summary>
        /// Bewegt den LKW um eine bestimmte Strecke und berechnet den Verbrauch.
        /// </summary>
        /// <param name="kilometer">Zu fahrende Kilometer</param>
        public override void Fahren(double kilometer)
        {
            var verbrauch = BerechneVerbrauch(kilometer);
            Kilometerstand += kilometer;
            Motor.Starte();
            Console.WriteLine($"{GetFahrzeugInfo()} fährt {kilometer} km, Verbrauch: {verbrauch:F2} L");
            Motor.Stoppe();
        }

        /// <summary>
        /// Berechnet den Verbrauch für die angegebene Strecke unter Berücksichtigung der Beladung.
        /// </summary>
        /// <param name="kilometer">Kilometeranzahl</param>
        /// <returns>Verbrauch in Litern</returns>
        public override double BerechneVerbrauch(double kilometer)
        {
            var grundverbrauch = 25.0; // Liter pro 100km
            var ladungsFaktor = 1 + (AktuelleLadung.GewichtTonnen / MaxLadegewichtTonnen) * 0.3;
            return (kilometer / 100.0) * grundverbrauch * ladungsFaktor;
        }

        /// <summary>
        /// Liefert eine textuelle Beschreibung des LKWs.
        /// </summary>
        /// <returns>Fahrzeuginformationen</returns>
        public override string GetFahrzeugInfo()
        {
            return $"LKW: {Hersteller} {Modell} ({Baujahr}) | Kennzeichen: {Kennzeichen}\n" +
                   $"Motor: {Motor.Typ} {Motor.LeistungKW}kW | Kilometerstand: {Kilometerstand:N0} km\n" +
                   $"Max. Ladegewicht: {MaxLadegewichtTonnen}t | Aktuelle Ladung: {AktuelleLadung.GewichtTonnen}t";
        }
    }
}
