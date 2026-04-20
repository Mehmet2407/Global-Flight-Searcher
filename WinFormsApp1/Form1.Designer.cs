namespace WinFormsApp1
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
            txtOrigin = new TextBox();
            txtDestination = new TextBox();
            dtpOutbound = new DateTimePicker();
            dgvResults = new DataGridView();
            btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            // 
            // txtOrigin
            // 
            txtOrigin.Location = new Point(28, 411);
            txtOrigin.Name = "txtOrigin";
            txtOrigin.Size = new Size(168, 27);
            txtOrigin.TabIndex = 0;
            txtOrigin.Text = "BAL";
            // 
            // txtDestination
            // 
            txtDestination.Location = new Point(240, 411);
            txtDestination.Name = "txtDestination";
            txtDestination.Size = new Size(168, 27);
            txtDestination.TabIndex = 1;
            txtDestination.Text = "SAW";
            txtDestination.TextChanged += txtDestination_TextChanged_1;
            // 
            // dtpOutbound
            // 
            dtpOutbound.Location = new Point(438, 412);
            dtpOutbound.Name = "dtpOutbound";
            dtpOutbound.Size = new Size(250, 27);
            dtpOutbound.TabIndex = 2;
            // 
            // dgvResults
            // 
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Location = new Point(4, 12);
            dgvResults.Name = "dgvResults";
            dgvResults.RowHeadersWidth = 51;
            dgvResults.Size = new Size(794, 383);
            dgvResults.TabIndex = 3;
            dgvResults.CellClick += dgvResults_CellClick;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(694, 413);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSearch);
            Controls.Add(dgvResults);
            Controls.Add(dtpOutbound);
            Controls.Add(txtDestination);
            Controls.Add(txtOrigin);
            Name = "Form1";
            Text = "FlightSearch";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtOrigin;
        private TextBox txtDestination;
        private DateTimePicker dtpOutbound;
        private DataGridView dgvResults;
        private Button btnSearch;
    }
}
