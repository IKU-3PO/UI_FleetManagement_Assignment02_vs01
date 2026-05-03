namespace UI_FleetManagement_Assignment02_vs01;

{
    /// <summary>
    /// Abstrakte Basisklasse für alle Fahrzeuge.
    /// </summary>
    public abstract class Fahrzeug
    {
        /// <summary>
        /// Amtliches Kennzeichen des Fahrzeugs.
        /// </summary>
        public string Kennzeichen { get; protected set; }

        /// <summary>
        /// Hersteller des Fahrzeugs.
        /// </summary>
        public string Hersteller { get; protected set; }

        /// <summary>
        /// Modellbezeichnung.
        /// </summary>
        public string Modell { get; protected set; }

        /// <summary>
        /// Baujahr des Fahrzeugs.
        /// </summary>
        public int Baujahr { get; protected set; }

        private double _kilometerstand;

        /// <summary>
        /// Aktueller Kilometerstand (kann nur erhöht werden).
        /// </summary>
        public double Kilometerstand
        {
            get => _kilometerstand;
            protected set
            {
                if (value < _kilometerstand)
                    throw new ArgumentException("Kilometerstand kann nicht zurückgehen");

                _kilometerstand = value;
            }
        }

        /// <summary>
        /// Motor des Fahrzeugs (Komposition).
        /// </summary>
        public IMotor Motor { get; protected set; }

        // =========================
        // OBSERVER PATTERN START
        // =========================

        private List<IObserver> observers = new List<IObserver>();

        public void Attach(IObserver observer)
        {
            observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            observers.Remove(observer);
        }

        protected void Notify(string message)
        {
            foreach (var obs in observers)
            {
                obs.Update(message);
            }
        }

        // =========================
        // OBSERVER PATTERN ENDE
        // =========================

        /// <summary>
        /// Fährt eine bestimmte Strecke.
        /// </summary>
        public abstract void Fahren(double kilometer);

        /// <summary>
        /// Berechnet den Verbrauch für eine Strecke.
        /// </summary>
        public abstract double BerechneVerbrauch(double kilometer);

        /// <summary>
        /// Gibt eine textuelle Beschreibung des Fahrzeugs zurück.
        /// </summary>
        public abstract string GetFahrzeugInfo();

        /// <summary>
        /// Initialisiert ein Fahrzeug mit Basisdaten.
        /// </summary>
        protected Fahrzeug(
            string kennzeichen,
            string hersteller,
            string modell,
            int baujahr,
            IMotor motor)
        {
            Kennzeichen = kennzeichen ?? throw new ArgumentNullException(nameof(kennzeichen));
            Hersteller = hersteller ?? throw new ArgumentNullException(nameof(hersteller));
            Modell = modell ?? throw new ArgumentNullException(nameof(modell));
            Baujahr = baujahr;
            Motor = motor ?? throw new ArgumentNullException(nameof(motor));
        }
    }
}