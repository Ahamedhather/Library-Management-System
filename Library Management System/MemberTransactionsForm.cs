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
    public partial class MemberTransactionsForm : Form
    {
        string connectionString = "server=localhost;user=root;password=;database=librarydb";
        private int memberId;


        public MemberTransactionsForm(int id)
        {
            InitializeComponent();
            memberId = id;
            LoadMyTransactions();
            LoadTotalFine();
        }

        private void LoadMyTransactions()
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "SELECT t.TransactionID, b.Title AS BookTitle, " +
                               "t.IssueDate, t.DueDate, t.ReturnDate, t.Fine, t.Type " +
                               "FROM transactions t " +
                               "JOIN books b ON t.BookID = b.BookID " +
                               "WHERE t.MemberID = @mid";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@mid", memberId);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMyTransactions.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transactions: " + ex.Message);
            }
        }

      
        private void LoadTotalFine()
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "SELECT SUM(Fine) FROM transactions WHERE MemberID=@mid";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@mid", memberId);
                object result = cmd.ExecuteScalar();
                con.Close();

                lblTotalFine.Text = "Total Fine: " + (result != DBNull.Value ? result.ToString() : "0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating fines: " + ex.Message);
            }
        }

    }
}
