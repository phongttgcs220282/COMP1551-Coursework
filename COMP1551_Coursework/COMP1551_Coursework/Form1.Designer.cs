namespace COMP1551_Coursework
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
            label1 = new Label();
            cbRoleInput = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtName = new TextBox();
            txtTel = new TextBox();
            txtEmail = new TextBox();
            lblExtra1 = new Label();
            lblExtra2 = new Label();
            lblExtra3 = new Label();
            txtExtra1 = new TextBox();
            txtExtra2 = new TextBox();
            txtExtra3 = new TextBox();
            cbFilter = new ComboBox();
            dgvDisplay = new DataGridView();
            btnAdd = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDisplay).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(274, 28);
            label1.TabIndex = 0;
            label1.Text = "Desktop Information System";
            // 
            // cbRoleInput
            // 
            cbRoleInput.FormattingEnabled = true;
            cbRoleInput.Location = new Point(134, 192);
            cbRoleInput.Name = "cbRoleInput";
            cbRoleInput.Size = new Size(151, 28);
            cbRoleInput.TabIndex = 1;
            cbRoleInput.SelectedIndexChanged += cbRoleInput_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 59);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 2;
            label2.Text = "Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 101);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 3;
            label3.Text = "Telephone";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 147);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 4;
            label4.Text = "Email";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 195);
            label5.Name = "label5";
            label5.Size = new Size(39, 20);
            label5.TabIndex = 5;
            label5.Text = "Role";
            // 
            // txtName
            // 
            txtName.Location = new Point(134, 56);
            txtName.Name = "txtName";
            txtName.Size = new Size(151, 27);
            txtName.TabIndex = 6;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(134, 98);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(151, 27);
            txtTel.TabIndex = 7;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(134, 144);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(151, 27);
            txtEmail.TabIndex = 8;
            // 
            // lblExtra1
            // 
            lblExtra1.AutoSize = true;
            lblExtra1.Location = new Point(22, 239);
            lblExtra1.Name = "lblExtra1";
            lblExtra1.Size = new Size(54, 20);
            lblExtra1.TabIndex = 9;
            lblExtra1.Text = "Extra 1";
            lblExtra1.Visible = false;
            // 
            // lblExtra2
            // 
            lblExtra2.AutoSize = true;
            lblExtra2.Location = new Point(22, 284);
            lblExtra2.Name = "lblExtra2";
            lblExtra2.Size = new Size(54, 20);
            lblExtra2.TabIndex = 10;
            lblExtra2.Text = "Extra 2";
            lblExtra2.Visible = false;
            lblExtra2.Click += lblExtra2_Click;
            // 
            // lblExtra3
            // 
            lblExtra3.AutoSize = true;
            lblExtra3.Location = new Point(22, 327);
            lblExtra3.Name = "lblExtra3";
            lblExtra3.Size = new Size(54, 20);
            lblExtra3.TabIndex = 11;
            lblExtra3.Text = "Extra 3";
            lblExtra3.Visible = false;
            // 
            // txtExtra1
            // 
            txtExtra1.Location = new Point(134, 236);
            txtExtra1.Name = "txtExtra1";
            txtExtra1.Size = new Size(151, 27);
            txtExtra1.TabIndex = 12;
            txtExtra1.Visible = false;
            // 
            // txtExtra2
            // 
            txtExtra2.Location = new Point(134, 281);
            txtExtra2.Name = "txtExtra2";
            txtExtra2.Size = new Size(151, 27);
            txtExtra2.TabIndex = 13;
            txtExtra2.Visible = false;
            // 
            // txtExtra3
            // 
            txtExtra3.Location = new Point(134, 324);
            txtExtra3.Name = "txtExtra3";
            txtExtra3.Size = new Size(151, 27);
            txtExtra3.TabIndex = 14;
            txtExtra3.Visible = false;
            // 
            // cbFilter
            // 
            cbFilter.AutoCompleteCustomSource.AddRange(new string[] { "All", "Admin", "Teacher", "Student" });
            cbFilter.FormattingEnabled = true;
            cbFilter.Location = new Point(383, 56);
            cbFilter.Name = "cbFilter";
            cbFilter.Size = new Size(151, 28);
            cbFilter.TabIndex = 15;
            cbFilter.SelectedIndexChanged += cbFilter_SelectedIndexChanged;
            // 
            // dgvDisplay
            // 
            dgvDisplay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDisplay.Location = new Point(383, 101);
            dgvDisplay.Name = "dgvDisplay";
            dgvDisplay.RowHeadersWidth = 51;
            dgvDisplay.Size = new Size(521, 320);
            dgvDisplay.TabIndex = 16;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(22, 374);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 17;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(191, 374);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 18;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.Menu;
            btnDelete.Location = new Point(191, 409);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 0;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(22, 409);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 19;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(932, 450);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnSave);
            Controls.Add(btnAdd);
            Controls.Add(dgvDisplay);
            Controls.Add(cbFilter);
            Controls.Add(txtExtra3);
            Controls.Add(txtExtra2);
            Controls.Add(txtExtra1);
            Controls.Add(lblExtra3);
            Controls.Add(lblExtra2);
            Controls.Add(lblExtra1);
            Controls.Add(txtEmail);
            Controls.Add(txtTel);
            Controls.Add(txtName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cbRoleInput);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvDisplay).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cbRoleInput;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtName;
        private TextBox txtTel;
        private TextBox txtEmail;
        private Label lblExtra1;
        private Label lblExtra2;
        private Label lblExtra3;
        private TextBox txtExtra1;
        private TextBox txtExtra2;
        private TextBox txtExtra3;
        private ComboBox cbFilter;
        private DataGridView dgvDisplay;
        private Button btnAdd;
        private Button btnSave;
        private Button btnDelete;
        private Button btnEdit;
    }
}
