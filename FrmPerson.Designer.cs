namespace PeacticeDGV
{
    partial class FrmPerson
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
            txtFName = new TextBox();
            txtLName = new TextBox();
            txtNCode = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            rdBtnFeamle = new RadioButton();
            rdBtnMale = new RadioButton();
            btnInsert = new Button();
            btnUpdate = new Button();
            SuspendLayout();
            // 
            // txtFName
            // 
            txtFName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtFName.Location = new Point(187, 50);
            txtFName.Multiline = true;
            txtFName.Name = "txtFName";
            txtFName.Size = new Size(195, 43);
            txtFName.TabIndex = 0;
            txtFName.KeyPress += txtFNameAndLName_KeyPress;
            // 
            // txtLName
            // 
            txtLName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtLName.Location = new Point(187, 131);
            txtLName.Multiline = true;
            txtLName.Name = "txtLName";
            txtLName.Size = new Size(195, 43);
            txtLName.TabIndex = 0;
            txtLName.KeyPress += txtFNameAndLName_KeyPress;
            // 
            // txtNCode
            // 
            txtNCode.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNCode.Location = new Point(187, 218);
            txtNCode.Multiline = true;
            txtNCode.Name = "txtNCode";
            txtNCode.Size = new Size(195, 43);
            txtNCode.TabIndex = 0;
            txtNCode.KeyPress += txtNCode_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 53);
            label1.Name = "label1";
            label1.Size = new Size(126, 28);
            label1.TabIndex = 1;
            label1.Text = "First Name :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 134);
            label2.Name = "label2";
            label2.Size = new Size(123, 28);
            label2.TabIndex = 1;
            label2.Text = "Last Name :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 221);
            label3.Name = "label3";
            label3.Size = new Size(158, 28);
            label3.TabIndex = 1;
            label3.Text = "National Code :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 309);
            label4.Name = "label4";
            label4.Size = new Size(91, 28);
            label4.TabIndex = 1;
            label4.Text = "Gender :";
            // 
            // rdBtnFeamle
            // 
            rdBtnFeamle.AutoSize = true;
            rdBtnFeamle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdBtnFeamle.Location = new Point(194, 310);
            rdBtnFeamle.Name = "rdBtnFeamle";
            rdBtnFeamle.Size = new Size(93, 29);
            rdBtnFeamle.TabIndex = 2;
            rdBtnFeamle.TabStop = true;
            rdBtnFeamle.Text = "Female";
            rdBtnFeamle.UseVisualStyleBackColor = true;
            // 
            // rdBtnMale
            // 
            rdBtnMale.AutoSize = true;
            rdBtnMale.Checked = true;
            rdBtnMale.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdBtnMale.Location = new Point(299, 310);
            rdBtnMale.Name = "rdBtnMale";
            rdBtnMale.Size = new Size(75, 29);
            rdBtnMale.TabIndex = 2;
            rdBtnMale.TabStop = true;
            rdBtnMale.Text = "Male";
            rdBtnMale.UseVisualStyleBackColor = true;
            // 
            // btnInsert
            // 
            btnInsert.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsert.Location = new Point(76, 393);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(113, 52);
            btnInsert.TabIndex = 3;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(232, 393);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(113, 52);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // FrmPerson
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(435, 488);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(rdBtnMale);
            Controls.Add(rdBtnFeamle);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtNCode);
            Controls.Add(txtLName);
            Controls.Add(txtFName);
            Name = "FrmPerson";
            Text = "FrmPerson";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        public Button btnUpdate;
        public Button btnInsert;
        public TextBox txtFName;
        public TextBox txtLName;
        public TextBox txtNCode;
        public RadioButton rdBtnFeamle;
        public RadioButton rdBtnMale;
    }
}