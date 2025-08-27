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
    public partial class login122 : Form
    {

        public login122()
        {
            InitializeComponent();
            
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnHideShow_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
          /*  txtpassword.UseSystemPasswordChar = !txtpassword.UseSystemPasswordChar;
            btnHideShow.Text = txtpassword.UseSystemPasswordChar ? "Show" : "Hide";
              if (btnHideShow.Text == "Show")
              {
                  btnHideShow.Text = "Hide";
                  txtpassword.PasswordChar = '\0';
              }
              else
              {
                  btnHideShow.Text = "Show";
                  txtpassword.PasswordChar = '*';
              } */
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            {
                connection.Open();

                string query = "SELECT * FROM employerreg" ;

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string storedname = reader["name"].ToString();
                            string storedPassword = reader["Password"].ToString();

                            string enteredname = txtname.Text;
                            string enteredPassword = txtpassword.Text;

                            if (storedname == enteredname && storedPassword == enteredPassword)
                            {
                                this.Hide();
                                MainForm mainForm = new MainForm();
                                mainForm.Show();
                                return; // Exit the method since login is successful
                            }
                        }
                    }
                }

                MessageBox.Show("Enter Valid Username or Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtpassword.UseSystemPasswordChar = !txtpassword.UseSystemPasswordChar;
            linkLabel1.Text = txtpassword.UseSystemPasswordChar ? "Show" : "Hide";
        }
    }
}
