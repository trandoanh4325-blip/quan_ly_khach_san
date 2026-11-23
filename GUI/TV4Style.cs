using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLKS.GUI
{
    // Phong cách thống nhất cho tất cả các màn hình TV4, không sửa frmMain của nhóm.
    internal static class TV4Style
    {
        internal static readonly Color Navy = Color.FromArgb(24, 56, 105);
        internal static readonly Color Border = Color.FromArgb(215, 225, 235);
        internal static readonly Color Pale = Color.FromArgb(245, 248, 252);

        internal static void Form(Form f)
        {
            f.Font = new Font("Segoe UI", 10F);
            f.BackColor = Color.White;
            f.AutoScaleMode = AutoScaleMode.Font;
            f.MinimumSize = new Size(720, 540);
        }

        internal static void Grid(DataGridView grid)
        {
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Color.White;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeight = 36;
            grid.RowTemplate.Height = 32;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Pale;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 254);
        }

        internal static void List(ListView lv)
        {
            lv.Font = new Font("Segoe UI", 10F);
            lv.BackColor = Color.White;
            lv.ForeColor = Color.FromArgb(37, 49, 63);
            lv.FullRowSelect = true;
            lv.MultiSelect = false;
            lv.HideSelection = false;
            lv.GridLines = true;
            lv.View = View.Details;
        }

        internal static void Button(Button button, bool primary = false)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = primary ? Navy : Border;
            button.BackColor = primary ? Navy : Color.White;
            button.ForeColor = primary ? Color.White : Navy;
            button.Cursor = Cursors.Hand;
            button.Margin = new Padding(4);
        }
    }
}
