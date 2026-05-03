namespace UI_FleetManagement_Assignment02_vs01

{
    /// <summary>
    /// Zustandsangabe für Motoren.
    /// </summary>
    public enum MotorZustand
    {
        /// <summary>
        /// Motor ist neu oder gerade gewartet.
        /// </summary>
        NeuOderGewartet,

        /// <summary>
        /// Motor ist funktionsfähig, aber Wartung ist nötig.
        /// </summary>
        FunktionsfaehigAberWartungNoetig,

        /// <summary>
        /// Motor ist defekt.
        /// </summary>
        Defekt
    }
}