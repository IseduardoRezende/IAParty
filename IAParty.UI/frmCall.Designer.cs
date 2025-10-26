namespace IAParty.UI
{
    partial class FrmCall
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
            pbUser = new PictureBox();
            pbPersona = new PictureBox();
            btnRecord = new Button();
            btnParar = new Button();
            btnPararPersona = new Button();
            lblStatusPersona = new Label();
            cbProfile = new ComboBox();
            cbPersona = new ComboBox();
            lblProfile = new Label();
            lblPersona = new Label();
            ((System.ComponentModel.ISupportInitialize)pbUser).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPersona).BeginInit();
            SuspendLayout();
            // 
            // pbUser
            // 
            pbUser.Location = new Point(36, 165);
            pbUser.Name = "pbUser";
            pbUser.Size = new Size(569, 313);
            pbUser.TabIndex = 0;
            pbUser.TabStop = false;
            // 
            // pbPersona
            // 
            pbPersona.Location = new Point(913, 271);
            pbPersona.Name = "pbPersona";
            pbPersona.Size = new Size(195, 122);
            pbPersona.TabIndex = 1;
            pbPersona.TabStop = false;
            // 
            // btnRecord
            // 
            btnRecord.Location = new Point(169, 543);
            btnRecord.Name = "btnRecord";
            btnRecord.Size = new Size(116, 53);
            btnRecord.TabIndex = 2;
            btnRecord.Text = "Gravar";
            btnRecord.UseVisualStyleBackColor = true;
            btnRecord.Click += btnRecord_ClickAsync;
            // 
            // btnParar
            // 
            btnParar.Location = new Point(324, 543);
            btnParar.Name = "btnParar";
            btnParar.Size = new Size(116, 53);
            btnParar.TabIndex = 3;
            btnParar.Text = "Parar";
            btnParar.UseVisualStyleBackColor = true;
            btnParar.Click += btnParar_ClickAsync;
            // 
            // btnPararPersona
            // 
            btnPararPersona.Location = new Point(958, 409);
            btnPararPersona.Name = "btnPararPersona";
            btnPararPersona.Size = new Size(116, 53);
            btnPararPersona.TabIndex = 4;
            btnPararPersona.Text = "Parar";
            btnPararPersona.UseVisualStyleBackColor = true;
            btnPararPersona.Click += btnPararPersona_ClickAsync;
            // 
            // lblStatusPersona
            // 
            lblStatusPersona.AutoSize = true;
            lblStatusPersona.BackColor = SystemColors.Window;
            lblStatusPersona.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatusPersona.ForeColor = SystemColors.Desktop;
            lblStatusPersona.Location = new Point(923, 200);
            lblStatusPersona.Name = "lblStatusPersona";
            lblStatusPersona.Size = new Size(0, 38);
            lblStatusPersona.TabIndex = 5;
            // 
            // cbProfile
            // 
            cbProfile.FormattingEnabled = true;
            cbProfile.Location = new Point(191, 51);
            cbProfile.Name = "cbProfile";
            cbProfile.Size = new Size(333, 28);
            cbProfile.TabIndex = 7;
            cbProfile.SelectionChangeCommitted += cbProfile_SelectionChangeCommitted;
            // 
            // cbPersona
            // 
            cbPersona.FormattingEnabled = true;
            cbPersona.Location = new Point(923, 54);
            cbPersona.Name = "cbPersona";
            cbPersona.Size = new Size(359, 28);
            cbPersona.TabIndex = 8;
            cbPersona.SelectionChangeCommitted += cbPersona_SelectionChangeCommitted;
            // 
            // lblProfile
            // 
            lblProfile.AutoSize = true;
            lblProfile.BackColor = SystemColors.Window;
            lblProfile.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProfile.ForeColor = SystemColors.Desktop;
            lblProfile.Location = new Point(77, 45);
            lblProfile.Name = "lblProfile";
            lblProfile.Size = new Size(84, 31);
            lblProfile.TabIndex = 9;
            lblProfile.Text = "Profile:";
            // 
            // lblPersona
            // 
            lblPersona.AutoSize = true;
            lblPersona.BackColor = SystemColors.Window;
            lblPersona.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPersona.ForeColor = SystemColors.Desktop;
            lblPersona.Location = new Point(797, 51);
            lblPersona.Name = "lblPersona";
            lblPersona.Size = new Size(99, 31);
            lblPersona.TabIndex = 10;
            lblPersona.Text = "Persona:";
            // 
            // FrmCall
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveBorder;
            ClientSize = new Size(1436, 749);
            Controls.Add(lblPersona);
            Controls.Add(lblProfile);
            Controls.Add(cbPersona);
            Controls.Add(cbProfile);
            Controls.Add(lblStatusPersona);
            Controls.Add(btnPararPersona);
            Controls.Add(btnParar);
            Controls.Add(btnRecord);
            Controls.Add(pbPersona);
            Controls.Add(pbUser);
            Name = "FrmCall";
            Text = "Call";
            Activated += FrmCall_Activated;
            Load += FrmCall_LoadAsync;
            ((System.ComponentModel.ISupportInitialize)pbUser).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPersona).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbUser;
        private PictureBox pbPersona;
        private Button btnRecord;
        private Button btnParar;
        private Button btnPararPersona;
        private Label lblStatusPersona;
        private ComboBox cbProfile;
        private ComboBox cbPersona;
        private Label lblProfile;
        private Label lblPersona;
    }
}
