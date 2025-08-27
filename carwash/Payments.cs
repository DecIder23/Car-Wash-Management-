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
    public partial class Payments : Form
    {
        MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password=;");
        MySqlCommand command;
        MySqlDataAdapter adapter;
        MySqlDataReader reader;
        public Payments()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            {
                string connectionstring = "server=127.0.0.1; user=root; database=carwash; password=;";

                using (MySqlConnection connection = new MySqlConnection(connectionstring))
                {
                    connection.Open();

                    string query = "Select c.name,c.phone, c.car_no, c.car_model, c.car_type, c.address,  m.transaction,m.amount FROM customerreg c INNER JOIN mpayment m ON c.name=m.name";
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);

                            dataGridView1.DataSource = dataTable;
                        }
                    }
                }
            }
        } 

        /*  private void LoadData() 
          {
              {
                  string connectionstring = "server=127.0.0.1; user=root; database=carwash; password=;";

                  using (MySqlConnection connection = new MySqlConnection(connectionstring))
                  {
                      connection.Open();

                      string query = "Select name,name FROM customerreg inner jion mpayment on customerreg.name=mpayment.name";
                      using (MySqlCommand cmd = new MySqlCommand(query, connection))
                      {
                          using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                          {
                              DataTable dataTable = new DataTable();
                              adapter.Fill(dataTable);

                              dataGridView1.DataSource = dataTable;
                          }
                      }
                  }
              }
          } */

        private void phome_Click(object sender, EventArgs e)
        {
            MainForm Mainform = new MainForm();
            this.Hide();
            Mainform.Show();
        }

        private void Payments_Load(object sender, EventArgs e)
        {

        }

        private void Addpayment_Click(object sender, EventArgs e)
        {
            mpayment mpayment = new mpayment();
            this.Hide();
            mpayment.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            /*  var dataTable = new DataTable();
              using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
              {
                  connection.Open();
                  string query = "SELECT name, phone, car_no, car_model, car_type, address, amount FROM mpayment";

                  using (MySqlCommand command = new MySqlCommand(query, connection))
                  {
                      using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                      {
                          adapter.Fill(dataTable);
                      }
                  }
              }
              dataGridView1.DataSource = dataTable;
              dataGridView1.AllowUserToAddRows = false;
              dataGridView1.AllowUserToDeleteRows = false;
              dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;
              dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
              dataGridView1.MultiSelect = false;
          }*/
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            {
                connection.Open();


                string query = "DELETE FROM mpayment WHERE name = @name";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", txtpayment.Text);
                    command.ExecuteNonQuery();
                }

            }
            LoadData();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            {
                connection.Open();
                string query = "UPDATE mpayment SET Name = @Name, Price = @Price, Detail = @Detal where name = @name";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", txtpayment.Text);
                    command.ExecuteNonQuery();
                }
            }

        }

        private void btnrefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            {
                connection.Open();
            string query = "Select c.name,c.phone, c.car_no, c.car_model, c.car_type, c.address,  m.transaction,m.amount FROM customerreg c INNER JOIN mpayment m ON c.name=m.name where c.name =@name";

            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@name", txtpayment.Text);

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        dataGridView1.DataSource = null;
                        DataTable dataTable = new DataTable();
                        dataTable.Load(reader);
                        dataGridView1.DataSource = dataTable;

                    }
                    else
                    {
                        MessageBox.Show("No record found.");
                    }
                }
            }
        }
    }
        private void UpdateDataGridViewFromReader(MySqlDataReader reader)
        {
            string retrievedName = reader["c.name"].ToString();
            string retrievedPhone = reader["c.phone"].ToString();
            string retrievedcar_no = reader["c.car_no"].ToString();
            string retrievedcar_model = reader["c.car_model"].ToString();
            string retrievedcar_type = reader["c.car_type"].ToString();
            string retrievedaddress = reader["c.address"].ToString();
            string retrievedtransaction = reader["m.transaction"].ToString();
            string retrievedamount = reader["m.amount"].ToString();
            dataGridView1.Rows.Add(retrievedName, retrievedPhone, retrievedcar_no, retrievedcar_model, retrievedcar_type,retrievedaddress,retrievedtransaction,retrievedamount);
        }
    }
}
    
