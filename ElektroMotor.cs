namespace UI_FleetManagement_Assignment02_vs01;


{
    /// <summary>
    /// Stellt einen elektrischen Motor dar.
    /// </summary>
    public class ElektroMotor : IMotor
    {
        /// <summary>
        /// Motortyp (Elektro).
        /// </summary>
        public string Typ => "Elektro";

        /// <summary>
        /// Motorleistung in Kilowatt.
        /// </summary>
        public double LeistungKW { get; private set; }

        /// <summary>
        /// Energieverbrauch in kWh pro 100 km.
        /// </summary>
        public double VerbrauchPro100Km { get; private set; }

        /// <summary>
        /// Aktueller Zustand des Motors.
        /// </summary>
        public MotorZustand Zustand { get; private set; }

        /// <summary>
        /// Maximale Batteriekapazität in kWh.
        /// </summary>
        public double BatteryCapacity { get; private set; }

        /// <summary>
        /// Aktueller Batterieladestand in kWh.
        /// </summary>
        public double BatteryLevel { get; private set; }

        /// <summary>
        /// Berechnete Reichweite in Kilometern.
        /// </summary>
        public double RangeKm => (BatteryLevel / VerbrauchPro100Km) * 100;

        private bool _istLaufend;

        /// <summary>
        /// Erstellt einen neuen Elektromotor.
        /// </summary>
        public ElektroMotor(double leistungKW, double batteryCapacity, double verbrauchPro100Km = 20)
        {
            LeistungKW = leistungKW;
            BatteryCapacity = batteryCapacity;
            BatteryLevel = batteryCapacity;
            VerbrauchPro100Km = verbrauchPro100Km;
            Zustand = MotorZustand.NeuOderGewartet;
        }

        /// <summary>
        /// Startet den Motor.
        /// </summary>
        public void Starte()
        {
            if (Zustand == MotorZustand.Defekt)
                throw new InvalidOperationException("Motor ist defekt!");

            _istLaufend = true;
        }

        /// <summary>
        /// Stoppt den Motor.
        /// </summary>
        public void Stoppe() => _istLaufend = false;

        /// <summary>
        /// Simuliert den Motorbetrieb über eine Zeitspanne.
        /// </summary>
        public void Fahren(double stunden)
        {
            double kmGefahren = stunden * 10;
            double verbrauch = (kmGefahren / 100.0) * VerbrauchPro100Km;

            if (verbrauch > BatteryLevel)
            {
                BatteryLevel = 0;
                Zustand = MotorZustand.Defekt;
                throw new InvalidOperationException("Batterie leer! Motor ausgefallen.");
            }

            BatteryLevel -= verbrauch;
        }

        /// <summary>
        /// Setzt den Motorzustand zurück.
        /// </summary>
        public void Warten() => Zustand = MotorZustand.NeuOderGewartet;

        /// <summary>
        /// Lädt die Batterie um die angegebene Energiemenge.
        /// </summary>
        public void Charge(double kwh)
        {
            if (kwh < 0)
                throw new ArgumentException("Ladung muss positiv sein");

            BatteryLevel += kwh;
            if (BatteryLevel > BatteryCapacity)
                BatteryLevel = BatteryCapacity;
        }
    }
}
