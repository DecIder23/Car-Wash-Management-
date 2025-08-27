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
    public partial class Addservice : Form
    {
        public Addservice()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Services Services = new Services();
            this.Hide();
            Services.Show();
        }

        private void mhome_Click(object sender, EventArgs e)
        {
            MainForm Mainform = new MainForm();
            this.Hide();
            Mainform.Show();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server = 127.0.0.1; user = root; database = carwash; password = "))
            {
                connection.Open();
                string query = "INSERT INTO mservice( Name, Price , Details)" + "VALUES (@Name , @Price , @Details)";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                     command.Parameters.AddWithValue("@Name", txtName.Text);
                    command.Parameters.AddWithValue("@Price", txtPrice.Text);
                    command.Parameters.AddWithValue("@Details", txtdetails.Text);
                    command.ExecuteNonQuery();
                }
            }
            Services services = new Services();
            this.Hide();
            services.Show();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void Addservice_Load(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            { 
                connection.Open();
            //  string query = "INSERT INTO mpayment(name, transaction, amount)" + "VALUES( @name,@amount, @transaction )";
            string query = "UPDATE mservice SET Name = @Name, Price = @Price, Details = @Details where name= @name";
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                    command.Parameters.AddWithValue("@Name", txtName.Text);
                    command.Parameters.AddWithValue("@Price", txtPrice.Text);
                    command.Parameters.AddWithValue("@Details", txtdetails.Text);
                    command.ExecuteNonQuery();
                }
            }
            Services services = new Services();
            this.Hide();
            services.Show();
        }
    }
}

