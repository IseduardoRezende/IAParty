namespace IAParty.UI
{
    partial class FrmPersona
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
            lblName = new Label();
            txtName = new TextBox();
            lblVoice = new Label();
            cbmVoice = new ComboBox();
            lblDescription = new Label();
            txtDescription = new RichTextBox();
            txtModel = new TextBox();
            lblModel = new Label();
            lblAvatar = new Label();
            ofdAvatar = new OpenFileDialog();
            btnAvatar = new Button();
            lvItems = new ListView();
            chName = new ColumnHeader();
            chModel = new ColumnHeader();
            lblItems = new Label();
            lblSet = new Label();
            btnSet = new Button();
            btnUpdate = new Button();
            lblTemperature = new Label();
            txtTemperature = new TextBox();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblName.Location = new Point(42, 107);
            lblName.Name = "lblName";
            lblName.Size = new Size(75, 31);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtName.Location = new Point(123, 104);
            txtName.Name = "txtName";
            txtName.Size = new Size(369, 38);
            txtName.TabIndex = 1;
            // 
            // lblVoice
            // 
            lblVoice.AutoSize = true;
            lblVoice.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVoice.Location = new Point(42, 177);
            lblVoice.Name = "lblVoice";
            lblVoice.Size = new Size(69, 31);
            lblVoice.TabIndex = 2;
            lblVoice.Text = "Voice";
            // 
            // cbmVoice
            // 
            cbmVoice.FormattingEnabled = true;
            cbmVoice.Items.AddRange(new object[] { "Male", "Female" });
            cbmVoice.Location = new Point(123, 183);
            cbmVoice.Name = "cbmVoice";
            cbmVoice.Size = new Size(369, 28);
            cbmVoice.TabIndex = 3;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.Location = new Point(585, 110);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(131, 31);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(734, 116);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(403, 295);
            txtDescription.TabIndex = 5;
            txtDescription.Text = "";
            // 
            // txtModel
            // 
            txtModel.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtModel.Location = new Point(128, 246);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(369, 38);
            txtModel.TabIndex = 7;
            txtModel.Text = "llama3:8b";
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblModel.Location = new Point(42, 249);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(80, 31);
            lblModel.TabIndex = 6;
            lblModel.Text = "Model";
            // 
            // lblAvatar
            // 
            lblAvatar.AutoSize = true;
            lblAvatar.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAvatar.Location = new Point(43, 325);
            lblAvatar.Name = "lblAvatar";
            lblAvatar.Size = new Size(131, 31);
            lblAvatar.TabIndex = 8;
            lblAvatar.Text = "Avatar Path";
            // 
            // btnAvatar
            // 
            btnAvatar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAvatar.Location = new Point(191, 320);
            btnAvatar.Name = "btnAvatar";
            btnAvatar.Size = new Size(156, 43);
            btnAvatar.TabIndex = 9;
            btnAvatar.Text = "Search";
            btnAvatar.UseVisualStyleBackColor = true;
            btnAvatar.Click += btnAvatar_Click;
            // 
            // lvItems
            // 
            lvItems.Columns.AddRange(new ColumnHeader[] { chName, chModel });
            lvItems.Location = new Point(42, 512);
            lvItems.Name = "lvItems";
            lvItems.Size = new Size(1262, 289);
            lvItems.TabIndex = 10;
            lvItems.UseCompatibleStateImageBehavior = false;
            lvItems.View = View.Details;
            // 
            // chName
            // 
            chName.Text = "Name";
            chName.Width = 300;
            // 
            // chModel
            // 
            chModel.Text = "Model";
            chModel.Width = 300;
            // 
            // lblItems
            // 
            lblItems.AutoSize = true;
            lblItems.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblItems.Location = new Point(47, 471);
            lblItems.Name = "lblItems";
            lblItems.Size = new Size(92, 28);
            lblItems.TabIndex = 14;
            lblItems.Text = "Personas:";
            // 
            // lblSet
            // 
            lblSet.AutoSize = true;
            lblSet.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSet.Location = new Point(47, 46);
            lblSet.Name = "lblSet";
            lblSet.Size = new Size(125, 28);
            lblSet.TabIndex = 15;
            lblSet.Text = "Set Personas:";
            // 
            // btnSet
            // 
            btnSet.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSet.Location = new Point(521, 314);
            btnSet.Name = "btnSet";
            btnSet.Size = new Size(145, 53);
            btnSet.TabIndex = 16;
            btnSet.Text = "Create";
            btnSet.UseVisualStyleBackColor = true;
            btnSet.Click += btnSet_ClickAsync;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(521, 385);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(145, 53);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_ClickAsync;
            // 
            // lblTemperature
            // 
            lblTemperature.AutoSize = true;
            lblTemperature.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTemperature.Location = new Point(42, 394);
            lblTemperature.Name = "lblTemperature";
            lblTemperature.Size = new Size(143, 31);
            lblTemperature.TabIndex = 19;
            lblTemperature.Text = "Temperature";
            // 
            // txtTemperature
            // 
            txtTemperature.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTemperature.Location = new Point(191, 393);
            txtTemperature.Name = "txtTemperature";
            txtTemperature.Size = new Size(156, 38);
            txtTemperature.TabIndex = 20;
            txtTemperature.Validating += txtTemperature_Validating;
            // 
            // FrmPersona
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1352, 813);
            Controls.Add(txtTemperature);
            Controls.Add(lblTemperature);
            Controls.Add(btnUpdate);
            Controls.Add(btnSet);
            Controls.Add(lblSet);
            Controls.Add(lblItems);
            Controls.Add(lvItems);
            Controls.Add(btnAvatar);
            Controls.Add(lblAvatar);
            Controls.Add(txtModel);
            Controls.Add(lblModel);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(cbmVoice);
            Controls.Add(lblVoice);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Name = "FrmPersona";
            Text = "Persona";
            Load += FrmPersona_LoadAsync;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Label lblVoice;
        private ComboBox cbmVoice;
        private Label lblDescription;
        private RichTextBox txtDescription;
        private TextBox txtModel;
        private Label lblModel;
        private Label lblAvatar;
        private OpenFileDialog ofdAvatar;
        private Button btnAvatar;
        private ListView lvItems;
        private Label lblItems;
        private Label lblSet;
        private Button btnSet;
        private Button btnUpdate;
        private ColumnHeader chName;
        private ColumnHeader chModel;
        private Label lblTemperature;
        private TextBox txtTemperature;
    }
}