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
    public partial class Dashboard_Form: Form
    {
        private readonly string connectionString = "server=localhost;database=motorcycle_management;uid=root;pwd=admin123;";


        public Dashboard_Form()
        {
            InitializeComponent();
            LoadCounts();

        }

        private void LoadCounts()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                MySqlCommand cmd1 = new MySqlCommand("SELECT COUNT(*) FROM motorcycle", conn);
                lblMotoCount.Text = cmd1.ExecuteScalar().ToString();

                MySqlCommand cmd2 = new MySqlCommand("SELECT COUNT(*) FROM customer", conn);
                lblCusCount.Text = cmd2.ExecuteScalar().ToString();
            }
        }

        private void BtnMotor_Click(object sender, EventArgs e)
        {
            Motorcycle_Form moto = new Motorcycle_Form();
            moto.Show();
            this.Hide();
        }

        private void BtnCustomer_Click(object sender, EventArgs e)
        {
            Customer_Form cus = new Customer_Form();
            cus.Show();
            this.Hide();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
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
    }
}
