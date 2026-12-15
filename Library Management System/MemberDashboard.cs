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
    public partial class MemberDashboard : Form
    {
        private int memberId;
        public MemberDashboard(int id)
        {
            InitializeComponent();
            memberId = id;
            
        }
        public void loadform(object Form)
        {
            if (this.mainpanel.Controls.Count > 0)
                this.mainpanel.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.mainpanel.Controls.Add(f);
            this.mainpanel.Tag = f;
            f.Show();
        }
        private void guna2Button5_Click(object sender, EventArgs e)
        {
            // Confirm logout
            DialogResult result = MessageBox.Show("Are you sure you want to log out?",
                                                  "Logout",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();  // hide current Dashboard
                login login = new login();
                login.Show(); // show login form again
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            loadform(new Book_Search());
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

            loadform(new MemberTransactionsForm(memberId));

        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
