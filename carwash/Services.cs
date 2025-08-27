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
    public partial class Services : Form
    {
       // MySqlDataAdapter adapter;
       // MySqlCommand cmd;
        public Services()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            string connectionString = "server = localhost; user= root; database=carwash; password= ; ";

            using(MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM mservice";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    using(MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.DataSource = dataTable;
                    }
                }
            }
        }

        private void shome_Click(object sender, EventArgs e)
        {
            MainForm Mainform = new MainForm();
            this.Hide();
            Mainform.Show();
        }

        private void addservice_Click(object sender, EventArgs e)
        {
            Addservice Addservice = new Addservice();
            this.Hide();
            Addservice.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            using(MySqlConnection connection  = new MySqlConnection("server=127.0.0.1; user=root; database=carwash; password="))
            {
                connection.Open();
                string query = "Delete from mservice where name = @name";
                using(MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", txtservice.Text);
                    command.ExecuteNonQuery();
                }
            }
            LoadData();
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
                string query = "SELECT * FROM mservice WHERE name = @name";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", txtservice.Text);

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
            string retrievedPhone = reader["Price"].ToString();
            string retrievedAddress = reader["Detail"].ToString();
            dataGridView1.Rows.Add(retrievedName, retrievedPhone, retrievedAddress );
        }
    }
}
