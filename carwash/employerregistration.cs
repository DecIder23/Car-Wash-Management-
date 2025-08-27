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
    public partial class employerregistration : Form
    {
       // private string mysqlCon;

        public employerregistration()
        {
            InitializeComponent();
         //  string mysqlCon = "server=127.0.0.1; user=root; database=carwash; password=";
         //  MySqlConnection mySqlConnection = new MySqlConnection(mysqlCon);
        }

        private void employerregistration_Load(object sender, EventArgs e)
        { 

        }

        private void dtDob_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtphone_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtaddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void cdrole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtsalary_TextChanged(object sender, EventArgs e)
        {

        }

        private void rdmale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdfemale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            {
                connection.Open();
                string query = "UPDATE employerreg SET ";

                if (!string.IsNullOrEmpty(etxtphone.Text))
                {
                    query += "phone = @phone, ";
                }

                if (!string.IsNullOrEmpty(etxtaddress.Text))
                {
                    query += "address = @address, ";
                }

                if (!string.IsNullOrEmpty(cdrole.Text))
                {
                    query += "role = @role, ";
                }

                if (!string.IsNullOrEmpty(etxtsalary.Text))
                {
                    query += "salary = @salary, ";
                }

                if (!string.IsNullOrEmpty(genderbox.Text))
                {
                    query += "gender = @gender, ";
                }

                if (!string.IsNullOrEmpty(txtpassword.Text))
                {
                    query += "password = @password, ";
                }

                if (!string.IsNullOrEmpty(txtblood.Text))
                {
                    query += "bloodgroup = @bloodgroup, ";
                }

                // Remove the trailing comma and space
                query = query.TrimEnd(',', ' ');

                query += " WHERE name = @name";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", etxtname.Text);

                    if (!string.IsNullOrEmpty(etxtphone.Text))
                    {
                        command.Parameters.AddWithValue("@phone", etxtphone.Text);
                    }

                    if (!string.IsNullOrEmpty(etxtaddress.Text))
                    {
                        command.Parameters.AddWithValue("@address", etxtaddress.Text);
                    }

                    if (!string.IsNullOrEmpty(cdrole.Text))
                    {
                        command.Parameters.AddWithValue("@role", cdrole.Text);
                    }

                    if (!string.IsNullOrEmpty(etxtsalary.Text))
                    {
                        command.Parameters.AddWithValue("@salary", etxtsalary.Text);
                    }

                    if (!string.IsNullOrEmpty(genderbox.Text))
                    {
                        command.Parameters.AddWithValue("@gender", genderbox.Text);
                    }

                    if (!string.IsNullOrEmpty(txtpassword.Text))
                    {
                        command.Parameters.AddWithValue("@password", txtpassword.Text);
                    }

                    if (!string.IsNullOrEmpty(txtblood.Text))
                    {
                        command.Parameters.AddWithValue("@bloodgroup", txtblood.Text);
                    }

                    command.ExecuteNonQuery();
                }
            }

            employer employer = new employer();
            this.Hide();
            employer.Show();
        }


        private void btncancel_Click(object sender, EventArgs e)
        {
            employer employer = new employer();
            this.Hide();
            employer.Show();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void erhome_Click(object sender, EventArgs e)
        {
            MainForm Mainform = new MainForm();
            this.Hide();
            Mainform.Show();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            using(MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            {
                connection.Open();
                string query = "INSERT INTO employerreg (name,phone,address,role,salary,gender,password,bloodgroup)" +
                    "Values(@name,@phone,@address,@role,@salary,@gender,@password,@bloodgroup)";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", etxtname.Text);
                  // /command.Parameters.AddWithValue("@dateofbirth", edtDob.Text);
                    command.Parameters.AddWithValue("@phone", etxtphone.Text);
                    command.Parameters.AddWithValue("@address", etxtaddress.Text);
                    command.Parameters.AddWithValue("@role", cdrole.Text);
                    command.Parameters.AddWithValue("@salary", etxtsalary.Text);
                    command.Parameters.AddWithValue("@gender", genderbox.Text);
                    command.Parameters.AddWithValue("@password", txtpassword.Text);
                    command.Parameters.AddWithValue("@bloodgroup", txtblood.Text);
                    command.ExecuteNonQuery();
                }
            }
            employer employer = new employer();
            this.Hide();
            employer.Show();
        }
    }
}
