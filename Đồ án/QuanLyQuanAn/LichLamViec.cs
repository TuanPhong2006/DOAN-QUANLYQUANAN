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
    public partial class LichLamViec : Form
    {
        private lienket myDataServices;
        private DataTable dtLichLamViec;
        private bool modeNew;

        public LichLamViec()
        {
            InitializeComponent();
        }

        private void LichLamViec_Load(object sender, EventArgs e)
        {
            myDataServices = new lienket();
            if (myDataServices.OpenDB() == false) return;

            // Load ComboBox Nhân viên
            DataTable dtNhanVien = myDataServices.RunQuery("SELECT MaNhanVien, HoTenNhanVien FROM tblNhanVien ORDER BY HoTenNhanVien");
            cboNhanVien.DataSource = dtNhanVien;
            cboNhanVien.DisplayMember = "HoTenNhanVien";
            cboNhanVien.ValueMember = "MaNhanVien";

            // Load ComboBox Ca làm
            DataTable dtCaLam = myDataServices.RunQuery("SELECT MaCaLam, TenCaLam FROM tblCaLam ORDER BY MaCaLam");
            cboCaLam.DataSource = dtCaLam;
            cboCaLam.DisplayMember = "TenCaLam";
            cboCaLam.ValueMember = "MaCaLam";

            txtSoGioLamViec.Text = "8.0";

            Display();
            SetControls(false);

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Display()
        {
            // Lấy toàn bộ danh sách lịch làm việc và hiển thị
            string sSql = @"SELECT l.MaLichLamViec, n.HoTenNhanVien, c.TenCaLam, l.Ngay, l.SoGioLamViec, l.MoTa, l.MaNhanVien, l.MaCaLam 
                            FROM tblLichLamViec l
                            INNER JOIN tblNhanVien n ON l.MaNhanVien = n.MaNhanVien
                            INNER JOIN tblCaLam c ON l.MaCaLam = c.MaCaLam
                            ORDER BY l.Ngay DESC, l.MaLichLamViec DESC";
            
            dtLichLamViec = myDataServices.RunQuery(sSql);
            if (dtLichLamViec == null) return;
            dataGridView1.DataSource = dtLichLamViec;

            // Ẩn các cột ID không cần hiển thị cho người dùng
            if (dataGridView1.Columns["MaLichLamViec"] != null)
                dataGridView1.Columns["MaLichLamViec"].Visible = false;
            if (dataGridView1.Columns["MaNhanVien"] != null)
                dataGridView1.Columns["MaNhanVien"].Visible = false;
            if (dataGridView1.Columns["MaCaLam"] != null)
                dataGridView1.Columns["MaCaLam"].Visible = false;
        }

        private void SetControls(bool edit)
        {
            cboNhanVien.Enabled = edit;
            cboCaLam.Enabled = edit;
            dtpNgay.Enabled = edit;
            txtSoGioLamViec.Enabled = edit;
            txtMoTa.Enabled = edit;

            btnNew.Enabled = !edit;
            btnEdit.Enabled = !edit;
            btnDelete.Enabled = !edit;
            btnSave.Enabled = edit;
            btnCancel.Enabled = edit;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            modeNew = true;
            SetControls(true);
            txtSoGioLamViec.Text = "8.0";
            txtMoTa.Clear();
            cboNhanVien.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            modeNew = false;
            SetControls(true);
            cboNhanVien.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetControls(false);
            if (dataGridView1.CurrentRow != null)
            {
                // Gọi lại sự kiện RowEnter để hồi phục dữ liệu cũ
                DataGridViewCellEventArgs args = new DataGridViewCellEventArgs(0, dataGridView1.CurrentRow.Index);
                dataGridView1_RowEnter(dataGridView1, args);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            DialogResult dr = MessageBox.Show("Chắc chắn xóa lịch làm việc đang chọn?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No) return;

            int r = dataGridView1.CurrentRow.Index;
            
            // Xóa trực tiếp trong CSDL vì dtLichLamViec lấy từ bảng JOIN, SqlDataAdapter không tự update được bảng JOIN.
            int maLich = Convert.ToInt32(dataGridView1.Rows[r].Cells["MaLichLamViec"].Value);
            string deleteSql = "DELETE FROM tblLichLamViec WHERE MaLichLamViec = " + maLich;
            
            // Thực hiện xóa bằng cmd
            System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection("Data Source=DESKTOP-1RQOJIU\\SQLEXPRESS;Initial Catalog=QLQuanAn;Integrated Security=True");
            try
            {
                conn.Open();
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(deleteSql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            Display();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboNhanVien.Focus();
                return;
            }

            if (cboCaLam.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn ca làm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboCaLam.Focus();
                return;
            }

            decimal soGio;
            if (!decimal.TryParse(txtSoGioLamViec.Text.Trim(), out soGio) || soGio <= 0)
            {
                MessageBox.Show("Số giờ làm việc không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSoGioLamViec.Focus();
                return;
            }

            int maNhanVien = Convert.ToInt32(cboNhanVien.SelectedValue);
            int maCaLam = Convert.ToInt32(cboCaLam.SelectedValue);
            string ngay = dtpNgay.Value.ToString("yyyy-MM-dd");
            string moTa = txtMoTa.Text.Trim();

            string query = "";
            if (modeNew)
            {
                query = string.Format("INSERT INTO tblLichLamViec (MaNhanVien, MaCaLam, Ngay, SoGioLamViec, MoTa) VALUES ({0}, {1}, '{2}', {3}, N'{4}')",
                                      maNhanVien, maCaLam, ngay, soGio.ToString().Replace(",", "."), moTa);
            }
            else
            {
                if (dataGridView1.CurrentRow == null) return;
                int r = dataGridView1.CurrentRow.Index;
                int maLich = Convert.ToInt32(dataGridView1.Rows[r].Cells["MaLichLamViec"].Value);

                query = string.Format("UPDATE tblLichLamViec SET MaNhanVien = {0}, MaCaLam = {1}, Ngay = '{2}', SoGioLamViec = {3}, MoTa = N'{4}' WHERE MaLichLamViec = {5}",
                                      maNhanVien, maCaLam, ngay, soGio.ToString().Replace(",", "."), moTa, maLich);
            }

            // Chạy query ghi dữ liệu trực tiếp vì SqlDataAdapter không hỗ trợ tự tạo lệnh cho truy vấn join phức tạp
            System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection("Data Source=DESKTOP-1RQOJIU\\SQLEXPRESS;Initial Catalog=QLQuanAn;Integrated Security=True");
            try
            {
                conn.Open();
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Lưu lịch làm việc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            Display();
            SetControls(false);
        }

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.Rows[e.RowIndex].Cells["MaLichLamViec"].Value == DBNull.Value) return;

            var r = dataGridView1.Rows[e.RowIndex];
            
            if (r.Cells["MaNhanVien"].Value != DBNull.Value)
                cboNhanVien.SelectedValue = r.Cells["MaNhanVien"].Value;
            
            if (r.Cells["MaCaLam"].Value != DBNull.Value)
                cboCaLam.SelectedValue = r.Cells["MaCaLam"].Value;

            if (r.Cells["Ngay"].Value != DBNull.Value)
                dtpNgay.Value = Convert.ToDateTime(r.Cells["Ngay"].Value);

            if (r.Cells["SoGioLamViec"].Value != DBNull.Value)
                txtSoGioLamViec.Text = r.Cells["SoGioLamViec"].Value.ToString();

            if (r.Cells["MoTa"].Value != DBNull.Value)
                txtMoTa.Text = r.Cells["MoTa"].Value.ToString();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
