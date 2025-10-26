namespace IAParty.UI
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblWelcome = new Label();
            btnPersona = new Button();
            btnProfile = new Button();
            btnCall = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(548, 110);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(112, 38);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "IA Party";
            // 
            // btnPersona
            // 
            btnPersona.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPersona.Location = new Point(345, 186);
            btnPersona.Name = "btnPersona";
            btnPersona.Size = new Size(157, 76);
            btnPersona.TabIndex = 1;
            btnPersona.Text = "Personas";
            btnPersona.UseVisualStyleBackColor = true;
            btnPersona.Click += btnPersona_Click;
            // 
            // btnProfile
            // 
            btnProfile.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnProfile.Location = new Point(548, 186);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(157, 76);
            btnProfile.TabIndex = 2;
            btnProfile.Text = "Profiles";
            btnProfile.UseVisualStyleBackColor = true;
            btnProfile.Click += btnProfile_Click;
            // 
            // btnCall
            // 
            btnCall.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCall.Location = new Point(742, 186);
            btnCall.Name = "btnCall";
            btnCall.Size = new Size(157, 76);
            btnCall.TabIndex = 3;
            btnCall.Text = "Call";
            btnCall.UseVisualStyleBackColor = true;
            btnCall.Click += btnCall_Click;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1328, 664);
            Controls.Add(btnCall);
            Controls.Add(btnProfile);
            Controls.Add(btnPersona);
            Controls.Add(lblWelcome);
            Name = "FrmMain";
            Text = "Welcome";
            Load += FrmMain_LoadAsync;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Button btnPersona;
        private Button btnProfile;
        private Button btnCall;
    }
}