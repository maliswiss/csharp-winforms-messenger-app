namespace MessengerApp
{
    /// <summary>
    /// Designer-generierter Teil der <see cref="MainForm"/> Klasse.
    /// Enthaelt die UI-Komponenteninitialisierung und das Layout des Hauptfensters.
    /// </summary>
    partial class MainForm
    {
        /// <summary>
        /// Container fuer die verwalteten Komponenten des Hauptformulars.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Button zum Oeffnen des Chat-Fensters A.
        /// </summary>
        private System.Windows.Forms.Button btnOpenA;

        /// <summary>
        /// Button zum Oeffnen des Chat-Fensters B.
        /// </summary>
        private System.Windows.Forms.Button btnOpenB;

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
        /// Initialisiert alle UI-Komponenten des Hauptfensters.
        /// Erstellt die Buttons zum Oeffnen der Chat-Fenster A und B.
        /// Wird vom Designer automatisch generiert.
        /// </summary>
        private void InitializeComponent()
        {
            btnOpenA = new Button();
            btnOpenB = new Button();
            SuspendLayout();
            // 
            // btnOpenA - Button fuer Fenster A
            // 
            btnOpenA.BackColor = Color.White;
            btnOpenA.Cursor = Cursors.Hand;
            btnOpenA.FlatStyle = FlatStyle.System;
            btnOpenA.Location = new Point(127, 120);
            btnOpenA.Margin = new Padding(4);
            btnOpenA.Name = "btnOpenA";
            btnOpenA.Size = new Size(196, 40);
            btnOpenA.TabIndex = 0;
            btnOpenA.Text = "Fenster A oeffnen";
            btnOpenA.UseVisualStyleBackColor = false;
            btnOpenA.Click += btnOpenA_Click;
            // 
            // btnOpenB - Button fuer Fenster B
            // 
            btnOpenB.Cursor = Cursors.Hand;
            btnOpenB.FlatStyle = FlatStyle.System;
            btnOpenB.Location = new Point(127, 189);
            btnOpenB.Margin = new Padding(4);
            btnOpenB.Name = "btnOpenB";
            btnOpenB.Size = new Size(196, 40);
            btnOpenB.TabIndex = 1;
            btnOpenB.Text = "Fenster B oeffnen";
            btnOpenB.UseVisualStyleBackColor = true;
            btnOpenB.Click += btnOpenB_Click;
            // 
            // MainForm - Hauptfenster-Konfiguration
            // 
            AutoScaleDimensions = new SizeF(12F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(454, 385);
            Controls.Add(btnOpenB);
            Controls.Add(btnOpenA);
            Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Messenger";
            Load += MainForm_Load;
            ResumeLayout(false);
        }
    }
}
