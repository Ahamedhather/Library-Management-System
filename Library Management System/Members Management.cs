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
    public partial class Members_Management : Form
    {
        string connectionString = "server=localhost;user=root;password=;database=librarydb";

        public Members_Management()
        {
            InitializeComponent();
            LoadMembers();
        }
        private void ClearFields()
        {
           
            txtFullName.Clear();
            txtContact.Clear();
        }
        private void LoadMembers()
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "SELECT * FROM members";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMembers.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading members: " + ex.Message);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "INSERT INTO members (FullName, Contact) VALUES (@FullName, @Contact)";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Member added successfully!");
                LoadMembers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding member: " + ex.Message);
            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            if (txtMemberID.Text == "") { MessageBox.Show("Select a member to update."); return; }

            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "UPDATE members SET FullName=@FullName, Contact=@Contact WHERE MemberID=@MemberID";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@MemberID", txtMemberID.Text);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Member updated successfully!");
                LoadMembers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating member: " + ex.Message);
            }
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            if (txtMemberID.Text == "") { MessageBox.Show("Select a member to delete."); return; }

            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "DELETE FROM members WHERE MemberID=@MemberID";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MemberID", txtMemberID.Text);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Member deleted successfully!");
                LoadMembers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting member: " + ex.Message);
            }
        }

        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMembers.Rows[e.RowIndex];
                txtMemberID.Text = row.Cells["MemberID"].Value.ToString();
                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                txtContact.Text = row.Cells["Contact"].Value.ToString();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                string query = "SELECT * FROM members WHERE FullName LIKE @s OR Contact LIKE @s";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@s", "%" + txtSearch.Text + "%");
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMembers.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching member: " + ex.Message);
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
