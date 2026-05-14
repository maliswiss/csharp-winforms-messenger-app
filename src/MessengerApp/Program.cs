using System;
using System.Windows.Forms;

/// <summary>
/// MessengerApp - Eine WinForms-basierte Chat-Anwendung mit zwei Fenstern.
/// Demonstriert Events, Delegates und das Observer-Pattern in C#.
/// Erstellt im Rahmen des Moduls PROG2 an der GIBB HF Informatik.
/// </summary>
namespace MessengerApp
{
    /// <summary>
    /// Einstiegspunkt der MessengerApp-Anwendung.
    /// Initialisiert die Windows Forms Konfiguration und startet das Hauptformular.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Hauptmethode der Anwendung.
        /// Startet die Windows Forms Applikation mit dem <see cref="MainForm"/>.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Windows Forms Konfiguration initialisieren
            ApplicationConfiguration.Initialize();
            // Hauptformular starten
            Application.Run(new MainForm());
        }
    }
}
