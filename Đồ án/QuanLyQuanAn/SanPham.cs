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
    public partial class SanPham : Form
    {
        private lienket myDataServices;
        private lienket myDataService1;
        private DataTable dtSanPham;
        private DataTable dtDanhmuc;
        //khai báo biến để kiểm tra đã chọn nút <thêm mới> hay nút <sửa>
        private bool modeNew;
        public SanPham()
        {
            InitializeComponent();
        }

        private void Display()
        {
            string ssql = "select * from tblSanPham";
            dtSanPham = myDataServices.RunQuery(ssql);
            dataGridView1.DataSource = dtSanPham;
            HienThiTenDanhMuc();
            //3. thiết lập trạng thái các điều khiển

        }

        private void HienThiTenDanhMuc()
        {
            if (dtDanhmuc == null) return;

            if (dataGridView1.Columns["MaDanhMuc"] != null)
            {
                dataGridView1.Columns["MaDanhMuc"].Visible = false;
            }

            DataGridViewComboBoxColumn colDanhMuc;
            if (dataGridView1.Columns["TenDanhMuc"] == null)
            {
                colDanhMuc = new DataGridViewComboBoxColumn();
                colDanhMuc.Name = "TenDanhMuc";
                colDanhMuc.HeaderText = "Ten danh muc";
                colDanhMuc.DataPropertyName = "MaDanhMuc";
                colDanhMuc.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                dataGridView1.Columns.Insert(2, colDanhMuc);
            }
            else
            {
                colDanhMuc = (DataGridViewComboBoxColumn)dataGridView1.Columns["TenDanhMuc"];
            }

            colDanhMuc.DataSource = dtDanhmuc;
            colDanhMuc.DisplayMember = "TenDanhMuc";
            colDanhMuc.ValueMember = "MaDanhMuc";
        }

        private void SanPham_Load(object sender, EventArgs e)
        {
            //1. Tạo đối tượng
            myDataServices = new lienket();
            if (myDataServices.OpenDB() == false) return;
            myDataService1 = new lienket();
            if (myDataService1.OpenDB() == false) return;
            //2. Hiển thị dữ liệu trong bảng Customers lên lưới
            Display();

            //chuyển dữ liệu vào cboDanhMuc
            string sSql = "Select * From tblDanhMuc Order By TenDanhMuc";
            dtDanhmuc = myDataService1.RunQuery(sSql);
            cboDanhMuc.DataSource = dtDanhmuc;
            cboDanhMuc.DisplayMember = "TenDanhMuc";
            cboDanhMuc.ValueMember = "MaDanhMuc";
            HienThiTenDanhMuc();
            //3. thiết lập trạng thái các điều khiển
            SetControls(false);
        }

        private void SetControls(bool edit)
        {
            //thiết lập trạng thái các textBox
            txtTenSanPham.Enabled = edit;
            cboDanhMuc.Enabled = edit;
            txtGiaNhap.Enabled = edit;
            txtGiaBan.Enabled = edit;
            txtSoLuong.Enabled = edit;
            txtMoTa.Enabled = edit;
            //thiết lập trạng thái các button
            btnThem.Enabled = !edit;
            btnSua.Enabled = !edit;
            btnXoa.Enabled = !edit;
            btnLuu.Enabled = edit;
            btnHuy.Enabled = edit;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            modeNew = true;
            SetControls(true);
            //xóa trắng các textBox
            txtTenSanPham.Clear();
            txtGiaNhap.Clear();
            txtGiaBan.Clear();
            txtSoLuong.Clear();
            txtMoTa.Clear();

            //chuyển con trỏ về txtFullName
            txtTenSanPham.Focus();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            SetControls(false);
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            modeNew = false;
            SetControls(true);
            txtTenSanPham.Focus();
        }
        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult dr;
            dr = MessageBox.Show("Chắc chắn xóa dòng đang chọn không? Các dữ liệu cung cấp và chi tiết hóa đơn liên quan sẽ bị xóa theo.", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No) return;

            //2. lấy dòng con trỏ đang chọn trên lưới -> dòng cần xóa
            DataRowView rowView = dataGridView1.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null) return;

            //3. xóa dòng r trong dtCustomer
            rowView.Row.Delete();

            //4. cập nhật lại dtCustomer vào bảng Customers
            myDataServices.Update(dtSanPham);

            Display();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            //1. Kiểm tra dữ liệu
            if (txtTenSanPham.Text.Trim() == "")
            {
                MessageBox.Show("Đề nghị nhập tên sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenSanPham.Focus();
                return;
            }
            if (txtGiaNhap.Text.Trim() == "")
            {
                MessageBox.Show("Đề nghị nhập giá nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtGiaNhap.Focus();
                return;
            }
            if (txtGiaBan.Text.Trim() == "")
            {
                MessageBox.Show("Đề nghị nhập giá bán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtGiaBan.Focus();
                return;
            }
            if (txtSoLuong.Text.Trim() == "")
            {
                MessageBox.Show("Đề nghị nhập số lượng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSoLuong.Focus();
                return;
            }

            if (modeNew == true)
            {
                // Thêm mới dữ liệu
                // 1. Tạo 1 dòng có cấu trúc như dtUser
                DataRow addRow = dtSanPham.NewRow();
                addRow["TenSanPham"] = txtTenSanPham.Text;
                addRow["MaDanhMuc"] = cboDanhMuc.SelectedValue;
                addRow["GiaNhap"] = txtGiaNhap.Text;
                addRow["GiaBan"] = txtGiaBan.Text;
                addRow["SoLuong"] = txtSoLuong.Text;
                addRow["MoTa"] = txtMoTa.Text;
                // Tìm kiếm xem tên sản phẩm đã tồn tại chưa
                string sSql = "SELECT MaSanPham FROM tblSanPham WHERE TenSanPham = N'" + txtTenSanPham.Text + "'";
                DataTable dtSearch = myDataService1.RunQuery(sSql);
                if (dtSearch.Rows.Count > 0)
                {
                    MessageBox.Show("Đã nhập trùng tên nhà cung cấp !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 2. Thêm dòng vừa tạo vào dtUser
                dtSanPham.Rows.Add(addRow);

                // 3. Cập nhật dtUser vào bảng dữ liệu Users
                myDataServices.Update(dtSanPham);
            }
            else
            {
                // Sửa dữ liệu
                // 1. Lấy dòng con trỏ đang chọn trên lưới -> dòng cần sửa
                DataRowView rowView = dataGridView1.CurrentRow.DataBoundItem as DataRowView;
                if (rowView == null) return;
                DataRow editRow = rowView.Row;
                editRow["TenSanPham"] = txtTenSanPham.Text;
                editRow["MaDanhMuc"] = cboDanhMuc.SelectedValue;
                editRow["GiaNhap"] = txtGiaNhap.Text;
                editRow["GiaBan"] = txtGiaBan.Text;
                editRow["SoLuong"] = txtSoLuong.Text;
                editRow["MoTa"] = txtMoTa.Text;

                // 2. Cập nhật dtUser vào bảng dữ liệu Users
                myDataServices.Update(dtSanPham);
            }

            Display();
            //thiết lập lại trạng thái các điều khiển
            SetControls(false);
        }

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataRowView rowView = dataGridView1.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (rowView == null) return;

            txtTenSanPham.Text = rowView["TenSanPham"].ToString();
            cboDanhMuc.SelectedValue = rowView["MaDanhMuc"];
            txtGiaNhap.Text = rowView["GiaNhap"].ToString();
            txtGiaBan.Text = rowView["GiaBan"].ToString();
            txtSoLuong.Text = rowView["SoLuong"].ToString();
            txtMoTa.Text = rowView["MoTa"].ToString();
        }
    }
}
