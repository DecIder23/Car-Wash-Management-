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
    public partial class customerregistration : Form
    {
        public customerregistration()
        {
            InitializeComponent();
        }

        private void customerregistration_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm Mainform = new MainForm();
            this.Hide();
            Mainform.Show();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            customer customer = new customer();
            this.Hide();
            customer.Show();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            {
                connection.Open();

                string query = "INSERT INTO customerreg (name, phone, car_no, car_model, car_type, address) " +
                               "VALUES (@name, @phone, @car_no, @car_model, @car_type, @address)";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", txtName.Text);
                    command.Parameters.AddWithValue("@phone", txtPhone.Text);
                    command.Parameters.AddWithValue("@car_no", txtCarNo.Text);
                    command.Parameters.AddWithValue("@car_model", txtCarModel.Text);
                    command.Parameters.AddWithValue("@car_type", cbCarType.Text);
                    command.Parameters.AddWithValue("@address", txtAddress.Text);
                    command.ExecuteNonQuery();
                }
            }

            this.Hide();
            customer customer = new customer();
            customer.Show();

        }

        private void txtCarNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbCarType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtCarModel_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            {
                    connection.Open();

                    string query = "UPDATE customerreg SET ";

                    if (!string.IsNullOrEmpty(txtPhone.Text))
                    {
                        query += "phone = @phone, ";
                    }

                    if (!string.IsNullOrEmpty(txtCarNo.Text))
                    {
                        query += "car_no = @car_no, ";
                    }

                    if (!string.IsNullOrEmpty(txtCarModel.Text))
                    {
                        query += "car_model = @car_model, ";
                    }

                    if (!string.IsNullOrEmpty(cbCarType.Text))
                    {
                        query += "car_type = @car_type, ";
                    }

                    if (!string.IsNullOrEmpty(txtAddress.Text))
                    {
                        query += "address = @address, ";
                    }

                    // Remove the trailing comma and space
                    query = query.TrimEnd(',', ' ');

                    query += " WHERE name = @name";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@name", txtName.Text);

                        if (!string.IsNullOrEmpty(txtPhone.Text))
                        {
                            command.Parameters.AddWithValue("@phone", txtPhone.Text);
                        }

                        if (!string.IsNullOrEmpty(txtCarNo.Text))
                        {
                            command.Parameters.AddWithValue("@car_no", txtCarNo.Text);
                        }

                        if (!string.IsNullOrEmpty(txtCarModel.Text))
                        {
                            command.Parameters.AddWithValue("@car_model", txtCarModel.Text);
                        }

                        if (!string.IsNullOrEmpty(cbCarType.Text))
                        {
                            command.Parameters.AddWithValue("@car_type", cbCarType.Text);
                        }

                        if (!string.IsNullOrEmpty(txtAddress.Text))
                        {
                            command.Parameters.AddWithValue("@address", txtAddress.Text);
                        }

                        command.ExecuteNonQuery();
                    }
                }

                this.Hide();
                customer customer = new customer();
                customer.Show();

            }
    
    }
}
