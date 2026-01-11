using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quản_Lý_Trung_Tâm_Tiếng_Anh
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        string chuoiKN = @"Data Source=DESKTOP-0A3K9BM\SQLEXPRESS;Initial Catalog=QLTT;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        private void Login_Load(object sender, EventArgs e)
        {
            txtDK.Focus();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtDK.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDK.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassWord.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassWord.Focus();
                return false;
            }

            return true;
        }

        private bool AuthenticateUser(string username, string password)
        {
            using (SqlConnection connection = new SqlConnection(chuoiKN))
            {
                try
                {
                    connection.Open();
                    string sql = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDN = @username AND Password = @password";
                    
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", password);
                        
                        int count = (int)command.ExecuteScalar();
                        return count > 0;
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

     

        private void bntDangNhap_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            string username = txtDK.Text.Trim();
            string password = txtPassWord.Text;

            if (AuthenticateUser(username, password))
            {
                MessageBox.Show("Đăng nhập thành công!");
                
                this.Hide();
                FtableManager  tablemanager = new FtableManager();
                tablemanager.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassWord.Clear();
                txtDK.Focus();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(MessageBox.Show("Bạn có muốn thoát đăng nhập không ?","Thông báo",MessageBoxButtons.OKCancel)!= System.Windows.Forms.DialogResult.OK)
            {
                e.Cancel = true;
            }    
        }

        private void bntDangkylogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            DangKy dangKyForm = new DangKy();
            DialogResult result = dangKyForm.ShowDialog();
            
            if (result == DialogResult.OK)
            {
                MessageBox.Show("Đăng ký thành công! Vui lòng đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
            this.Show();
            txtDK.Focus();
        }

        private void lnkDangKy_LinkClicked(object sender, System.Windows.Forms.LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            DangKy dangKyForm = new DangKy();
            DialogResult result = dangKyForm.ShowDialog();
            
            if (result == DialogResult.OK)
            {
                MessageBox.Show("Đăng ký thành công! Vui lòng đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
            this.Show();
            txtDK.Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
