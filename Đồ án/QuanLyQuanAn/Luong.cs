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
    public partial class Luong : Form
    {
        private lienket myDataServices;
        private DataTable dtLuong;
        //khai báo biến để kiểm tra đã chọn nút <thêm mới> hay nút <sửa>
        private bool modeNew;

        public Luong()
        {
            InitializeComponent();
        }
        private void Display()
        {
            // Dùng JOIN để hiển thị tên nhân viên thay vì mã
            string ssql = "SELECT l.MaLuong, l.MaNhanVien, nv.HoTenNhanVien, l.ThangNam, l.LuongCoBan, l.PhuCap, l.Thuong, l.TongLuong, l.MoTa FROM tblBangLuong l INNER JOIN tblNhanVien nv ON l.MaNhanVien = nv.MaNhanVien ORDER BY l.MaLuong";
            dtLuong = myDataServices.RunQuery(ssql);
            if (dtLuong == null) return;
            dataGridView1.DataSource = dtLuong;

            // Ẩn cột MaLuong và MaNhanVien
            if (dataGridView1.Columns["MaLuong"] != null)
                dataGridView1.Columns["MaLuong"].Visible = false;
            if (dataGridView1.Columns["MaNhanVien"] != null)
                dataGridView1.Columns["MaNhanVien"].Visible = false;

            // Đặt tên cột hiển thị thân thiện
            if (dataGridView1.Columns["HoTenNhanVien"] != null)
                dataGridView1.Columns["HoTenNhanVien"].HeaderText = "Nhân viên";
            if (dataGridView1.Columns["ThangNam"] != null)
                dataGridView1.Columns["ThangNam"].HeaderText = "Tháng/Năm";
            if (dataGridView1.Columns["LuongCoBan"] != null)
                dataGridView1.Columns["LuongCoBan"].HeaderText = "Lương cơ bản";
            if (dataGridView1.Columns["PhuCap"] != null)
                dataGridView1.Columns["PhuCap"].HeaderText = "Phụ cấp";
            if (dataGridView1.Columns["Thuong"] != null)
                dataGridView1.Columns["Thuong"].HeaderText = "Thưởng";
            if (dataGridView1.Columns["TongLuong"] != null)
                dataGridView1.Columns["TongLuong"].HeaderText = "Tổng lương";
            if (dataGridView1.Columns["MoTa"] != null)
                dataGridView1.Columns["MoTa"].HeaderText = "Mô tả";

            //thiết lập trạng thái các điều khiển
            SetControls(false);
        }
    
        private void Luong_Load(object sender, EventArgs e)
        {
            myDataServices = new lienket();
            if (myDataServices.OpenDB() == false) return;

            // Load ComboBox Nhân viên
            DataTable dtNhanVien = myDataServices.RunQuery("SELECT MaNhanVien, HoTenNhanVien FROM tblNhanVien ORDER BY HoTenNhanVien");
            cboNhanVien.DataSource = dtNhanVien;
            cboNhanVien.DisplayMember = "HoTenNhanVien";
            cboNhanVien.ValueMember = "MaNhanVien";

            Display();
        }

        private void SetControls(bool edit)
        {
            //thiết lập trạng thái các textBox
            cboNhanVien.Enabled = edit;
            dateTPThang.Enabled = edit;
            txtMoTa.Enabled = edit;
            txtLuongCoBan.Enabled = false; // Lương cơ bản tự tính, không cho sửa tay
            txtPhuCap.Enabled = edit;
            txtThuong.Enabled = edit;
            txtTongLuong.Enabled = false;//txtTongLuong tự tính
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
            txtMoTa.Clear();
            txtLuongCoBan.Text = "0";
            txtPhuCap.Text = "0";
            txtThuong.Text = "0";
            txtTongLuong.Text = "0";

            cboNhanVien.Focus();
            TinhLuongTuDong();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            modeNew = false;
            SetControls(true);
            cboNhanVien.Focus();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            SetControls(false);
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            //1. hỏi xác nhận xóa dữ liệu không?
            DialogResult dr;
            dr = MessageBox.Show("Chắc chắn xóa dòng đang chọn không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No) return;

            //2. lấy dòng con trỏ đang chọn trên lưới -> dòng cần xóa
            int r = dataGridView1.CurrentRow.Index;

            //3. xóa dòng r trong dtCustomer
            dtLuong.Rows[r].Delete();

            //4. cập nhật lại dtCustomer vào bảng Customers
            myDataServices.Update(dtLuong);
        }

        private void TinhLuongTuDong()
        {
            if (cboNhanVien.SelectedValue == null || cboNhanVien.SelectedValue is DataRowView) return;

            try
            {
                int maNhanVien = Convert.ToInt32(cboNhanVien.SelectedValue);
                string thangNam = dateTPThang.Value.ToString("yyyy-MM");

                // Tính tổng giờ làm việc trong tháng từ tblLichLamViec
                string gioSql = string.Format("SELECT ISNULL(SUM(SoGioLamViec), 0) FROM tblLichLamViec WHERE MaNhanVien = {0} AND CONVERT(VARCHAR(7), Ngay, 120) = '{1}'", maNhanVien, thangNam);
                DataTable dtGio = myDataServices.RunQuery(gioSql);
                decimal tongGio = 0;
                if (dtGio != null && dtGio.Rows.Count > 0 && dtGio.Rows[0][0] != DBNull.Value)
                {
                    tongGio = Convert.ToDecimal(dtGio.Rows[0][0]);
                }

                // Lấy lương theo giờ của nhân viên từ tblNhanVien
                string luongSql = "SELECT ISNULL(LuongTheoGio, 0) FROM tblNhanVien WHERE MaNhanVien = " + maNhanVien;
                DataTable dtLuongNV = myDataServices.RunQuery(luongSql);
                decimal luongTheoGio = 0;
                if (dtLuongNV != null && dtLuongNV.Rows.Count > 0 && dtLuongNV.Rows[0][0] != DBNull.Value)
                {
                    luongTheoGio = Convert.ToDecimal(dtLuongNV.Rows[0][0]);
                }

                decimal luongCoBan = tongGio * luongTheoGio;
                txtLuongCoBan.Text = luongCoBan.ToString();

                // Cập nhật lại tổng lương nếu có phụ cấp và thưởng
                decimal phuCap = 0, thuong = 0;
                decimal.TryParse(txtPhuCap.Text, out phuCap);
                decimal.TryParse(txtThuong.Text, out thuong);
                txtTongLuong.Text = (luongCoBan + phuCap + thuong).ToString();
            }
            catch (Exception)
            {
                // Bỏ qua lỗi trong quá trình load ban đầu
            }
        }

        private void UpdateTongLuongDynamic()
        {
            decimal lcb = 0, pc = 0, th = 0;
            decimal.TryParse(txtLuongCoBan.Text, out lcb);
            decimal.TryParse(txtPhuCap.Text, out pc);
            decimal.TryParse(txtThuong.Text, out th);
            txtTongLuong.Text = (lcb + pc + th).ToString();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboNhanVien.Focus();
                return;
            }

            if (txtPhuCap.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập phụ cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPhuCap.Focus();
                return;
            }

            if (txtThuong.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập thưởng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtThuong.Focus();
                return;
            }

            // Tính lương tự động trước khi lưu
            TinhLuongTuDong();

            // Kiểm tra số tiền hợp lệ
            decimal luongCoBan, phuCap, thuong;
            if (!decimal.TryParse(txtLuongCoBan.Text, out luongCoBan) ||
                !decimal.TryParse(txtPhuCap.Text, out phuCap) ||
                !decimal.TryParse(txtThuong.Text, out thuong))
            {
                MessageBox.Show("Số tiền không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Tính tổng lương
            decimal tongLuong = luongCoBan + phuCap + thuong;
            txtTongLuong.Text = tongLuong.ToString();

            // Lấy tháng năm từ DateTimePicker
            string thangNam = dateTPThang.Value.ToString("yyyy-MM");

            // Lấy mã nhân viên
            int maNhanVien = Convert.ToInt32(cboNhanVien.SelectedValue);

            if (modeNew == true)
            {
                //kiểm tra xem đã tồn tại chưa (dùng connection hiện có)
                string sSqlCheck = "SELECT COUNT(*) FROM tblBangLuong WHERE MaNhanVien = " + maNhanVien + " AND ThangNam = '" + thangNam + "'";
                DataTable dtCheck = myDataServices.RunQuery(sSqlCheck);
                if (dtCheck != null && dtCheck.Rows.Count > 0 && Convert.ToInt32(dtCheck.Rows[0][0]) > 0)
                {
                    MessageBox.Show("Đã tồn tại bảng lương cho nhân viên này trong tháng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Reload lại dtLuong để adapter khớp với bảng tblBangLuong
                string ssql = "select * from tblBangLuong order by MaLuong";
                dtLuong = myDataServices.RunQuery(ssql);

                DataRow addRow = dtLuong.NewRow();
                addRow["MaNhanVien"] = maNhanVien;
                addRow["ThangNam"] = thangNam;
                addRow["LuongCoBan"] = luongCoBan;
                addRow["PhuCap"] = phuCap;
                addRow["Thuong"] = thuong;
                addRow["TongLuong"] = tongLuong;
                addRow["MoTa"] = txtMoTa.Text.Trim();

                // Thêm mới bảng lương
                dtLuong.Rows.Add(addRow);

                // Cập nhật CSDL
                myDataServices.Update(dtLuong);
            }
            else
            {
                // Sửa dữ liệu
                int r = dataGridView1.CurrentRow.Index;
                DataRow editRow = dtLuong.Rows[r];
                editRow["MaNhanVien"] = maNhanVien;
                editRow["ThangNam"] = thangNam;
                editRow["LuongCoBan"] = luongCoBan;
                editRow["PhuCap"] = phuCap;
                editRow["Thuong"] = thuong;
                editRow["TongLuong"] = tongLuong;
                editRow["MoTa"] = txtMoTa.Text.Trim();

                // Cập nhật CSDL
                myDataServices.Update(dtLuong);
            }

            // Hiển thị lại dữ liệu
            Display();
            // Thiết lập lại trạng thái các điều khiển
            SetControls(false);
        }

        private void dataGridView2_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            if (row.Cells["MaNhanVien"].Value == null || row.Cells["MaNhanVien"].Value == DBNull.Value) return;

            try
            {
                cboNhanVien.SelectedValue = Convert.ToInt32(row.Cells["MaNhanVien"].Value);

                // ThangNam là CHAR(7) dạng "yyyy-MM", parse an toàn
                string thangNamStr = row.Cells["ThangNam"].Value.ToString().Trim();
                DateTime parsedDate;
                if (DateTime.TryParseExact(thangNamStr, "yyyy-MM", null, System.Globalization.DateTimeStyles.None, out parsedDate))
                {
                    dateTPThang.Value = parsedDate;
                }

                txtLuongCoBan.Text = row.Cells["LuongCoBan"].Value.ToString();
                txtPhuCap.Text = row.Cells["PhuCap"].Value.ToString();
                txtThuong.Text = row.Cells["Thuong"].Value.ToString();
                txtTongLuong.Text = row.Cells["TongLuong"].Value.ToString();
                txtMoTa.Text = row.Cells["MoTa"].Value != null ? row.Cells["MoTa"].Value.ToString() : "";
            }
            catch (Exception)
            {
                // Bỏ qua lỗi khi row chưa load xong
            }
        }

        private void dateTPThang_ValueChanged(object sender, EventArgs e)
        {
            TinhLuongTuDong();
        }

        private void cboNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            TinhLuongTuDong();
        }

        private void txtTongLuong_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtLuongCoBan_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtPhuCap_TextChanged(object sender, EventArgs e)
        {
            UpdateTongLuongDynamic();
        }

        private void txtThuong_TextChanged(object sender, EventArgs e)
        {
            UpdateTongLuongDynamic();
        }

        private void txtMaNhanVien_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtMoTa_TextChanged(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
