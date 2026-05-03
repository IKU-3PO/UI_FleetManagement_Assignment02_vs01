namespace UI_FleetManagement_Assignment02_vs01;


{
    /// <summary>
    /// Stellt einen Dieselmotor dar.
    /// </summary>
    public class DieselMotor : IMotor
    {
        /// <summary>
        /// Typ des Motors.
        /// </summary>
        public string Typ => "Diesel";

        /// <summary>
        /// Motorleistung in Kilowatt.
        /// </summary>
        public double LeistungKW { get; private set; }

        /// <summary>
        /// Verbrauch in Litern pro 100 Kilometer.
        /// </summary>
        public double VerbrauchPro100Km { get; private set; }

        /// <summary>
        /// Aktueller Zustand des Motors.
        /// </summary>
        public MotorZustand Zustand { get; private set; }

        private int _betriebsstunden;
        private bool _istLaufend;

        /// <summary>
        /// Erstellt einen neuen Dieselmotor.
        /// </summary>
        public DieselMotor(double leistungKW, double verbrauchPro100Km)
        {
            LeistungKW = leistungKW;
            VerbrauchPro100Km = verbrauchPro100Km;
            Zustand = MotorZustand.NeuOderGewartet;
        }

        /// <summary>
        /// Startet den Motor.
        /// </summary>
        public void Starte() => _istLaufend = true;

        /// <summary>
        /// Stoppt den Motor.
        /// </summary>
        public void Stoppe() => _istLaufend = false;

        /// <summary>
        /// Simuliert den Motorbetrieb und aktualisiert den Zustand.
        /// </summary>
        public void Fahren(double stunden)
        {
            _betriebsstunden += (int)stunden;

            if (_betriebsstunden > 10000)
                Zustand = MotorZustand.Defekt;
            else if (_betriebsstunden > 5000)
                Zustand = MotorZustand.FunktionsfaehigAberWartungNoetig;
        }

        /// <summary>
        /// Führt eine Wartung durch.
        /// </summary>
        public void Warten() => Zustand = MotorZustand.NeuOderGewartet;
    }
}