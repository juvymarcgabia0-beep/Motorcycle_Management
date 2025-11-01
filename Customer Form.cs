using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Motorcycle_Management
{
    public partial class Customer_Form : Form
    {
        private readonly string connectionString = "server=localhost;database=motorcycle_management;uid=root;pwd=admin123;";
        public Customer_Form()
        {
            InitializeComponent();
            LoadCustomers();
        }
        private void LoadCustomers()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM customer", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvCustomer1.DataSource = dt;
            }
        }

     
        private void ClearFields()
        {
            TxtFullName.Clear();
            txtAge.Clear();
            TxtContactNo.Clear();
            TxtAddress.Clear();
        }
        private void BtnMotor2_Click(object sender, EventArgs e)
        {
            Motorcycle_Form moto = new Motorcycle_Form();
            moto.Show();
            this.Hide();
        }

        private void BtnLogout3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Login login = new Login();
                login.Show();
                this.Hide();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFullName.Text))
            {
                MessageBox.Show("Please select or enter the customer's full name to delete.", "Missing information",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // confirm delete
            var result = MessageBox.Show($"Are you sure you want to delete customer '{TxtFullName.Text}'?",
                                         "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM customer WHERE fullName = @fullName";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@fullName", TxtFullName.Text.Trim());
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Customer deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No customer found with that full name.", "Not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                LoadCustomers();
               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO customer(fullName, age, contact_no, address) VALUES(@FullName,@age,@contact,@address)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@fullName", TxtFullName.Text);
                cmd.Parameters.AddWithValue("@age", txtAge.Text);
                cmd.Parameters.AddWithValue("@contact", TxtContactNo.Text);
                cmd.Parameters.AddWithValue("@address", TxtAddress.Text);
                cmd.ExecuteNonQuery();
            }
            LoadCustomers();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (TxtFullName.Text == "") return;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE customer SET age=@age, contact_no=@contact, address=@address WHERE fullName=@fullName";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@fullName", TxtFullName.Text);
                cmd.Parameters.AddWithValue("@age", txtAge.Text);
                cmd.Parameters.AddWithValue("@contact", TxtContactNo.Text);
                cmd.Parameters.AddWithValue("@address", TxtAddress.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Customer updated successfully!");
            }
      
            LoadCustomers();

        }

        private void BtnDashboard2_Click(object sender, EventArgs e)
        {
            Dashboard_Form das = new Dashboard_Form();
            das.Show();
            this.Hide();
        }
    }
    
}
