namespace IAParty.UI
{
    partial class FrmProfile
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
            txtBio = new RichTextBox();
            lblBio = new Label();
            txtName = new TextBox();
            lblName = new Label();
            lvItems = new ListView();
            chName = new ColumnHeader();
            lblItems = new Label();
            lblSet = new Label();
            btnCreate = new Button();
            btnUpdate = new Button();
            SuspendLayout();
            // 
            // txtBio
            // 
            txtBio.Location = new Point(649, 125);
            txtBio.Name = "txtBio";
            txtBio.Size = new Size(403, 295);
            txtBio.TabIndex = 11;
            txtBio.Text = "";
            // 
            // lblBio
            // 
            lblBio.AutoSize = true;
            lblBio.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBio.Location = new Point(586, 119);
            lblBio.Name = "lblBio";
            lblBio.Size = new Size(46, 31);
            lblBio.TabIndex = 10;
            lblBio.Text = "Bio";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtName.Location = new Point(117, 116);
            txtName.Name = "txtName";
            txtName.Size = new Size(369, 38);
            txtName.TabIndex = 7;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblName.Location = new Point(36, 119);
            lblName.Name = "lblName";
            lblName.Size = new Size(75, 31);
            lblName.TabIndex = 6;
            lblName.Text = "Name";
            // 
            // lvItems
            // 
            lvItems.Columns.AddRange(new ColumnHeader[] { chName });
            lvItems.ForeColor = SystemColors.MenuText;
            lvItems.Location = new Point(36, 480);
            lvItems.Name = "lvItems";
            lvItems.Size = new Size(1124, 289);
            lvItems.TabIndex = 12;
            lvItems.UseCompatibleStateImageBehavior = false;
            lvItems.View = View.Details;
            // 
            // chName
            // 
            chName.Text = "Name";
            chName.Width = 500;
            // 
            // lblItems
            // 
            lblItems.AutoSize = true;
            lblItems.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblItems.Location = new Point(36, 440);
            lblItems.Name = "lblItems";
            lblItems.Size = new Size(80, 28);
            lblItems.TabIndex = 13;
            lblItems.Text = "Profiles:";
            // 
            // lblSet
            // 
            lblSet.AutoSize = true;
            lblSet.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSet.Location = new Point(36, 41);
            lblSet.Name = "lblSet";
            lblSet.Size = new Size(105, 28);
            lblSet.TabIndex = 14;
            lblSet.Text = "Set Profile:";
            // 
            // btnCreate
            // 
            btnCreate.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCreate.Location = new Point(192, 199);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(145, 53);
            btnCreate.TabIndex = 17;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnSet_ClickAsync;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(192, 281);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(145, 53);
            btnUpdate.TabIndex = 18;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_ClickAsync;
            // 
            // FrmProfile
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1238, 790);
            Controls.Add(btnUpdate);
            Controls.Add(btnCreate);
            Controls.Add(lblSet);
            Controls.Add(lblItems);
            Controls.Add(lvItems);
            Controls.Add(txtBio);
            Controls.Add(lblBio);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Name = "FrmProfile";
            Text = "Profile";
            Load += FrmProfile_LoadAsync;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox txtBio;
        private Label lblBio;
        private TextBox txtName;
        private Label lblName;
        private ListView lvItems;
        private Label lblItems;
        private Label lblSet;
        private Button btnCreate;
        private Button btnUpdate;
        private ColumnHeader chName;
    }
}