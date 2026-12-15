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
    public partial class TransactionsForm : Form
    {
        string connectionString = "server=localhost;user=root;password=;database=librarydb";
        MySqlConnection con = new MySqlConnection("server=localhost;userid=root;password=;database=librarydb");

        public TransactionsForm()
        {
            InitializeComponent();
            LoadTransactions();
        }

        private void LoadTransactions()
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "SELECT t.TransactionID, m.FullName, b.Title, t.IssueDate, t.DueDate, t.ReturnDate, t.Fine, t.Type " +
                               "FROM transactions t " +
                               "JOIN members m ON t.MemberID=m.MemberID " +
                               "JOIN books b ON t.BookID=b.BookID";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvTransactions.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transactions: " + ex.Message);
            }
        }
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();

                // Update Book Status
                string updateBook = "UPDATE books SET Status='Issued' WHERE BookID=@BookID";
                MySqlCommand cmdUpdate = new MySqlCommand(updateBook, con);
                cmdUpdate.Parameters.AddWithValue("@BookID", txtBookID.Text);
                cmdUpdate.ExecuteNonQuery();

                // Insert Transaction
                string query = "INSERT INTO transactions (MemberID, BookID, IssueDate, DueDate, Type) " +
                               "VALUES (@MemberID, @BookID, CURDATE(), @DueDate, 'Issue')";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MemberID", txtMemberID.Text);
                cmd.Parameters.AddWithValue("@BookID", txtBookID.Text);
                cmd.Parameters.AddWithValue("@DueDate", dtpDueDate.Value.Date);
                cmd.ExecuteNonQuery();

                con.Close();
                MessageBox.Show("Book issued successfully!");
                LoadTransactions();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error issuing book: " + ex.Message);
            }
        }
        private void ClearFields()
        {
            
            txtMemberID.Clear();
            txtBookID.Clear();
            dtpDueDate.Value = DateTime.Now;
        }
        private void btnReturn_Click(object sender, EventArgs e)
        {

            if (txtTransactionID.Text == "")
            {
                MessageBox.Show("Select a transaction to return.");
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    // Get DueDate + BookID from the transaction
                    string getTransaction = "SELECT DueDate, BookID FROM transactions WHERE TransactionID=@tid";
                    MySqlCommand getCmd = new MySqlCommand(getTransaction, con);
                    getCmd.Parameters.AddWithValue("@tid", txtTransactionID.Text);

                    MySqlDataReader dr = getCmd.ExecuteReader();
                    if (!dr.Read())
                    {
                        MessageBox.Show("Transaction not found.");
                        return;
                    }

                    DateTime dueDate = Convert.ToDateTime(dr["DueDate"]);
                    int bookId = Convert.ToInt32(dr["BookID"]);
                    dr.Close();

                    // Fine calculation
                    decimal fine = 0;
                    if (DateTime.Now.Date > dueDate)
                    {
                        int daysLate = (DateTime.Now.Date - dueDate).Days;
                        fine = daysLate * 10; // fine = 10 per day
                    }

                    // Update transaction with return info
                    string updateTrans = "UPDATE transactions SET ReturnDate=CURDATE(), Fine=@Fine, Type='Return' WHERE TransactionID=@tid";
                    MySqlCommand cmd = new MySqlCommand(updateTrans, con);
                    cmd.Parameters.AddWithValue("@Fine", fine);
                    cmd.Parameters.AddWithValue("@tid", txtTransactionID.Text);
                    cmd.ExecuteNonQuery();

                    // ✅ Update book status properly using BookID
                    string updateBook = "UPDATE books SET Status='Available' WHERE BookID=@BookID";
                    MySqlCommand cmdUpdate = new MySqlCommand(updateBook, con);
                    cmdUpdate.Parameters.AddWithValue("@BookID", bookId);
                    cmdUpdate.ExecuteNonQuery();

                    MessageBox.Show("Book returned successfully! Fine: " + fine);
                }

                LoadTransactions();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error returning book: " + ex.Message);
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "SELECT t.TransactionID, m.FullName, b.Title, t.IssueDate, t.DueDate, t.ReturnDate, t.Fine, t.Type " +
                               "FROM transactions t " +
                               "JOIN members m ON t.MemberID=m.MemberID " +
                               "JOIN books b ON t.BookID=b.BookID " +
                               "WHERE m.FullName LIKE @s OR b.Title LIKE @s";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@s", "%" + txtSearch.Text + "%");
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvTransactions.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching transactions: " + ex.Message);
            }
        }

        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTransactions.Rows[e.RowIndex];
                txtTransactionID.Text = row.Cells["TransactionID"].Value.ToString();
                txtMemberID.Text = row.Cells["FullName"].Value.ToString();  // for display
                txtBookID.Text = row.Cells["Title"].Value.ToString();       // for display
            }
        }
    }
}
