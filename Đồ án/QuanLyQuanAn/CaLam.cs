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
    public partial class CaLam : Form
    {
        private lienket myDataServices;
        private DataTable dtca_lam_viec;
        private bool modeNew;
        public CaLam()
        {
            InitializeComponent();
        }

        private void CaLam_Load(object sender, EventArgs e)
        {
            myDataServices = new lienket();
            if (myDataServices.OpenDB() == false) return;
            Display();
            //ẩn các text 
            SetControls(false);

            DateTime RentalDate = DateTime.Now;
            txtGioBatDau.Text = RentalDate.ToString("HH:mm:ss");
            // Tính giờ kết thúc = giờ bắt đầu + 8 giờ
            DateTime GioKetThuc = RentalDate.AddHours(8);

            // Gán giờ kết thúc
            txtGioKetThuc.Text = GioKetThuc.ToString("HH:mm:ss");

            dataGridView1.Columns["MaCaLam"].Visible = false;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Display()
        {
            string sSql = @"select MaCaLam, TenCaLam, GioBatDau, GioKetThuc, MoTa from tblCaLam order by MaCaLam";
            dtca_lam_viec = myDataServices.RunQuery(sSql);
            dataGridView1.DataSource = dtca_lam_viec;
        }

        private void SetControls(bool edit)
        {
            //thiết lập trạng thái các textBox
            txtTenCa.Enabled = edit;
            txtGioBatDau.Enabled = edit;
            txtGioKetThuc.Enabled = edit;
            txtMoTa.Enabled = edit;
            //thiết lập trạng thái các button
            btnNew.Enabled = !edit;
            btnEdit.Enabled = !edit;
            btnDelete.Enabled = !edit;
            btnSave.Enabled = edit;
            btnCancel.Enabled = edit;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            modeNew = true;
            SetControls(true);
            txtTenCa.Clear();
            txtGioBatDau.Clear();
            txtGioKetThuc.Clear();
            txtMoTa.Clear();

            txtTenCa.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            modeNew = false;
            SetControls(true);
            txtTenCa.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetControls(false);
        }
        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            txtTenCa.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtGioBatDau.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtGioKetThuc.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtMoTa.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
        }
        
        private void txtTenCa_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //1. hỏi xác nhận xóa dữ liệu không?
            DialogResult dr;
            dr = MessageBox.Show("Chắc chắn xóa dòng đang chọn không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No) return;

            //2. lấy dòng con trỏ đang chọn trên lưới -> dòng cần xóa
            int r = dataGridView1.CurrentRow.Index;

            //3. xóa dòng r trong dtCustomer
            dtca_lam_viec.Rows[r].Delete();

            //4. cập nhật lại dtCustomer vào bảng Customers
            myDataServices.Update(dtca_lam_viec);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //1. Kiểm tra dữ liệu
            if (txtTenCa.Text.Trim() == "")
            {
                MessageBox.Show("Đề nghị nhập tên ca!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenCa.Focus();
                return;
            }
            if (txtGioBatDau.Text.Trim() == "")
            {
                MessageBox.Show("Đề nghị nhập giờ bắt đầu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtGioBatDau.Focus();
                return;
            }
            if (txtGioKetThuc.Text.Trim() == "")
            {
                MessageBox.Show("Đề nghị nhập giờ kết thúc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtGioKetThuc.Focus();
                return;
            }

            // Kiểm tra thời gian hợp lệ
            TimeSpan gioBatDau, gioKetThuc;
            if (!TimeSpan.TryParse(txtGioBatDau.Text, out gioBatDau) || !TimeSpan.TryParse(txtGioKetThuc.Text, out gioKetThuc))
            {
                MessageBox.Show("Định dạng giờ không hợp lệ! Vui lòng nhập theo định dạng HH:mm:ss", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (modeNew == true)
            {
                // Thêm mới dữ liệu
                // 1. Tạo 1 dòng có cấu trúc như dtUser
                DataRow addRow = dtca_lam_viec.NewRow();
                addRow["TenCaLam"] = txtTenCa.Text;
                addRow["GioBatDau"] = txtGioBatDau.Text;
                addRow["GioKetThuc"] = txtGioKetThuc.Text;
                addRow["MoTa"] = txtMoTa.Text;
                //kiểm tra tên tài khoản đã tồn tại trong CSDL
                string sSql = "SELECT MaCaLam FROM tblCaLam WHERE TenCaLam = N'" + txtTenCa.Text + "'";
                lienket myDataService1 = new lienket();
                DataTable dtSearch = myDataService1.RunQuery(sSql);
                if (dtSearch.Rows.Count > 0)
                {
                    MessageBox.Show("Đã nhập trùng tên tài khoản người dùng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                // 2. Thêm dòng vừa tạo vào dtUser
                dtca_lam_viec.Rows.Add(addRow);

                // 3. Cập nhật dtUser vào bảng dữ liệu Users
                myDataServices.Update(dtca_lam_viec);
            }
            else
            {
                // Sửa dữ liệu
                // 1. Lấy dòng con trỏ đang chọn trên lưới -> dòng cần sửa
                int r = dataGridView1.CurrentRow.Index;
                DataRow editRow = dtca_lam_viec.Rows[r];
                editRow["TenCaLam"] = txtTenCa.Text;
                editRow["GioBatDau"] = txtGioBatDau.Text;
                editRow["GioKetThuc"] = txtGioKetThuc.Text;
                editRow["MoTa"] = txtMoTa.Text;

                // 2. Cập nhật dtUser vào bảng dữ liệu Users
                myDataServices.Update(dtca_lam_viec);
            }

            Display();
            //thiết lập lại trạng thái các điều khiển
            SetControls(false);
        }
    }
}
