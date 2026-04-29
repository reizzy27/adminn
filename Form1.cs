using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;
using System.Data;
using System.Drawing.Printing;
using System.Reflection.Metadata;

namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
       
        DBConnect db = new DBConnect();
        
        public Form1()
        {
            InitializeComponent();
        }

        private void LoadEmployees()
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();

            pd.PrintPage += (sender2, e2) =>
            {
                int y = 100;

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        string line = "";

                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            line += cell.Value?.ToString() + "   ";
                        }

                        e2.Graphics.DrawString(line, new Font("Arial", 10),
                            Brushes.Black, 50, y);

                        y += 25;
                    }
                }
            };

            PrintDialog dialog = new PrintDialog();
            dialog.Document = pd;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                pd.Print();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            {
                string query = "SELECT * FROM employee_stats";

            }
            {
                string query = "INSERT INTO employee_stats (EmployeeNumber, Department, EmploymentStatus)" +
                    "('100342', 'IT', 'Fulltime')";
                LoadEmployees();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadEmployees();
        }


        private void button3_Click(object sender, EventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            
          
        }

        private void btnAddVia_Click(object sender, EventArgs e)
        {
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "CSV files (*.csv)|*.csv";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    ImportCSV(ofd.FileName);
                    LoadEmployees(); // refresh table
                    MessageBox.Show("CSV Imported Successfully!");
                }
            }
        }
        private void ImportCSV(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);

            for (int i = 1; i < lines.Length; i++) // skip header
            {
                string[] data = lines[i].Split(',');

                string empno = data[0];
                string dept = data[1];
                string stats = data[2];
                

                string query = $"INSERT INTO employee_stats (EmployeeNumber, Department, EmploymentStatus) " +
                               $"VALUES ('{empno}', '{dept}'), '{stats}'";

            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            {
                dataGridView1.SelectAll();
                DataObject dataObj = dataGridView1.GetClipboardContent();

                if (dataObj != null)
                    Clipboard.SetDataObject(dataObj);

                MessageBox.Show("Copied to clipboard!");
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel File (*.csv)|*.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    // headers
                    for (int i = 0; i < dataGridView1.Columns.Count; i++)
                    {
                        sw.Write(dataGridView1.Columns[i].HeaderText);
                        if (i < dataGridView1.Columns.Count - 1)
                            sw.Write(",");
                    }
                    sw.WriteLine();

                    // rows
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < dataGridView1.Columns.Count; i++)
                            {
                                sw.Write(row.Cells[i].Value?.ToString());
                                if (i < dataGridView1.Columns.Count - 1)
                                    sw.Write(",");
                            }
                            sw.WriteLine();
                        }
                    }
                }

                MessageBox.Show("Exported to Excel!");
            }
        }
        

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }

}
