using System;
using System.Drawing;
using System.Windows.Forms;

namespace Quản_Lý_Trung_Tâm_Tiếng_Anh
{
    public partial class FtableManager : Form
    {
        public FtableManager()
        {
            InitializeComponent();
        }

        private void FtableManager_Load(object sender, EventArgs e)
        {
            try
            {
                ApplyInteractiveEffects(); // Chỉ thêm hover effects

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load giao diện: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyInteractiveEffects()
        {
            try
            {
                // Chỉ thêm hover effects vì màu sắc đã set trong Designer
                foreach (ToolStripMenuItem item in menuStrip2.Items)
                {
                    var menuItem = item;
                    item.MouseEnter += (s, ev) =>
                    {
                        menuItem.BackColor = ColorTranslator.FromHtml("#34495E");
                    };
                    item.MouseLeave += (s, ev) =>
                    {
                        menuItem.BackColor = ColorTranslator.FromHtml("#2C3E50");
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi ApplyInteractiveEffects: " + ex.Message);
            }
        }


        private void quảnLýToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát không?",
                "Xác Nhận Thoát.",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Hide();
                Login loginForm = new Login();
                loginForm.ShowDialog();
                this.Close();
            }
        }

        private void adminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            // Kiểm tra xem form đã mở chưa
            foreach (Form f in this.MdiChildren)
            {
                if (f is fAdmin)
                {
                    f.WindowState = FormWindowState.Maximized;
                    f.Activate();
                    return;
                }
            }

            // Mở form mới
            fAdmin adminForm = new fAdmin();
            adminForm.MdiParent = this;
            adminForm.WindowState = FormWindowState.Maximized;
            adminForm.Show();
        }

        private void danhSáchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f is ds)
                {
                    f.WindowState = FormWindowState.Maximized;
                    f.Activate();
                    return;
                }
            }

            // Mở form mới
            ds adminForm = new ds();
            adminForm.MdiParent = this;
            adminForm.WindowState = FormWindowState.Maximized;
            adminForm.Show();
            
        }
    }
}
