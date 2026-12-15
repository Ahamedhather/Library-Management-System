using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Management_System
{
    public partial class Book_Search : Form
    {
        string connectionString = "server=localhost;user=root;password=;database=librarydb";

        public Book_Search()
        {
            InitializeComponent();
            LoadAvailableBooks();
        }


        private void LoadAvailableBooks()
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "SELECT BookID, Title, Author, ISBN, PublicationYear, Category " +
                               "FROM books WHERE Status='Available'";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSearchBooks.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading books: " + ex.Message);
            }
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "SELECT BookID, Title, Author, ISBN, PublicationYear, Category " +
                               "FROM books WHERE Status='Available' AND (Title LIKE @s OR Author LIKE @s)";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@s", "%" + txtSearch.Text + "%");
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSearchBooks.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching books: " + ex.Message);
            }
        }
    }
}
