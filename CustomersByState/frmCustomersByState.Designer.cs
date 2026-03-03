namespace CustomersByState
{
    partial class frmCustomersByState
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
            dgvStates = new DataGridView();
            btnFirst = new Button();
            btnPrevious = new Button();
            btnNext = new Button();
            btnLast = new Button();
            btnExit = new Button();
            dgvCustomers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvStates).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // dgvStates
            // 
            dgvStates.AllowUserToAddRows = false;
            dgvStates.AllowUserToDeleteRows = false;
            dgvStates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStates.Location = new Point(21, 21);
            dgvStates.Margin = new Padding(2, 3, 2, 3);
            dgvStates.Name = "dgvStates";
            dgvStates.ReadOnly = true;
            dgvStates.RowHeadersWidth = 62;
            dgvStates.RowTemplate.Height = 25;
            dgvStates.Size = new Size(279, 196);
            dgvStates.TabIndex = 0;
            dgvStates.RowHeaderMouseClick += dgvStates_RowHeaderMouseClick;
            // 
            // btnFirst
            // 
            btnFirst.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnFirst.Location = new Point(48, 223);
            btnFirst.Margin = new Padding(2, 3, 2, 3);
            btnFirst.Name = "btnFirst";
            btnFirst.Size = new Size(53, 31);
            btnFirst.TabIndex = 1;
            btnFirst.Text = "<<";
            btnFirst.UseVisualStyleBackColor = true;
            btnFirst.Click += btnFirst_Click;
            // 
            // btnPrevious
            // 
            btnPrevious.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnPrevious.Location = new Point(105, 223);
            btnPrevious.Margin = new Padding(2, 3, 2, 3);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(53, 31);
            btnPrevious.TabIndex = 2;
            btnPrevious.Text = "<";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // btnNext
            // 
            btnNext.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnNext.Location = new Point(162, 223);
            btnNext.Margin = new Padding(2, 3, 2, 3);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(53, 31);
            btnNext.TabIndex = 3;
            btnNext.Text = ">";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnLast
            // 
            btnLast.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnLast.Location = new Point(219, 223);
            btnLast.Margin = new Padding(2, 3, 2, 3);
            btnLast.Name = "btnLast";
            btnLast.Size = new Size(53, 31);
            btnLast.TabIndex = 4;
            btnLast.Text = ">>";
            btnLast.UseVisualStyleBackColor = true;
            btnLast.Click += btnLast_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(659, 563);
            btnExit.Margin = new Padding(3, 4, 3, 4);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(86, 31);
            btnExit.TabIndex = 5;
            btnExit.Text = "E&xit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(21, 279);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersWidth = 51;
            dgvCustomers.RowTemplate.Height = 29;
            dgvCustomers.Size = new Size(724, 258);
            dgvCustomers.TabIndex = 6;
            // 
            // frmCustomersByState
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnExit;
            ClientSize = new Size(767, 607);
            Controls.Add(dgvCustomers);
            Controls.Add(btnExit);
            Controls.Add(btnLast);
            Controls.Add(btnNext);
            Controls.Add(btnPrevious);
            Controls.Add(btnFirst);
            Controls.Add(dgvStates);
            Margin = new Padding(2, 3, 2, 3);
            Name = "frmCustomersByState";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customers By State";
            Load += frmCustomersByState_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStates).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvStates;
        private Button btnFirst;
        private Button btnPrevious;
        private Button btnNext;
        private Button btnLast;
        private Button btnExit;
        private DataGridView dgvCustomers;
    }
}