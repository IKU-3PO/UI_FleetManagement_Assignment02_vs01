namespace UI_FleetManagement_Assignment02_vs01


{
    /// <summary>
    /// Repräsentiert einen PKW.
    /// </summary>
    public class PKW : Fahrzeug
    {
        /// <summary>
        /// Anzahl der Sitzplätze im PKW.
        /// </summary>
        public int Sitzplaetze { get; }

        /// <summary>
        /// Erstellt einen PKW mit Kennzeichen, Hersteller, Modell, Baujahr, Motor und Sitzplätzen.
        /// </summary>
        public PKW(
            string kennzeichen,
            string hersteller,
            string modell,
            int baujahr,
            IMotor motor,
            int sitzplaetze)
            : base(kennzeichen, hersteller, modell, baujahr, motor)
        {
            Sitzplaetze = sitzplaetze;
        }

        /// <summary>
        /// Fährt eine bestimmte Strecke.
        /// </summary>
        public override void Fahren(double kilometer)
        {
            if (kilometer <= 0)
                throw new ArgumentException("Kilometer müssen positiv sein");

            Kilometerstand += kilometer;
            Motor.Starte();
            Console.WriteLine($"PKW fährt {kilometer} km");
            Motor.Stoppe();
        }

        /// <summary>
        /// Berechnet den Verbrauch für eine Strecke.
        /// </summary>
        public override double BerechneVerbrauch(double kilometer)
        {
            return (kilometer / 100) * Motor.VerbrauchPro100Km;
        }

        /// <summary>
        /// Liefert Informationen über den PKW.
        /// </summary>
        public override string GetFahrzeugInfo()
        {
            return $"PKW: {Hersteller} {Modell} ({Baujahr}) | Kennzeichen: {Kennzeichen}\n" +
                   $"Motor: {Motor.Typ} {Motor.LeistungKW}kW | Kilometerstand: {Kilometerstand:N0} km";
        }
    }
}