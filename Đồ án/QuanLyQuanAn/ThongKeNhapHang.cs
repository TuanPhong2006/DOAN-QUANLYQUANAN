using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace QuanLyQuanAn
{
    public partial class ThongKeNhapHang : Form
    {
        //khai báo đối tượng lớp DataServices
        private lienket myDataServices;
        //khai báo đối tượng DataTable để lưu bản sao dữ liệu bảng nhacungcap
        private DataTable dtBien;
        public ThongKeNhapHang()
        {
            InitializeComponent();
        }

        private void ThongKeNhapHang_Load(object sender, EventArgs e)
        {
            //1. Tạo đối tượng
            myDataServices = new lienket();
            //nếu chưa kết nối được thì vẫn hiện from
            if (myDataServices.OpenDB() == false) return;
            //2. Hiển thị dữ liệu trong bảng NhaCungCap lên lưới
            Display();
            //3. thiết lập trạng thái các điều khiển
            SetControls(false);

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void SetControls(bool edit)
        {
            //thiết lập trạng thái các textBox
            txtTenNhaCungCap.Enabled = edit;
            txtTenSanPham.Enabled = edit;
            txtNgayNhap.Enabled = edit;
            txtSoLuong.Enabled = edit;
        }

        private void Display()
        {
            //định nghĩa câu lệnh SQL để truy vấn dữ liệu
            string sSql =
                "SELECT tblSanPham.TenSanPham, tblNhaCungCap.TenCongTy, tblCungCap.NgayNhap, tblCungCap.SoLuong " +
                "FROM tblNhaCungCap " +
                "INNER JOIN tblCungCap ON tblNhaCungCap.MaNhaCungCap = tblCungCap.MaNhaCungCap " +
                "INNER JOIN tblSanPham ON tblCungCap.MaSanPham = tblSanPham.MaSanPham";

            dtBien = myDataServices.RunQuery(sSql);
            if (dtBien == null) return;
            //hiển thị dữ liệu trong dtBien lên lưới
            dataGridView1.DataSource = dtBien;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            // Tìm kiếm theo tên nhà cung cấp hoặc tên sản phẩm bằng txtSearch.Text
            string searchVal = txtSearch.Text.Trim();
            string sSql = "SELECT tblSanPham.TenSanPham, tblNhaCungCap.TenCongTy, tblCungCap.NgayNhap, tblCungCap.SoLuong " +
                          " FROM tblNhaCungCap " +
                          "INNER JOIN tblCungCap ON tblNhaCungCap.MaNhaCungCap = tblCungCap.MaNhaCungCap " +
                          "INNER JOIN tblSanPham ON tblCungCap.MaSanPham = tblSanPham.MaSanPham" +
                          " WHERE tblNhaCungCap.TenCongTy LIKE N'%" + searchVal + "%' " +
                          " OR tblSanPham.TenSanPham LIKE N'%" + searchVal + "%'";
            DataTable dtBien = myDataServices.RunQuery(sSql);
            dataGridView1.DataSource = dtBien;
        }

        private void dataGridView2_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridView1.Rows.Count) return;
            txtTenSanPham.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value?.ToString() ?? "";
            txtTenNhaCungCap.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? "";
            txtNgayNhap.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value?.ToString() ?? "";
            txtSoLuong.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value?.ToString() ?? "";
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Excel.Application excelApp = new Excel.Application();
            Excel.Workbook workbook = excelApp.Workbooks.Add(Type.Missing);
            Excel.Worksheet worksheet = (Excel.Worksheet)workbook.ActiveSheet;
            worksheet.Name = "Thống kê Nhập hàng";

            // Tiêu đề
            for (int i = 1; i <= dataGridView1.Columns.Count; i++)
            {
                worksheet.Cells[1, i] = dataGridView1.Columns[i - 1].HeaderText;
            }

            // Dữ liệu
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                {
                    if (dataGridView1.Rows[i].Cells[j].Value != null)
                    {
                        worksheet.Cells[i + 2, j + 1] = dataGridView1.Rows[i].Cells[j].Value.ToString();
                    }
                }
            }

            worksheet.Columns.AutoFit();

            excelApp.Visible = true;
            MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
