namespace MessengerApp
{
    /// <summary>
    /// Designer-generierter Teil der <see cref="ChatWindow"/> Klasse.
    /// Enthaelt die UI-Komponenteninitialisierung und das Layout.
    /// </summary>
    partial class ChatWindow
    {
        /// <summary>
        /// Container fuer die verwalteten Komponenten des Formulars.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// ListBox zur Anzeige des Chatverlaufs.
        /// Verwendet OwnerDraw-Modus fuer benutzerdefinierte Darstellung.
        /// </summary>
        private System.Windows.Forms.ListBox lstChat;

        /// <summary>
        /// Eingabefeld fuer neue Nachrichten.
        /// </summary>
        private System.Windows.Forms.TextBox txtMessage;

        /// <summary>
        /// Button zum Senden der eingegebenen Nachricht.
        /// </summary>
        private System.Windows.Forms.Button btnSend;

        /// <summary>
        /// Gibt die verwendeten Ressourcen frei.
        /// </summary>
        /// <param name="disposing"><c>true</c> wenn verwaltete Ressourcen freigegeben werden sollen.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Initialisiert alle UI-Komponenten des Chat-Fensters.
        /// Wird vom Designer automatisch generiert.
        /// </summary>
        /// <remarks>
        /// Erstellt folgende Steuerelemente:
        /// <list type="bullet">
        /// <item><description><see cref="lstChat"/> - Chatverlauf mit OwnerDraw-Modus (22px Zeilenhoehe)</description></item>
        /// <item><description><see cref="txtMessage"/> - Nachrichteneingabefeld</description></item>
        /// <item><description><see cref="btnSend"/> - Senden-Button</description></item>
        /// </list>
        /// </remarks>
        private void InitializeComponent()
        {
            lstChat = new ListBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            SuspendLayout();
            // 
            // lstChat - Chatverlauf-Anzeige
            // 
            lstChat.DrawMode = DrawMode.OwnerDrawFixed;
            lstChat.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstChat.FormattingEnabled = true;
            lstChat.ItemHeight = 22;
            lstChat.Location = new Point(25, 25);
            lstChat.Margin = new Padding(4);
            lstChat.Name = "lstChat";
            lstChat.Size = new Size(574, 400);
            lstChat.TabIndex = 0;
            lstChat.DrawItem += lstChat_DrawItem;
            lstChat.SelectedIndexChanged += lstChat_SelectedIndexChanged;
            // 
            // txtMessage - Nachrichteneingabefeld
            // 
            txtMessage.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtMessage.Location = new Point(25, 494);
            txtMessage.Margin = new Padding(4);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(436, 34);
            txtMessage.TabIndex = 1;
            // 
            // btnSend - Senden-Button
            // 
            btnSend.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSend.Location = new Point(481, 490);
            btnSend.Margin = new Padding(4);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(119, 42);
            btnSend.TabIndex = 2;
            btnSend.Text = "Senden";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // ChatWindow - Fenster-Konfiguration
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(630, 601);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(lstChat);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "ChatWindow";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chat";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
