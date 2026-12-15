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
    public partial class login : Form
    {
        string connectionString = "server=localhost;user=root;password=;database=librarydb";

        MySqlConnection con = new MySqlConnection("server=localhost;userid=root;password=;database=librarydb");

        public login()
        {
            InitializeComponent();
            
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection con = new MySqlConnection("server=localhost;user=root;password=;database=librarydb");
                con.Open();
                string query = "SELECT * FROM users WHERE Username=@username AND Password=@password AND Role=@role";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());

                MySqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    dr.Read();
                    string role = dr["Role"].ToString();
                    string contact = dr["Contact"].ToString(); // 👈 important for members

                    MessageBox.Show("Login Successful!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();

                    if (role == "Admin")
                        new AdminDashboard().Show();
                    else if (role == "Librarian")
                        new LibrarianDashboard().Show();
                    else if (role == "Member")
                    {
                        dr.Close(); // close before new query
                                    // get MemberID from members table
                        MySqlCommand cmd2 = new MySqlCommand("SELECT MemberID FROM members WHERE Contact=@contact", con);
                        cmd2.Parameters.AddWithValue("@contact", contact);
                        object result = cmd2.ExecuteScalar();
                        int memberId = Convert.ToInt32(result);

                        new MemberDashboard(memberId).Show();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Login!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message);
            }
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

            txtUsername.Clear();
            txtPassword.Clear();
        }
    }
}
