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
    public partial class makepayment : Form
    {
        private object transactionToUpdate;

        public makepayment()
        {
            InitializeComponent();
            
        }

        private void UpdateData()
        {
           /* using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password=;"))
            {
                try
                {
                    connection.Open();

                    // Assuming you have TextBox controls for user input
                    int employeeID = int.Parse(textBoxEmployeeID.Text);
                    string newName = textBoxNewName.Text;
                    // Add other fields as needed

                    // SQL query to update data
                    string query = $"UPDATE YourTableName SET EmployeeName = '{newName}' WHERE EmployeeID = {employeeID}";
                    // Modify the query based on your table structure and fields

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Data updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No rows were updated. Check your input or the existence of the record.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }*/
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

        private void makepayment_Load(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbCarType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            {
                connection.Open();
                string query = "INSERT INTO mpayment(name, phone, car_no, car_model, car_type, address, amount, transaction)" +
                    "VALUES(@name, @phone, @car_no, @car_model, @car_type, @address, @amount, @transaction)";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", txtName.Text);
                   // command.Parameters.AddWithValue("@phone", txtPhone.Text);
                   // command.Parameters.AddWithValue("@car_no", txtCarNo.Text);
                   // command.Parameters.AddWithValue("@car_model", txtCarModel.Text);
                 //   command.Parameters.AddWithValue("@car_type", cbCarType.Text);
                  //  command.Parameters.AddWithValue("@address", txtAddress.Text);
                    command.Parameters.AddWithValue("@amount", txtamount.Text);
                    command.Parameters.AddWithValue("@transaction", txttransaction.Text);
                    command.ExecuteNonQuery();
                }
            }
            Payments Payments = new Payments();
            this.Hide();
            Payments.Show();

        }

        private void txtCarNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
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
    }
}
