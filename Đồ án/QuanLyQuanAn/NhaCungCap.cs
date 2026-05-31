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
    public partial class NhaCungCap : Form
    {
        private lienket myDataServices;
        private DataTable dtNhacc;
        //khai báo biến để kiểm tra đã chọn nút <thêm mới> hay nút <sửa>
        private bool modeNew;
        public NhaCungCap()
        {
            InitializeComponent();
        }

        //đưa dữ liệu lên bảng
        private void Display()
        {
            string sSql = "SELECT * FROM tblNhaCungCap order by MaNhaCungCap";
            dtNhacc = myDataServices.RunQuery(sSql);
            dataGridView1.DataSource = dtNhacc;
            //3. thiết lập trạng thái các điều khiển
            SetControls(false);
        }
        private void NhaCungCap_Load(object sender, EventArgs e)
        {
            myDataServices = new lienket();
            if (myDataServices.OpenDB() == false) return;
            //hiển thị lên bảng
            Display();
        }

        private void SetControls(bool edit)
        {
            //thiết lập trạng thái các textBox
            txtCompanyName.Enabled = edit;
            txtContactName.Enabled = edit;
            txtAddress.Enabled = edit;
            txtPhone.Enabled = edit;
            txtEmail.Enabled = edit;
            txtDescription.Enabled = edit;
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
            txtCompanyName.Clear();
            txtContactName.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtDescription.Clear();

            //chuyển con trỏ về txtFullName
       
            txtCompanyName.Focus();
        }
        
        private void btnSua_Click(object sender, EventArgs e)
        {
            modeNew = false;
            SetControls(true);
            //khi bấm vào btnSua thì hấn sẽ đưa con trỏ leen txtCompanyName
            txtCompanyName.Focus();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            SetControls(false);
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult dr;
            dr = MessageBox.Show("Chắc chắn xóa dòng đang chọn không? Các dữ liệu cung cấp và chi tiết hóa đơn liên quan sẽ bị xóa theo.", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No) return;

            //2. lấy dòng con trỏ đang chọn trên lưới -> dòng cần xóa
            int r = dataGridView1.CurrentRow.Index;

            //3. xóa dòng r trong dtCustomer
            dtNhacc.Rows[r].Delete();

            //4. cập nhật lại dtCustomer vào bảng Customers
            myDataServices.Update(dtNhacc);

            Display();
        }



        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            //1. Kiểm tra dữ liệu
            if (txtCompanyName.Text.Trim() == "")
            {
                MessageBox.Show("Đề nghị nhập tên Công Ty!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCompanyName.Focus();
                return;
            }
            if (txtContactName.Text.Trim() == "")
            {
                MessageBox.Show("Đề nghị nhập tên người liên lạc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtContactName.Focus();
                return;
            }
            if (txtAddress.Text.Trim() == "")
            {
                MessageBox.Show("Đề nghị nhập địa chỉ !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAddress.Focus();
                return;
            }
            if (txtPhone.Text.Trim() == "")
            {
                MessageBox.Show("Đề nghị nhập số điện thoại nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPhone.Focus();
                return;
            }
            if (txtEmail.Text.Trim() == "")
            {
                MessageBox.Show("Đề nghị nhập email nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtEmail.Focus();
                return;
            }
            if (modeNew == true)
            {
                // Thêm mới dữ liệu
                // 1. Tạo 1 dòng có cấu trúc như dtUser
                DataRow addRow = dtNhacc.NewRow();
                addRow["TenCongTY"] = txtCompanyName.Text;
                addRow["NguoiLienLac"] = txtContactName.Text;
                addRow["DiaChi"] = txtAddress.Text;
                addRow["DienThoai"] = txtPhone.Text;
                addRow["Email"] = txtEmail.Text;
                addRow["MoTa"] = txtDescription.Text;
                // Tìm kiếm xem tên sản phẩm đã tồn tại chưa
                string sSql = "SELECT MaNhaCungCap FROM tblNhaCungCap WHERE TenCongTY = N'" + txtCompanyName.Text + "'";
                lienket myDataService1 = new lienket();
                DataTable dtSearch = myDataService1.RunQuery(sSql);
                if (dtSearch.Rows.Count > 0)
                {
                    MessageBox.Show("Đã nhập trùng tên nhà cung cấp !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 2. Thêm dòng vừa tạo vào dtUser
                dtNhacc.Rows.Add(addRow);

                // 3. Cập nhật dtUser vào bảng dữ liệu Users
                myDataServices.Update(dtNhacc);
            }
            else
            {
                // Sửa dữ liệu
                // 1. Lấy dòng con trỏ đang chọn trên lưới -> dòng cần sửa
                int r = dataGridView1.CurrentRow.Index;
                DataRow editRow = dtNhacc.Rows[r];
                editRow["TenCongTY"] = txtCompanyName.Text;
                editRow["NguoiLienLac"] = txtContactName.Text;
                editRow["DiaChi"] = txtAddress.Text;
                editRow["DienThoai"] = txtPhone.Text;
                editRow["Email"] = txtEmail.Text;
                editRow["MoTa"] = txtDescription.Text;
                // 2. Cập nhật dtUser vào bảng dữ liệu Users
                myDataServices.Update(dtNhacc);
            }

            Display();
            //thiết lập lại trạng thái các điều khiển
            SetControls(false);
        }

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            txtCompanyName.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtContactName.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtAddress.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtPhone.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            txtEmail.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
            txtDescription.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
        }
    }
}
