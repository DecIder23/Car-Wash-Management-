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
    public partial class mpayment : Form
    {
        public mpayment()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            {
                connection.Open();
                string query = "INSERT INTO mpayment(name, transaction, amount)" + "VALUES( @name, @transaction, @amount )";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", txtName.Text);
                   command.Parameters.AddWithValue("@transaction", txttransaction.Text);
                    command.Parameters.AddWithValue("@amount", txtamount.Text);
                    command.ExecuteNonQuery();
                }
            }
            Payments Payments = new Payments();
            this.Hide();
            Payments.Show();
        }

            private void home_Click(object sender, EventArgs e)
        {
            MainForm Mainform = new MainForm();
            this.Hide();
            Mainform.Show();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Payments Payments = new Payments();
            this.Hide();
            Payments.Show();
        }

        private void mpayment_Load(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            {
                connection.Open();
                string query = "UPDATE mpayment SET ";

                if (!string.IsNullOrEmpty(txtamount.Text))
                {
                    query += "amount = @amount, ";
                }

                if (!string.IsNullOrEmpty(txttransaction.Text))
                {
                    query += "transaction = @transaction, ";
                }

                // Remove the trailing comma and space
                query = query.TrimEnd(',', ' ');

                query += " WHERE name = @name";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", txtName.Text);

                    if (!string.IsNullOrEmpty(txtamount.Text))
                    {
                        command.Parameters.AddWithValue("@amount", txtamount.Text);
                    }

                    if (!string.IsNullOrEmpty(txttransaction.Text))
                    {
                        command.Parameters.AddWithValue("@transaction", txttransaction.Text);
                    }

                    command.ExecuteNonQuery();
                }
            }

            Payments Payments = new Payments();
            this.Hide();
            Payments.Show();
        }

    }
}
