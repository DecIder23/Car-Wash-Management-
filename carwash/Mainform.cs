using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace carwash
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            Load += Form1_Load;
            /* string mysqlCon = "server=127.0.0.1; user=root; database=sample; password=";
             MySqlConnection mySqlConnection = new MySqlConnection(mysqlCon);
             try
             {
                 mySqlConnection.Open();
                 MessageBox.Show("Connected Successfully");
             }
             catch (Exception )
             {

             }
             finally
             {
                 mySqlConnection.Close();
             }*/
        }
        private void btnhome_Click(object sender, EventArgs e)
        {
            panelSlide.Height = btnhome.Height;
            panelSlide.Top = btnhome.Top;
            MainForm Mainform = new MainForm();
            this.Hide();
            Mainform.Show();
         //   openChildForm(new Home());
        }

        private void btnemploye_Click(object sender, EventArgs e)
        {
            panelSlide.Height = btnemploye.Height;
            panelSlide.Top = btnemploye.Top;
            employer employer = new employer();
                this.Hide();
            employer.Show();
        }
        private void btncustomer_Click(object sender, EventArgs e)
        {
            panelSlide.Height = btncustomer.Height;
            panelSlide.Top = btncustomer.Top;
            customer customer = new customer();
            this.Hide();
            customer.Show();
        }
        
        private void btnservice_Click(object sender, EventArgs e)
        {
            panelSlide.Height = btnservice.Height;
            panelSlide.Top = btnservice.Top;
            Services Services = new Services();
            this.Hide();
            Services.Show();
         }

        

        private void btnpayment_Click(object sender, EventArgs e)
        {
            Payments Payments = new Payments();
            this.Hide();
            Payments.Show();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string connectionString = "Server=localhost;Database=carwash;User=root;Password=;";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string customerreg = "Orders";
                string mpayment = "Status";
                string commonColumn = "name";

                string query = $"SELECT COUNT(*) FROM customerreg c JOIN mpayment m ON c.name = m.name ";


                using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        int samenameCount = Convert.ToInt32(command.ExecuteScalar());
                        label5.Text = $" {samenameCount}";
                    }
            }

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

               // string customerreg = "Orders";
                //string mpayment = "Status";
                //string commonColumn = "name";

                string query = $"SELECT COUNT(c.name) FROM customerreg c LEFT JOIN mpayment m ON c.name = m.name WHERE m.name IS NULL OR c.name IS NULL";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    int mismatchednameCount = Convert.ToInt32(command.ExecuteScalar());
                    label8.Text = $" {mismatchednameCount}";
                }
            }
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = $"SELECT SUM(CAST(SUBSTRING(amount, 2) AS DECIMAL(10, 2))) FROM mpayment";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                  decimal? totalsum = Convert.ToDecimal(command.ExecuteScalar())  ;
                   label2.Text = $"$ {totalsum ?? 0}";
                }
            }
        }


        private void label8_Click(object sender, EventArgs e)
        { 
           /* string connectionString = "Server=localhost;Database=carwash; User=root; Password=;";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                // Assuming you have a SqlConnection named 'connection' and it's already open
                // Replace "Orders" and "Status" with the actual names of your tables
                string customerreg = "Orders";
                string mpayment = "Status";
                string commonColumn = "name";

                // Query to get the count of pending orders by joining the two tables
                string query = $"SELECT COUNT(*) FROM customerreg c JOIN mpayment m ON c.name = m.name ";
                //    $"WHERE s.StatusColumnName = 'Pending'";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    // ExecuteScalar is used to retrieve a single value (in this case, the count)
                    int samenameCount = Convert.ToInt32(command.ExecuteScalar());

                    // Display the count of rows where names match in label8
                    label8.Text =  {samenameCount}";

                }
            } */
        }

        private void button8_Click(object sender, EventArgs e)
        {
            login122 login122 = new login122();
            this.Hide();
            login122.Show();
        }
    }
}
