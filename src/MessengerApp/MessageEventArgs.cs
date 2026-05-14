using System;

namespace MessengerApp
{
    /// <summary>
    /// Ereignisargumente fuer eine Chat-Nachricht.
    /// Enthaelt alle Informationen, die beim Senden einer Nachricht
    /// an den Empfaenger weitergegeben werden.
    /// </summary>
    /// <remarks>
    /// Diese Klasse wird als Parameter fuer das <see cref="ChatWindow.MessageSent"/> Ereignis verwendet.
    /// Sie ist als <c>sealed</c> deklariert, da keine Ableitung vorgesehen ist.
    /// </remarks>
    public sealed class MessageEventArgs : EventArgs
    {
        /// <summary>
        /// Erstellt eine neue Instanz der <see cref="MessageEventArgs"/> Klasse.
        /// Der Zeitstempel wird automatisch auf den aktuellen Zeitpunkt gesetzt.
        /// </summary>
        /// <param name="from">Der Name des Absenders (z.B. "A" oder "B").</param>
        /// <param name="text">Der Nachrichtentext.</param>
        public MessageEventArgs(string from, string text)
        {
            From = from;
            Text = text;
            Time = DateTime.Now;
        }

        /// <summary>
        /// Der Name des Absenders der Nachricht.
        /// </summary>
        public string From { get; }

        /// <summary>
        /// Der Textinhalt der Nachricht.
        /// </summary>
        public string Text { get; }

        /// <summary>
        /// Der Zeitstempel, wann die Nachricht gesendet wurde.
        /// </summary>
        public DateTime Time { get; }
    }
}
