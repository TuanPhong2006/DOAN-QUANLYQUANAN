using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanAn
{
    public partial class PhieuNhap : Form
    {
        //khai báo đối tượng lớp DataServices
        private lienket myDataServices;
        //2. tạo ra một cấu trúc bảng để lưu chi tiết phiếu nhập
        private DataTable dtPhieunhap;
        //khai báo đối tượng DataTable để lưu bản sao dữ liệu bảng nhà cung cấp 
        private DataTable dtncc;
        //khai báo đối tượng DataTable để lưu  bản sao dữ liệu bảng sản phẩm 
        private DataTable dtsp;
        public PhieuNhap()
        {
            InitializeComponent();
        }
        private void PhieuNhap_Load(object sender, EventArgs e)
        {
            //1. Tạo đối tượng
            myDataServices = new lienket();
            // nếu chưa kết nối qua bảng đăng nhập thì vẫn mở được 
            if (myDataServices.OpenDB() == false) return;


            //hiển thị form nhà cung cấp 
            DisplayCungCap();

            //hiển thị form sản phẩm
            DisplaySanPham();
            SetControls(false);

        }

        private void DisplayCungCap()
        {
            string ssql = "select * from tblNhaCungCap order by MaNhaCungCap";
            dtncc = myDataServices.RunQuery(ssql);

            dataGridView1.DataSource = dtncc;
        }

        private void DisplaySanPham()
        {
            string sSql = "SELECT MaSanPham, TenSanPham, GiaNhap, MoTa FROM tblSanPham ORDER BY MaSanPham";
            dtsp = myDataServices.RunQuery(sSql);
            dataGridView2.DataSource = dtsp;
        }

        private void SetControls(bool edit)
        {
            //thiết lập trạng thái các textBox
            txtCompanyName.Enabled = false;
            txtContactName.Enabled = false;
            txtAddress.Enabled = false;
            txtPhone.Enabled = false;
            txtEmail.Enabled = false;
            txtImportDate.Enabled = false;

            btnNew.Enabled = !edit;
            btnSave.Enabled = edit;
            btnCancel.Enabled = edit;
            btnAdd.Enabled = edit;
            btnDelete.Enabled = edit;
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridView1.Rows.Count) return;
            txtCompanyName.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? "";
            txtContactName.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value?.ToString() ?? "";
            txtAddress.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value?.ToString() ?? "";
            txtPhone.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value?.ToString() ?? "";
            txtEmail.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value?.ToString() ?? "";
            txtImportDate.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            SetControls(true);
            txtImportDate.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            // Câu lệnh chỉ lấy cấu trúc bảng, có thêm MaSanPham để định danh chính xác
            string sSql = "SELECT TOP 0 tblSanPham.MaSanPham, tblSanPham.TenSanPham, tblCungCap.SoLuong, tblSanPham.GiaNhap, tblCungCap.NgayNhap, tblSanPham.MoTa FROM tblSanPham INNER JOIN tblCungCap ON tblSanPham.MaSanPham = tblCungCap.MaSanPham";
            dtPhieunhap = myDataServices.RunQuery(sSql);
            dataGridView3.DataSource = dtPhieunhap;

            dataGridView3.ReadOnly = false;

            if (dataGridView3.Columns.Count > 0)
            {
                dataGridView3.Columns[0].Visible = false;  // Ẩn MaSanPham
                dataGridView3.Columns[1].ReadOnly = true;   // Tên sản phẩm
                dataGridView3.Columns[2].ReadOnly = false;  // SoLuong → Cho phép sửa
                dataGridView3.Columns[3].ReadOnly = true;   // GiaNhap
                dataGridView3.Columns[4].ReadOnly = true;   // NgayNhap
                dataGridView3.Columns[5].ReadOnly = true;   // MoTa
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dtPhieunhap == null || dtPhieunhap.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm nào trong phiếu nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Lấy mã nhà cung cấp từ dòng chọn trên dataGridView1
                int r = dataGridView1.CurrentRow.Index;
                string IDNCC = dataGridView1.Rows[r].Cells[0].Value.ToString();

                foreach (DataRow row in dtPhieunhap.Rows)
                {
                    // Bỏ qua nếu dòng đó bị xóa tạm thời
                    if (row.RowState == DataRowState.Deleted) continue;

                    string IDSP = row[0].ToString();       // MaSanPham
                    string SoLuong = row[2].ToString();    // SoLuong

                    // Validate số lượng hợp lệ
                    if (!int.TryParse(SoLuong, out int qty) || qty <= 0)
                    {
                        MessageBox.Show("Số lượng của sản phẩm '" + row[1].ToString() + "' phải là số nguyên dương lớn hơn 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Xử lý chuyển đổi ngày tháng an toàn
                    DateTime dtNgayNhap = Convert.ToDateTime(row[4]); // NgayNhap
                    string NgayNhapChuan = dtNgayNhap.ToString("yyyy-MM-dd HH:mm:ss");

                    // 2. Thêm vào bảng tblCungCap
                    string sSql = "INSERT INTO tblCungCap (MaSanPham, MaNhaCungCap, NgayNhap, SoLuong) " +
                                  "VALUES (" + IDSP + ", " + IDNCC + ", '" + NgayNhapChuan + "', " + SoLuong + ")";
                    myDataServices.RunQuery(sSql);

                    // 3. Cập nhật số lượng tồn trong bảng tblSanPham
                    string updateSql = "UPDATE tblSanPham SET SoLuong = SoLuong + " + SoLuong +
                                       " WHERE MaSanPham = " + IDSP;
                    myDataServices.RunQuery(updateSql);
                }

                // Hiển thị thông báo thành công
                MessageBox.Show("Lưu phiếu nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dtPhieunhap = null;
                dataGridView3.DataSource = null;
                SetControls(false);
                
                // Clear info
                txtCompanyName.Clear();
                txtContactName.Clear();
                txtAddress.Clear();
                txtPhone.Clear();
                txtEmail.Clear();
                txtImportDate.Clear();
                
                DisplaySanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu phiếu nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            dtPhieunhap = null;
            dataGridView3.DataSource = null;
            SetControls(false);

            txtCompanyName.Clear();
            txtContactName.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtImportDate.Clear();
        }

        private void btnSearchPhone_Click(object sender, EventArgs e)
        {
            string searchPhone = txtSearchPhone.Text.Trim();
            string ssql = "SELECT * FROM tblNhaCungCap";
            if (!string.IsNullOrEmpty(searchPhone))
            {
                ssql += " WHERE TenCongTy LIKE N'%" + searchPhone + "%' OR CAST(DienThoai AS VARCHAR) LIKE '%" + searchPhone + "%'";
            }
            ssql += " ORDER BY MaNhaCungCap";
            dtncc = myDataServices.RunQuery(ssql);
            dataGridView1.DataSource = dtncc;
        }

        private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            string searchName = txtSearchProduct.Text.Trim();
            string sSql = "SELECT MaSanPham, TenSanPham, GiaNhap, MoTa FROM tblSanPham";
            if (!string.IsNullOrEmpty(searchName))
            {
                sSql += " WHERE TenSanPham LIKE N'%" + searchName + "%'";
            }
            sSql += " ORDER BY MaSanPham";
            dtsp = myDataServices.RunQuery(sSql);
            dataGridView2.DataSource = dtsp;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView3.CurrentRow == null) return;
            DataRowView rowView = dataGridView3.CurrentRow.DataBoundItem as DataRowView;
            if (rowView != null)
            {
                rowView.Row.Delete();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (dtPhieunhap == null)
            {
                MessageBox.Show("Vui lòng bấm 'Tạo mới' trước khi thêm sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dataGridView2.CurrentRow == null) return;
            int r = dataGridView2.CurrentRow.Index;
            string MaSanPham = dataGridView2.Rows[r].Cells[0].Value.ToString();
            string TenSanPham = dataGridView2.Rows[r].Cells[1].Value.ToString();
            string GiaNhapSanPham = dataGridView2.Rows[r].Cells[2].Value.ToString();
            string MoTaSanPham = dataGridView2.Rows[r].Cells[3].Value?.ToString() ?? "";
            
            // Kiểm tra trùng lặp sản phẩm
            foreach (DataRow row in dtPhieunhap.Rows)
            {
                if (row.RowState != DataRowState.Deleted && row[0].ToString() == MaSanPham)
                {
                    MessageBox.Show("Sản phẩm '" + TenSanPham + "' đã được thêm vào phiếu nhập rồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            
            DataRow addRow = dtPhieunhap.NewRow();
            addRow[0] = MaSanPham;
            addRow[1] = TenSanPham;
            addRow[2] = 1;
            addRow[3] = GiaNhapSanPham;
            addRow[4] = DateTime.Now;
            addRow[5] = MoTaSanPham;
            dtPhieunhap.Rows.Add(addRow);
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
