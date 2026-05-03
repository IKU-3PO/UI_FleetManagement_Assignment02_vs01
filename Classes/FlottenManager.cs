namespace UI_FleetManagement_Assignment02_vs01;

using System;
using System.Collections.Generic;
using System.Linq;

public class FlottenManager
{
    // ===== ABHÄNGIGKEITEN (Pure DI) =====
    private readonly IFahrzeugFactory _factory;
    private readonly IFahrzeugReport _report;
    private readonly Werkstatt _werkstatt;

    // ===== DATEN =====
    private List<Fahrzeug> _fuhrpark;

    // ===== KONSTRUKTOR =====
    public FlottenManager(
        IFahrzeugFactory factory,
        IFahrzeugReport report,
        Werkstatt werkstatt)
    {
        _factory = factory;
        _report = report;
        _werkstatt = werkstatt;

        _fuhrpark = new List<Fahrzeug>();
    }

    // =========================================================
    // 🚀 START
    // =========================================================
    public void Starten()
    {
        _report.Log("=== ALPENLOGISTIK – TAGESABLAUF ===\n");

        FlottenAufbau();
        Tagesablauf();
        PatternShowcase();
        Statistiken();
    }

    // =========================================================
    // 🚗 SZENARIO 1: FLOTTENAUFBAU
    // =========================================================
    private void FlottenAufbau()
    {
        _fuhrpark = new List<Fahrzeug>();

        _fuhrpark.Add(_factory.Create("PKW"));
        _fuhrpark.Add(_factory.Create("LKW"));
        _fuhrpark.Add(_factory.Create("ELEKTRO"));
        _fuhrpark.Add(_factory.Create("KUEHL"));
        _fuhrpark.Add(_factory.Create("GEFAHRGUT"));

        for (int i = 0; i < 5; i++)
        {
            _fuhrpark.Add(_factory.CreateRandom());
        }

        _report.Log($"Flotte erstellt: {_fuhrpark.Count} Fahrzeuge");
        _report.Log(new string('-', 60));
    }

    // =========================================================
    // 🕒 SZENARIO 2: TAGESABLAUF
    // =========================================================
    private void Tagesablauf()
    {
        _report.Log("=== TAGESABLAUF ===\n");

        int zeit = 6;

        foreach (var fahrzeug in _fuhrpark)
        {
            fahrzeug.Attach(_werkstatt);

            _report.Log($"{zeit}:00 - {fahrzeug.GetFahrzeugInfo()}");

            fahrzeug.Fahren(150);

            double verbrauch = fahrzeug.BerechneVerbrauch(150);
            _report.Log($"Verbrauch: {verbrauch:F2}");

            // ===== Typ-spezifisch =====
            if (fahrzeug is LKW lkw)
            {
                lkw.AktuelleLadung.Beladen(15.5, "Stückgut");
                _report.Log($"Beladen: {lkw.AktuelleLadung.GewichtTonnen} t");
            }

            if (fahrzeug is IElectricVehicle ev)
            {
                ev.Charge(10);
                _report.Log($"Batterie: {ev.BatteryLevel:F1} kWh");
            }

            if (fahrzeug is IRefridgerated kuehl)
            {
                kuehl.SetTemperature(-18);
                _report.Log($"Kühlung aktiv: {kuehl.IsRefrigerationActive}");
            }

            zeit += 2;

            _report.Log(new string('-', 60));
        }
    }

    // =========================================================
    // 🎭 SZENARIO 3: PATTERN SHOWCASE
    // =========================================================
    private void PatternShowcase()
    {
        _report.Log("\n=== PATTERN SHOWCASE ===");

        // Observer
        var testFahrzeug = _factory.Create("ELEKTRO");
        testFahrzeug.Attach(_werkstatt);

        _report.Log("Observer: Werkstatt reagiert automatisch");

        // Factory Demo (FIXED: kein unbekannter Typ mehr!)
        var neuesFahrzeug = _factory.CreateRandom();
        _report.Log($"Factory: neues Fahrzeug erstellt ({neuesFahrzeug.GetType().Name})");

        _report.Log("Patterns funktionieren und sind erweiterbar");
    }

    // =========================================================
    // 📊 STATISTIKEN
    // =========================================================
    private void Statistiken()
    {
        _report.Log("\n=== STATISTIKEN ===");

        _report.Log($"Fahrzeuge gesamt: {_fuhrpark.Count}");
        _report.Log($"Gesamtkilometer: {_fuhrpark.Sum(f => f.Kilometerstand):N0} km");
        _report.Log($"Elektrofahrzeuge: {_fuhrpark.OfType<IElectricVehicle>().Count()}");
        _report.Log($"LKW: {_fuhrpark.OfType<LKW>().Count()}");
        _report.Log($"Kühlfahrzeuge: {_fuhrpark.OfType<IRefridgerated>().Count()}");
    }
}