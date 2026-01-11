using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Qu?n_Lý_Trung_Tâm_Ti?ng_Anh
{
    public static class UIHelper
    {
        public static class Colors
        {
            public static Color Primary = ColorTranslator.FromHtml("#3F51B5");
            public static Color Success = ColorTranslator.FromHtml("#4CAF50");
            public static Color Info = ColorTranslator.FromHtml("#2196F3");
            public static Color Warning = ColorTranslator.FromHtml("#FF9800");
            public static Color Danger = ColorTranslator.FromHtml("#F44336");
            public static Color Secondary = ColorTranslator.FromHtml("#9E9E9E");
            public static Color Light = ColorTranslator.FromHtml("#ECEFF1");
            public static Color Dark = ColorTranslator.FromHtml("#263238");
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Colors.Primary;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 40;
            
            dgv.DefaultCellStyle.SelectionBackColor = Colors.Info;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public static void StyleButton(Button btn, Color backColor)
        {
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        public static void ApplyFormStyle(Form form)
        {
            form.BackColor = Colors.Light;
            
            foreach (Control ctrl in GetAllControls(form))
            {
                if (ctrl is DataGridView)
                {
                    StyleDataGridView((DataGridView)ctrl);
                }
                else if (ctrl is Button)
                {
                    Button btn = (Button)ctrl;
                    if (btn.Text.Contains("Thêm"))
                        StyleButton(btn, Colors.Success);
                    else if (btn.Text.Contains("S?a") || btn.Text.Contains("S?a"))
                        StyleButton(btn, Colors.Info);
                    else if (btn.Text.Contains("Xóa"))
                        StyleButton(btn, Colors.Danger);
                    else if (btn.Text.Contains("Tìm"))
                        StyleButton(btn, Colors.Warning);
                    else
                        StyleButton(btn, Colors.Secondary);
                }
            }
        }

        private static IEnumerable<Control> GetAllControls(Control container)
        {
            foreach (Control ctrl in container.Controls)
            {
                yield return ctrl;
                foreach (Control child in GetAllControls(ctrl))
                {
                    yield return child;
                }
            }
        }
    }
}
