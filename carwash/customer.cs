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
    public partial class customer : Form
    {
        MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password=");
        MySqlCommand command;
        MySqlDataAdapter adapter;
        public customer()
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
                string query = "SELECT * FROM customerreg";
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



        private void chome_Click(object sender, EventArgs e)
        {
            MainForm Mainform = new MainForm();
            this.Hide();
            Mainform.Show();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            customerregistration customerregistration = new customerregistration();
            this.Hide();
            customerregistration.Show();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void customer_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            // If the clicked cell is in the last column (the delete column)
            /*    if (e.ColumnIndex == dataGridView1.ColumnCount - 1)
               {
                   // Get the id of the selected row
                   int name = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);

                   // Define the delete command
                   string query = "DELETE FROM customerreg WHERE name = @name";

                   // Open the connection
                   connection.Open();

                   // Create a new command and assign the query and connection
                   command = new MySqlCommand(query, connection);

                   // Add the id parameter
                   command.Parameters.AddWithValue("@name", name);

                   // Execute the command
                   command.ExecuteNonQuery();
            /
                   // Close the connection
                   connection.Close();

                   // Reload the data
                   LoadData();
               }
               */

            if (e.ColumnIndex == dataGridView1.ColumnCount - 1 && e.RowIndex >= 0) // assuming the delete button is in the last column
            {
                int rowIndex = e.RowIndex;
                //   string name = Convert.ToInt32(dataGridView1.Rows[rowIndex].Cells["name"].Value.ToString());
                string name = dataGridView1.Rows[rowIndex].Cells["name"].Value.ToString(); // replace "RecordId" with the actual column name that contains the record id

                // execute the delete SQL command using the connection string and the record id
                string connectionString = "Server=localhost;Database=carwash; User=root; Password=;";
                string deleteSql = "DELETE FROM name WHERE name = @name";

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    using (MySqlCommand command = new MySqlCommand(deleteSql, connection))
                    {
                        command.Parameters.AddWithValue("@name", name);
                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }

                // remove the row from the DataGridView
                dataGridView1.Rows.RemoveAt(rowIndex);
            }

        }

        private void customer_Load_1(object sender, EventArgs e)
        {

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            {
                connection.Open();
                 

                string query = "DELETE FROM customerreg WHERE name = @name";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", txtcustomer.Text);
                    command.ExecuteNonQuery();
                }

            }
            LoadData();
        }

        private void btnrefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "server=127.0.0.1; user=root; database=carwash; password=";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM customerreg WHERE name = @name";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", txtcustomer.Text);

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
            string retrievedAddress = reader["car_no"].ToString();
            string retrievedRole = reader["car_model"].ToString();
            string retrievedsalary = reader["car_type"].ToString();
            string retrievedgender = reader["address"].ToString();
            dataGridView1.Rows.Add(retrievedName, retrievedPhone, retrievedAddress, retrievedRole, retrievedsalary, retrievedgender);
        }
    }
}