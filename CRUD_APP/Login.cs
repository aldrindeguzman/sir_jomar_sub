using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_APP
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //get username and passsword fron the textboxes
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            //if username or password is empty
            if (username == "" || password == "")
            {
                MessageBox.Show("plaese enter username and password");
                return;//stpt login process
            }
        }
    }
}
