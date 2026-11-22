namespace Display_Incidents_by_Technician
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstIncidents = new ListBox();
            SuspendLayout();
            // 
            // lstIncidents
            // 
            lstIncidents.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstIncidents.FormattingEnabled = true;
            lstIncidents.Location = new Point(71, 61);
            lstIncidents.Name = "lstIncidents";
            lstIncidents.Size = new Size(655, 312);
            lstIncidents.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstIncidents);
            Name = "Form1";
            Text = "Incidents By Technicians";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstIncidents;
        private ListBox listBox1;
    }
}
