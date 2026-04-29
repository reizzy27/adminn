using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp4
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCreate_Click(object sender, EventArgs e)
        {

            string Fullname = txtFullName.Text.Trim();
            string Username = txtUsername.Text.Trim();
            string Password = txtPassword.Text.Trim();
            string EmployeeNumber = txtEmployeeNumber.Text.Trim();
            string Department = txtDepartment.Text.Trim();
            string Gmail = txtGmail.Text.Trim();

            if (string.IsNullOrEmpty(Fullname) || string.IsNullOrEmpty
            (Username) ||
            string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(EmployeeNumber) ||string.IsNullOrEmpty(Department) || string.IsNullOrEmpty(Gmail))



            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = "INSERT INTO Employeesdata (FullName, Username,Password, EmployeeNumber, Department, Gmail) " + " " +
                "VALUES (@FullName, @Username, @Password, @EmployeeNumber, @Department, @Gmail)";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query,db.Connection);

                cmd.Parameters.AddWithValue("@fullname", Fullname);
                cmd.Parameters.AddWithValue("@Username", Username);
                cmd.Parameters.AddWithValue("@Password", Password);
                cmd.Parameters.AddWithValue("@EmployeeNumber", EmployeeNumber);
                cmd.Parameters.AddWithValue("@Deaprtment", Department);
                cmd.Parameters.AddWithValue("@Gmail", Gmail);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Student added successfully!");
               
                txtFullName.Clear();
                txtUsername.Clear();
                txtPassword.Clear();
                txtEmployeeNumber.Clear();
                txtDepartment.Clear();
                txtGmail.Clear();

            }
            catch (Exception ex) 
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }
    }
}

        
