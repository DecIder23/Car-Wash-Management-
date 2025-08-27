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
    public partial class employer : Form
    {
        MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password=");
        MySqlCommand command;
        MySqlDataAdapter adapter;
        MySqlDataReader reader;
        public employer()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            // Connection string for your MySQL database
            string connectionString = "Server=localhost;Database=carwash; User=root; Password=;";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                // SQL query to fetch data from your table
                string query = "SELECT * FROM employerreg";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        // Bind the DataTable to the DataGridView
                        dataGridView1.DataSource = dataTable;
                    }
                }
            }
        }


        private void btnadd_Click(object sender, EventArgs e)
        {
            employerregistration employerregistration = new employerregistration();
            this.Hide();
            employerregistration.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            /*//   void InitializeDataGridView()
            // {
            var dataTable = new DataTable();
            // string query = "SELECT name, phone, car_no, car_model, car_type, address FROM customerreg";

            using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            {
                connection.Open();

                //  string query = "SELECT ItemID, ItemName, Category, Price, StockQuantity FROM inventory";
                string query = "SELECT name,  phone, address, role, salary,  password FROM employerreg";
                
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }

            dataGridView1.DataSource = dataTable;

            // Make the DataGridView read-only
            dataGridView1.ReadOnly = true;

            // Disable user additions, deletions, and edits
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;

            // Disable cell highlighting
            // Disable cell selection
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            // }*/
        }

        private void ehome_Click(object sender, EventArgs e)
        {
            MainForm Mainform = new MainForm();
            this.Hide();
            Mainform.Show();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            {
                connection.Open();


                string query = "DELETE FROM employerreg WHERE name = @name";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", txtemployer.Text);
                    command.ExecuteNonQuery();
                }

            }
            LoadData();
        }

        private void employer_Load(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            string connectionString = "server=127.0.0.1; user=root; database=carwash; password=";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM employerreg WHERE name = @name";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", txtemployer.Text);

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
            string retrievedName = reader["name"].ToString();
            string retrievedPhone = reader["phone"].ToString();
            string retrievedAddress = reader["address"].ToString();
            string retrievedRole = reader["role"].ToString();
            string retrievedsalary = reader["salary"].ToString();
            string retrievedgender = reader["gender"].ToString();
            string retrievedPassword = reader["password"].ToString();
            string retrievedbloodgroup = reader["bloodgroup"].ToString();
            dataGridView1.Rows.Add(retrievedName, retrievedPhone, retrievedAddress, retrievedRole, retrievedsalary, retrievedgender, retrievedPassword, retrievedbloodgroup);
        }

        private void btnrefresh_Click(object sender, EventArgs e)
        {
            LoadData(); 
        }

        private void btnrefresh_Click_1(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
