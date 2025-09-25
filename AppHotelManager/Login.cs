using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppHotelManager
{
    public partial class Login : Form
    {
        DatabaseHelper db = new DatabaseHelper();


        public Login()
        {
            InitializeComponent();
        }
        bool CheckLogin(string username, string password)
        {
            string hashedPassword = HashMD5(password); // Mã hóa MD5

            string query = @"SELECT COUNT(*) FROM [vuc62834_zalo].[vuc62834_zalo].[Users]
                     WHERE Username = @user AND PasswordHash = @pass AND State = 'active'";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@user", username),
        new SqlParameter("@pass", hashedPassword)
            };

            object result = db.ExecuteScalar(query, parameters);
            int count = Convert.ToInt32(result);

            return count > 0;
        }

        string HashMD5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                    sb.Append(b.ToString("x2"));

                return sb.ToString(); // Kết quả là chuỗi MD5 dạng hex
            }
        }



            private void buttonLogin_Click(object sender, EventArgs e)
        {
            if (CheckLogin(textUserName.Text, textPassWords.Text))
            {

                Menu menuHome = new Menu();
                menuHome.login += MenuHome_login;
                this.Hide();
                menuHome.ShowDialog();

            }
            else
            {
                MessageBox.Show("Kiểm tra lại Tên người dùng hoặc Mật khẩu");
            }
        }

        private void MenuHome_login(object sender, EventArgs e)
        {
            this.Show();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                textUserName.Focus();
            }));
        }

        private void textPassWords_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                buttonLogin.PerformClick(); 
                e.Handled = true; 
            }
        }

        private void textUserName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                buttonLogin.PerformClick();
                e.Handled = true;
            }
        }
    }
}
