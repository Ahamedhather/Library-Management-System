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
    public partial class BooksForm : Form
    {
        string connectionString = "server=localhost;user=root;password=;database=librarydb";

        public BooksForm()
        {
            InitializeComponent();
            LoadBooks();
        }


        private void LoadBooks()
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "SELECT * FROM books";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBooks.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading books: " + ex.Message);
            }
        }
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "INSERT INTO books (Title, Author, ISBN, PublicationYear, Category, Status) " +
                               "VALUES (@Title, @Author, @ISBN, @Year, @Category, 'Available')";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Title", txtTitle.Text);
                cmd.Parameters.AddWithValue("@Author", txtAuthor.Text);
                cmd.Parameters.AddWithValue("@ISBN", txtISBN.Text);
                cmd.Parameters.AddWithValue("@Year", txtYear.Text);
                cmd.Parameters.AddWithValue("@Category", txtCategory.Text);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Book added successfully!");
                LoadBooks();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding book: " + ex.Message);
            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "UPDATE books SET Title=@Title, Author=@Author, ISBN=@ISBN, PublicationYear=@Year, Category=@Category WHERE BookID=@BookID";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Title", txtTitle.Text);
                cmd.Parameters.AddWithValue("@Author", txtAuthor.Text);
                cmd.Parameters.AddWithValue("@ISBN", txtISBN.Text);
                cmd.Parameters.AddWithValue("@Year", txtYear.Text);
                cmd.Parameters.AddWithValue("@Category", txtCategory.Text);
                cmd.Parameters.AddWithValue("@BookID", txtBookID.Text);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Book updated successfully!");
                LoadBooks();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating book: " + ex.Message);
            }
        }
        private void ClearFields()
        {
            
            txtTitle.Clear();
            txtAuthor.Clear();
            txtISBN.Clear();
            txtYear.Clear();
            txtCategory.Clear();
        }
        private void guna2Button3_Click(object sender, EventArgs e)
        {
            if (txtBookID.Text == "") { MessageBox.Show("Select a book to delete."); return; }

            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "DELETE FROM books WHERE BookID=@BookID";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@BookID", txtBookID.Text);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Book deleted successfully!");
                LoadBooks();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting book: " + ex.Message);
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBooks.Rows[e.RowIndex];
                txtBookID.Text = row.Cells["BookID"].Value.ToString();
                txtTitle.Text = row.Cells["Title"].Value.ToString();
                txtAuthor.Text = row.Cells["Author"].Value.ToString();
                txtISBN.Text = row.Cells["ISBN"].Value.ToString();
                txtYear.Text = row.Cells["PublicationYear"].Value.ToString();
                txtCategory.Text = row.Cells["Category"].Value.ToString();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "SELECT * FROM books WHERE Title LIKE @s OR Author LIKE @s";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@s", "%" + txtSearch.Text + "%");
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBooks.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching books: " + ex.Message);

            }
        }
    }
}
