using System;
using System.Drawing;
using System.Windows.Forms;
using System.Media;

namespace MessengerApp
{
    /// <summary>
    /// Repraesentiert ein einzelnes Chat-Fenster in der MessengerApp.
    /// Jedes Fenster kann Nachrichten senden und empfangen.
    /// Die Kommunikation erfolgt ueber das <see cref="MessageSent"/> Ereignis (Observer-Pattern).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Das ChatWindow verwendet Events zur Kommunikation mit dem Partnerfenster.
    /// Beim Senden einer Nachricht wird das <see cref="MessageSent"/> Event ausgeloest,
    /// welches vom verbundenen Partner empfangen wird.
    /// </para>
    /// <para>
    /// Verwendungsbeispiel:
    /// <code>
    /// var fensterA = new ChatWindow("A");
    /// var fensterB = new ChatWindow("B");
    /// fensterA.ConnectPartner(fensterB);
    /// fensterB.ConnectPartner(fensterA);
    /// </code>
    /// </para>
    /// </remarks>
    public partial class ChatWindow : Form
    {
        /// <summary>
        /// Der Name des Benutzers dieses Chat-Fensters.
        /// Wird im Fenstertitel und bei gesendeten Nachrichten angezeigt.
        /// </summary>
        private readonly string _myName;

        /// <summary>
        /// Referenz auf das verbundene Partner-Chatfenster.
        /// Kann <c>null</c> sein, wenn kein Partner verbunden ist.
        /// </summary>
        private ChatWindow? _partner;

        /// <summary>
        /// Internes Datenmodell fuer einen einzelnen Chat-Eintrag.
        /// Speichert Absender, Text, Zeitstempel und Ausrichtung (eigene/fremde Nachricht).
        /// </summary>
        /// <remarks>
        /// Diese Klasse ist als <c>sealed</c> deklariert, da sie nur intern
        /// innerhalb von <see cref="ChatWindow"/> verwendet wird.
        /// </remarks>
        private sealed class ChatItem
        {
            /// <summary>
            /// Erstellt einen neuen Chat-Eintrag.
            /// </summary>
            /// <param name="from">Name des Absenders.</param>
            /// <param name="text">Nachrichtentext.</param>
            /// <param name="time">Zeitstempel der Nachricht.</param>
            /// <param name="isMine"><c>true</c> wenn die Nachricht vom eigenen Benutzer stammt.</param>
            public ChatItem(string from, string text, DateTime time, bool isMine)
            {
                From = from;
                Text = text;
                Time = time;
                IsMine = isMine;
            }

            /// <summary>
            /// Der Name des Absenders.
            /// </summary>
            public string From { get; }

            /// <summary>
            /// Der Textinhalt der Nachricht.
            /// </summary>
            public string Text { get; }

            /// <summary>
            /// Der Zeitstempel der Nachricht.
            /// </summary>
            public DateTime Time { get; }

            /// <summary>
            /// Gibt an, ob die Nachricht vom eigenen Benutzer stammt.
            /// Wird fuer die Ausrichtung (links/rechts) und Farbgebung verwendet.
            /// </summary>
            public bool IsMine { get; }
        }

        /// <summary>
        /// Ereignis, das ausgeloest wird, wenn der Benutzer eine Nachricht sendet.
        /// Das verbundene Partnerfenster empfaengt dieses Ereignis
        /// ueber die Methode <see cref="Partner_MessageSent"/>.
        /// </summary>
        public event EventHandler<MessageEventArgs>? MessageSent;

        /// <summary>
        /// Erstellt ein neues Chat-Fenster mit dem angegebenen Benutzernamen.
        /// Initialisiert die UI-Komponenten und setzt den Fenstertitel.
        /// </summary>
        /// <param name="name">Der Name des Benutzers (z.B. "A" oder "B").</param>
        public ChatWindow(string name)
        {
            _myName = name;

            // Designer-generierte Komponenten initialisieren
            InitializeComponent();

            // Fenstertitel mit Benutzername setzen
            Text = "Chat - " + _myName;
            // Enter-Taste soll Nachricht senden
            txtMessage.KeyDown += txtMessage_KeyDown;
        }

        /// <summary>
        /// Verbindet dieses Fenster mit einem Partnerfenster.
        /// Abonniert das <see cref="MessageSent"/> Event des Partners,
        /// um eingehende Nachrichten zu empfangen.
        /// </summary>
        /// <param name="partner">Das zu verbindende Partnerfenster.</param>
        /// <remarks>
        /// Eine bestehende Verbindung wird vorher getrennt,
        /// um doppelte Event-Abonnements zu vermeiden.
        /// </remarks>
        public void ConnectPartner(ChatWindow partner)
        {
            // Bestehende Verbindung trennen (Speicherleck vermeiden)
            DisconnectPartner();

            _partner = partner;

            // Event des Partners abonnieren (Observer-Pattern)
            _partner.MessageSent += Partner_MessageSent;
        }

        /// <summary>
        /// Trennt die Verbindung zum aktuellen Partner.
        /// Meldet sich vom <see cref="MessageSent"/> Event ab,
        /// um Speicherlecks zu verhindern.
        /// </summary>
        public void DisconnectPartner()
        {
            if (_partner != null)
            {
                // Event-Abonnement aufheben
                _partner.MessageSent -= Partner_MessageSent;
                _partner = null;
            }
        }

        /// <summary>
        /// Event-Handler fuer den "Senden"-Button.
        /// Validiert die Eingabe, zeigt die eigene Nachricht an
        /// und loest das <see cref="MessageSent"/> Event aus.
        /// </summary>
        /// <param name="sender">Der Button, der das Event ausgeloest hat.</param>
        /// <param name="e">Die Ereignisargumente.</param>
        private void btnSend_Click(object sender, EventArgs e)
        {
            var text = txtMessage.Text;

            // Eingabevalidierung: Leere Nachrichten verhindern
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Bitte eine Nachricht eingeben.", "Fehler",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMessage.Focus();
                return;
            }

            var clean = text.Trim();

            // Eigene Nachricht in der Chat-Liste anzeigen
            AddToChat(new ChatItem(_myName, clean, DateTime.Now, isMine: true));

            // Event ausloesen - Partner empfaengt die Nachricht ueber sein Abonnement
            MessageSent?.Invoke(this, new MessageEventArgs(_myName, clean));

            // Eingabefeld leeren und Fokus setzen
            txtMessage.Clear();
            txtMessage.Focus();
        }

        /// <summary>
        /// Event-Handler fuer eingehende Nachrichten vom Partnerfenster.
        /// Wird aufgerufen, wenn der Partner das <see cref="MessageSent"/> Event ausloest.
        /// Verwendet <c>BeginInvoke</c> fuer Thread-sichere UI-Aktualisierung.
        /// </summary>
        /// <param name="sender">Das Partnerfenster, das die Nachricht gesendet hat.</param>
        /// <param name="e">Die Nachrichtendaten mit Absender, Text und Zeitstempel.</param>
        private void Partner_MessageSent(object? sender, MessageEventArgs e)
        {
            // Thread-Sicherheit: UI-Zugriff auf den Hauptthread umleiten
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Partner_MessageSent(sender, e)));
                return;
            }
            // Akustische Benachrichtigung bei neuer Nachricht
            SystemSounds.Asterisk.Play();
            // Partner-Nachricht in der Chat-Liste anzeigen
            AddToChat(new ChatItem(e.From, e.Text, e.Time, isMine: false));
        }

        /// <summary>
        /// Fuegt einen neuen Chat-Eintrag zur ListBox hinzu
        /// und scrollt automatisch zum neuesten Eintrag.
        /// </summary>
        /// <param name="item">Der hinzuzufuegende <see cref="ChatItem"/>.</param>
        private void AddToChat(ChatItem item)
        {
            lstChat.Items.Add(item);
            // Automatisch zum letzten Eintrag scrollen
            lstChat.TopIndex = lstChat.Items.Count - 1;
        }

        /// <summary>
        /// Zeichnet einen einzelnen Chat-Eintrag in der ListBox mit benutzerdefinierten Farben.
        /// Eigene Nachrichten werden in Blau (Bold) dargestellt,
        /// Partnernachrichten in Gruen (Regular).
        /// </summary>
        /// <param name="sender">Die ListBox, die das Zeichnen ausloest.</param>
        /// <param name="e">Die Zeichenargumente mit Grafikkontext und Index.</param>
        /// <remarks>
        /// Diese Methode wird durch <c>DrawMode.OwnerDrawFixed</c> der ListBox aktiviert.
        /// Die Darstellung umfasst: Zeitstempel, Absendername und Nachrichtentext.
        /// </remarks>
        private void lstChat_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();

            if (e.Index < 0)
                return;

            var item = (ChatItem)lstChat.Items[e.Index];

            // Darstellungsformat: Zeit + Name + Text
            var line = $"{item.Time:HH:mm:ss} {item.From}: {item.Text}";

            // Farbdefinition: Blau fuer eigene, Gruen fuer fremde Nachrichten
            using var mineBrush = new SolidBrush(Color.RoyalBlue);
            using var otherBrush = new SolidBrush(Color.DarkGreen);

            // Schriftart: Bold fuer eigene, Regular fuer fremde Nachrichten
            using var mineFont = new Font(Font, FontStyle.Bold);
            using var otherFont = new Font(Font, FontStyle.Regular);

            var brush = item.IsMine ? mineBrush : otherBrush;
            var font = item.IsMine ? mineFont : otherFont;

            // Zeichenbereich mit Einzug
            var bounds = e.Bounds;
            bounds.Inflate(-6, 0);

            // Ausrichtung: Eigene Nachrichten links, Partnernachrichten rechts
            var format = new StringFormat
            {
                LineAlignment = StringAlignment.Center,
                Alignment = item.IsMine ? StringAlignment.Near : StringAlignment.Far,
                Trimming = StringTrimming.EllipsisCharacter
            };

            e.Graphics.DrawString(line, font, brush, bounds, format);

            e.DrawFocusRectangle();
        }

        /// <summary>
        /// Wird aufgerufen, wenn das Fenster geschlossen wird.
        /// Trennt die Partnerverbindung, um Speicherlecks zu vermeiden.
        /// </summary>
        /// <param name="e">Die Ereignisargumente zum Schliessen des Formulars.</param>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // Partnerverbindung sauber trennen
            DisconnectPartner();
            base.OnFormClosed(e);
        }

        /// <summary>
        /// Event-Handler fuer Tastatureingaben im Nachrichtenfeld.
        /// Sendet die Nachricht, wenn die Enter-Taste gedrueckt wird.
        /// </summary>
        /// <param name="sender">Das Textfeld, das das Event ausgeloest hat.</param>
        /// <param name="e">Die Tastaturereignisargumente.</param>
        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Verhindert neue Zeile im Textfeld
                btnSend.PerformClick();    // Senden-Button programmatisch ausloesen
            }
        }

        /// <summary>
        /// Event-Handler fuer die Auswahlaenderung in der Chat-ListBox.
        /// Aktuell ohne Funktion implementiert.
        /// </summary>
        /// <param name="sender">Die ListBox.</param>
        /// <param name="e">Die Ereignisargumente.</param>
        private void lstChat_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Keine Aktion bei Auswahlwechsel
        }
    }
}
