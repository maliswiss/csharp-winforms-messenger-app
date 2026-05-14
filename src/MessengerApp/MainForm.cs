using System;
using System.Windows.Forms;

namespace MessengerApp
{
    /// <summary>
    /// Hauptformular der MessengerApp.
    /// Verwaltet die beiden Chat-Fenster und stellt Buttons
    /// zum Oeffnen der Fenster A und B bereit.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Das MainForm dient als zentrale Steuerung der Anwendung.
    /// Es erstellt und verbindet die <see cref="ChatWindow"/> Instanzen
    /// miteinander, sobald beide Fenster geoeffnet sind.
    /// </para>
    /// <para>
    /// Die Chat-Fenster werden links und rechts neben dem Hauptfenster positioniert
    /// und folgen dem Hauptfenster bei Verschiebung.
    /// </para>
    /// </remarks>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Referenz auf das Chat-Fenster A (linke Seite).
        /// Wird <c>null</c> wenn das Fenster geschlossen wird.
        /// </summary>
        private ChatWindow? _windowA;

        /// <summary>
        /// Referenz auf das Chat-Fenster B (rechte Seite).
        /// Wird <c>null</c> wenn das Fenster geschlossen wird.
        /// </summary>
        private ChatWindow? _windowB;

        /// <summary>
        /// Erstellt eine neue Instanz des Hauptformulars.
        /// Initialisiert die UI-Komponenten und registriert den Move-EventHandler.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            // Event fuer Fensterverschiebung registrieren
            Move += MainForm_Move;
        }

        /// <summary>
        /// Event-Handler fuer den "Fenster A oeffnen"-Button.
        /// Erstellt ein neues Chat-Fenster A links neben dem Hauptfenster
        /// und verbindet es mit Fenster B, falls dieses bereits geoeffnet ist.
        /// </summary>
        /// <param name="sender">Der Button, der das Event ausgeloest hat.</param>
        /// <param name="e">Die Ereignisargumente.</param>
        private void btnOpenA_Click(object sender, EventArgs e)
        {
            if (_windowA == null || _windowA.IsDisposed)
            {
                // Neues Fenster A erstellen und links positionieren
                _windowA = new ChatWindow("A");
                _windowA.StartPosition = FormStartPosition.Manual;
                _windowA.Location = new Point(this.Left - _windowA.Width - 20, this.Top);
                _windowA.FormClosed += (_, _) => _windowA = null;

                // Gegenseitige Verbindung herstellen, falls B bereits offen ist
                TryConnectWindows();

                _windowA.Show();
            }
            else
            {
                // Bestehendes Fenster in den Vordergrund bringen
                _windowA.Focus();
            }
        }

        /// <summary>
        /// Event-Handler fuer den "Fenster B oeffnen"-Button.
        /// Erstellt ein neues Chat-Fenster B rechts neben dem Hauptfenster
        /// und verbindet es mit Fenster A, falls dieses bereits geoeffnet ist.
        /// </summary>
        /// <param name="sender">Der Button, der das Event ausgeloest hat.</param>
        /// <param name="e">Die Ereignisargumente.</param>
        private void btnOpenB_Click(object sender, EventArgs e)
        {
            if (_windowB == null || _windowB.IsDisposed)
            {
                // Neues Fenster B erstellen und rechts positionieren
                _windowB = new ChatWindow("B");
                _windowB.StartPosition = FormStartPosition.Manual;
                _windowB.Location = new Point(this.Right + 20, this.Top);
                _windowB.FormClosed += (_, _) => _windowB = null;

                // Gegenseitige Verbindung herstellen, falls A bereits offen ist
                TryConnectWindows();

                _windowB.Show();
            }
            else
            {
                // Bestehendes Fenster in den Vordergrund bringen
                _windowB.Focus();
            }
        }

        /// <summary>
        /// Versucht die beiden Chat-Fenster gegenseitig zu verbinden.
        /// Die Verbindung wird nur hergestellt, wenn beide Fenster existieren
        /// und nicht disposed sind.
        /// </summary>
        /// <remarks>
        /// Verwendet <see cref="ChatWindow.ConnectPartner"/> fuer die gegenseitige
        /// Event-Registrierung (bidirektionales Observer-Pattern).
        /// </remarks>
        private void TryConnectWindows()
        {
            // Pruefen, ob beide Fenster verfuegbar sind
            if (_windowA == null || _windowA.IsDisposed) return;
            if (_windowB == null || _windowB.IsDisposed) return;

            // Gegenseitige Event-Abonnements herstellen
            _windowA.ConnectPartner(_windowB);
            _windowB.ConnectPartner(_windowA);
        }

        /// <summary>
        /// Event-Handler fuer die Verschiebung des Hauptfensters.
        /// Aktualisiert die Position der Chat-Fenster, damit sie
        /// neben dem Hauptfenster bleiben.
        /// </summary>
        /// <param name="sender">Das Hauptformular.</param>
        /// <param name="e">Die Ereignisargumente.</param>
        private void MainForm_Move(object? sender, EventArgs e)
        {
            // Fenster A links neben dem Hauptfenster positionieren
            if (_windowA != null && !_windowA.IsDisposed)
            {
                _windowA.Location = new Point(this.Left - _windowA.Width - 20, this.Top);
            }

            // Fenster B rechts neben dem Hauptfenster positionieren
            if (_windowB != null && !_windowB.IsDisposed)
            {
                _windowB.Location = new Point(this.Right + 20, this.Top);
            }
        }

        /// <summary>
        /// Event-Handler fuer das Laden des Hauptformulars.
        /// Aktuell ohne Funktion implementiert.
        /// </summary>
        /// <param name="sender">Das Hauptformular.</param>
        /// <param name="e">Die Ereignisargumente.</param>
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Zukuenftige Initialisierungslogik
        }
    }
}
