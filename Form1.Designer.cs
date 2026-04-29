namespace WinFormsApp4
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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnAdd = new Button();
            btnVia = new Button();
            dataGridView1 = new DataGridView();
            btnCopy = new Button();
            btnExcel = new Button();
            btnPdf = new Button();
            btnPrint = new Button();
            txtSearch = new TextBox();
            bindingSource1 = new BindingSource(components);
            label1 = new Label();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.AppWorkspace;
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(300, 736);
            panel1.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btnAdd);
            flowLayoutPanel1.Controls.Add(btnVia);
            flowLayoutPanel1.Location = new Point(316, 12);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(912, 72);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(3, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(189, 34);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "ADD EMPLOYEE";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnVia
            // 
            btnVia.Location = new Point(198, 3);
            btnVia.Name = "btnVia";
            btnVia.Size = new Size(231, 34);
            btnVia.TabIndex = 1;
            btnVia.Text = " ADD EMPLOYEE VIA CSV";
            btnVia.UseVisualStyleBackColor = true;
            btnVia.Click += btnAddVia_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(316, 106);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(912, 618);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnCopy
            // 
            btnCopy.Location = new Point(330, 134);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(112, 34);
            btnCopy.TabIndex = 3;
            btnCopy.Text = "copy";
            btnCopy.UseVisualStyleBackColor = true;
            btnCopy.Click += btnCopy_Click;
            // 
            // btnExcel
            // 
            btnExcel.Location = new Point(462, 134);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(112, 34);
            btnExcel.TabIndex = 4;
            btnExcel.Text = "excel";
            btnExcel.UseVisualStyleBackColor = true;
            btnExcel.Click += btnExcel_Click;
            // 
            // btnPdf
            // 
            btnPdf.Location = new Point(594, 136);
            btnPdf.Name = "btnPdf";
            btnPdf.Size = new Size(112, 34);
            btnPdf.TabIndex = 5;
            btnPdf.Text = "pdf";
            btnPdf.UseVisualStyleBackColor = true;
            btnPdf.Click += button3_Click;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(721, 134);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(112, 34);
            btnPrint.TabIndex = 6;
            btnPrint.Text = "print";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += button4_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(1056, 136);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(152, 31);
            txtSearch.TabIndex = 9;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(974, 139);
            label1.Name = "label1";
            label1.Size = new Size(64, 25);
            label1.TabIndex = 10;
            label1.Text = "Search";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 736);
            Controls.Add(label1);
            Controls.Add(txtSearch);
            Controls.Add(btnPrint);
            Controls.Add(btnPdf);
            Controls.Add(btnExcel);
            Controls.Add(btnCopy);
            Controls.Add(dataGridView1);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnAdd;
        private Button btnVia;
        private DataGridView dataGridView1;
        private Button btnCopy;
        private Button btnExcel;
        private Button btnPdf;
        private Button btnPrint;
        private TextBox txtSearch;
        private BindingSource bindingSource1;
        private Label label1;
    }
}
