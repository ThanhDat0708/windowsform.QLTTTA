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
using Microsoft.Reporting.WinForms;
using System.IO;

namespace Quản_Lý_Trung_Tâm_Tiếng_Anh
{
    public partial class ds : Form
    {
        public ds()
        {
            InitializeComponent();
        }

        private void ds_Load(object sender, EventArgs e)
        {
            try
            {
                // Tối ưu cho MDI child
                if (this.MdiParent != null)
                {
                    this.FormBorderStyle = FormBorderStyle.None;
                    this.Dock = DockStyle.Fill;
                }
                
                // Khởi tạo ReportViewer
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local;
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            // Kiểm tra input
            if (string.IsNullOrWhiteSpace(txtNhap.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập mã học viên!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtNhap.Focus();
                return;
            }

            // 1. Tạo DataSet
            DataSet dsReport = new DataSet();

            // 2. Chuỗi kết nối
            string chuoiKN = @"Data Source=DESKTOP-0A3K9BM\SQLEXPRESS;Initial Catalog=QLTT;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

            // 3. Câu lệnh SQL
            string query = @"
                SELECT 
                    LOPHOC.MaLop,
                    LOPHOC.TenLop,
                    HOCVIEN.MaHV,
                    HOCVIEN.TenHV,
                    DANGKY.NgayDangKy,
                    KETQUA.DiemCuoiKy
                FROM DANGKY
                INNER JOIN HOCVIEN ON DANGKY.MaHV = HOCVIEN.MaHV
                INNER JOIN LOPHOC ON DANGKY.MaLop = LOPHOC.MaLop
                LEFT JOIN KETQUA ON DANGKY.MaHV = KETQUA.MaHV 
                             AND DANGKY.MaLop = KETQUA.MaLop
                WHERE HOCVIEN.MaHV = @MaHV
                ORDER BY LOPHOC.MaLop";

            try
            {
                using (SqlConnection conn = new SqlConnection(chuoiKN))
                {
                    conn.Open();

                    // 4. Command với tham số
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaHV", txtNhap.Text.Trim());

                        // 5. DataAdapter
                        SqlDataAdapter da = new SqlDataAdapter(cmd);

                        // 6. Đổ dữ liệu
                        da.Fill(dsReport, "dsTT");
                    }
                }

                // Kiểm tra có dữ liệu không
                if (dsReport.Tables["dsTT"].Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy dữ liệu cho mã học viên: " + txtNhap.Text.Trim(),
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // 7. Xác định đường dẫn đầy đủ của file .rdlc
                string reportPath = Path.Combine(Application.StartupPath, "ds.rdlc");

                // Kiểm tra file có tồn tại không
                if (!File.Exists(reportPath))
                {
                    MessageBox.Show(
                        $"Không tìm thấy file báo cáo tại:\n{reportPath}\n\nVui lòng kiểm tra file ds.rdlc có trong thư mục bin\\Debug hoặc bin\\Release",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                // 8. ReportDataSource
                ReportDataSource rds = new ReportDataSource("dsTT", dsReport.Tables["dsTT"]);

                // 9. Gán cho ReportViewer
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.ReportPath = reportPath;
                reportViewer1.LocalReport.DataSources.Add(rds);

                // 10. Refresh
                reportViewer1.LocalReport.Refresh();
                reportViewer1.RefreshReport();
                
                MessageBox.Show("Tải báo cáo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối cơ sở dữ liệu: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message + "\n\nStack Trace:\n" + ex.StackTrace,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
