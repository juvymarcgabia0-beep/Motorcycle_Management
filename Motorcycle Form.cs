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
    public partial class Motorcycle_Form: Form
    {
       private readonly string connectionString = "server=localhost;database=motorcycle_management;uid=root;pwd=admin123;";

        public Motorcycle_Form()
        {
            InitializeComponent();
            LoadMotorcycleData();
        }
        private void LoadMotorcycleData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM motorcycle", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DgvMotor1.DataSource = dt;
            }
        }
        private void LoadMotorcycles()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM motorcycle", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DgvMotor1.DataSource = dt;
            }
        }
        private void ClearFields()
        {
            txtBrand.Clear();
            txtModel.Clear();
            txtColor.Clear();
            txtPlateNo.Clear();
        }

        private void BtnDashboard_Click(object sender, EventArgs e)
        {
           Dashboard_Form dash = new Dashboard_Form();
            dash.Show();
            this.Hide();
        }

        private void BtnCustomer2_Click(object sender, EventArgs e)
        {
            Customer_Form cus = new Customer_Form();
            cus.Show();
            this.Hide();
        }

        private void BtnLogout2_Click(object sender, EventArgs e)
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

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO motorcycle (model, brand, color, plate_number) VALUES (@m,@b,@c,@p)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@m", txtModel.Text);
                cmd.Parameters.AddWithValue("@b", txtBrand.Text);
                cmd.Parameters.AddWithValue("@c", txtColor.Text);
                cmd.Parameters.AddWithValue("@p", txtPlateNo.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Motorcycle added successfully!");
                LoadMotorcycleData();
                ClearFields();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE motorcycle SET model=@m, brand=@b, color=@c WHERE plate_number=@p";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@m", txtModel.Text);
                cmd.Parameters.AddWithValue("@b", txtBrand.Text);
                cmd.Parameters.AddWithValue("@c", txtColor.Text);
                cmd.Parameters.AddWithValue("@p", txtPlateNo.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Motorcycle updated successfully!");
                LoadMotorcycleData();
                ClearFields();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (txtPlateNo.Text == "")
            {
                MessageBox.Show("Enter or select a plate number to delete.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM motorcycle WHERE plate_number=@p";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@p", txtPlateNo.Text);
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                    MessageBox.Show("Motorcycle deleted successfully!");
                else
                    MessageBox.Show("No record found for that plate number.");

                LoadMotorcycleData();
                ClearFields();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {

        }
        private void DgvMotor1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtModel.Text = DgvMotor1.Rows[e.RowIndex].Cells["model"].Value.ToString();
                txtBrand.Text = DgvMotor1.Rows[e.RowIndex].Cells["brand"].Value.ToString();
                txtColor.Text = DgvMotor1.Rows[e.RowIndex].Cells["color"].Value.ToString();
                txtPlateNo.Text = DgvMotor1.Rows[e.RowIndex].Cells["plate_number"].Value.ToString();
            }
        }
    }
}
