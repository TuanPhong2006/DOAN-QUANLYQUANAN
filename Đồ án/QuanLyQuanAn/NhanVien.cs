using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuanLyQuanAn
{
    public partial class NhanVien : Form
    {
        private lienket myDataServices;
        private DataTable dtUser;
        private bool modeNew; // lưu trạng thái thêm mới hay sửa

        public NhanVien()
        {
            InitializeComponent();
        }
        //sự kiện chạy khi form NhanVien được mở
        private void NhanVien_Load(object sender, EventArgs e)
        {
            //kiểm tra kết nối db
            myDataServices = new lienket();

            if (myDataServices.OpenDB() == false) return;

            //hàm lấy dữ liệu từ database hiển thị lên DataGridView
            Display();
            //tắt nút bấm 
            SetControls(false);
            dataGridView1.Columns["MaNhanVien"].Visible = false;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;

        }
        //ham gọi dữu liệu từ db lên bảng 
        private void Display()
        {
            string sSql = "SELECT * FROM tblNhanVien Order By MaNhanVien";

            dtUser = myDataServices.RunQuery(sSql);

            dataGridView1.DataSource = dtUser;
        }

        private string HienThiQuyen(object maQuyen)
        {
            string value = maQuyen == null ? "" : maQuyen.ToString();
            if (value == "1") return "admin";
            if (value == "2") return "nhan vien";
            return value;
        }

        private string LayMaQuyen()
        {
            string value = txtRole.Text.Trim().ToLower();
            if (value == "admin") return "1";
            if (value == "nhan vien" || value == "nhân viên") return "2";
            return txtRole.Text.Trim();
        }

        private string HienThiTrangThai(object trangThai)
        {
            string value = trangThai == null ? "" : trangThai.ToString();
            if (value == "1") return "online";
            if (value == "2") return "ofline";
            return value;
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "MaQuyen")
            {
                e.Value = HienThiQuyen(e.Value);
                e.FormattingApplied = true;
            }
            else if (dataGridView1.Columns[e.ColumnIndex].Name == "TrangThai")
            {
                e.Value = HienThiTrangThai(e.Value);
                e.FormattingApplied = true;
            }
        }
        //Clear xóa dữ liệu trên txt
        //     modeNew = true; lưu dữ liệu là true khi bấm đang thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            modeNew = true;

            SetControls(true);

            txtFullName.Clear();
            txtUserName.Clear();
            txtPassword.Clear();
            txtRole.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            // bỏ chọn RadioButton
            rbStatus1.Checked = false;
            rbStatus2.Checked = false;

            txtLuongTheoGio.Clear();
            txtNote.Clear();
            //focus là chuyển con trỏ lên txtfullname
            txtFullName.Focus();
        }

        private void SetControls(bool edit)
        {
            txtFullName.Enabled = edit;
            txtUserName.Enabled = edit;
            txtPassword.Enabled = edit;
            txtRole.Enabled = edit;
            txtPhone.Enabled = edit;
            txtEmail.Enabled = edit;
            rbStatus1.Enabled = edit;
            rbStatus2.Enabled = edit;
            txtLuongTheoGio.Enabled = edit;
            txtNote.Enabled = edit;

            btnNew.Enabled = !edit;
            btnEdit.Enabled = !edit;
            btnDelete.Enabled = !edit;

            btnSave.Enabled = edit;
            btnCancel.Enabled = edit;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            modeNew = false;

            SetControls(true);

            txtFullName.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetControls(false);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //DialogResult nút yes no 
            DialogResult dr;

            dr = MessageBox.Show(
                "Chắc chắn xóa dòng đang chọn không?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (dr == DialogResult.No) return;
            // CurrentRow là dòng đang chọn,
            //index là vị trí stt đang chọn
            //gan so thứ tự đang chọn gán vào r
            int r = dataGridView1.CurrentRow.Index;
            //xóa dòng thứ r trong DataTable
            dtUser.Rows[r].Delete();
            //cập nhật lạt datatable
            myDataServices.Update(dtUser);
        }
        //gán dữ liệu từ bảng datta lên các text
        //RowIndex là số thứ tự của dòng đang xảy ra sự kiện
        //Cells là tập hợp các ô trong 1 hàng hộc ví dụ như là của cột tenkhachhang ngắn gọn nó là cột
        //value là giá trí của dữ liệu của 1 ô cell
        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataRowView rowView = dataGridView1.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (rowView == null) return;

            txtFullName.Text = rowView["HoTenNhanVien"].ToString();
            txtUserName.Text = rowView["TenDangNhap"].ToString();
            txtPassword.Text = rowView["MatKhau"].ToString();
            txtRole.Text = HienThiQuyen(rowView["MaQuyen"]);
            txtPhone.Text = rowView["SoDienThoai"].ToString();
            txtEmail.Text = rowView["Email"].ToString();

            if (rowView["TrangThai"].ToString() == "1")
                rbStatus1.Checked = true;
            else
                rbStatus2.Checked = true;

            txtLuongTheoGio.Text = rowView["LuongTheoGio"].ToString();
            txtNote.Text = rowView["MoTa"].ToString();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
        //chỉ xóa khoảng trắng ở đầu và cuối chuỗi.
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtFullName.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Đề nghị nhập tên nhân viên!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                //focus là đưa con trỏ lên txt
                txtFullName.Focus();

                return;
            }

            if (txtUserName.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Đề nghị nhập tên tài khoản!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtUserName.Focus();

                return;
            }

            if (txtPassword.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Đề nghị nhập mật khẩu!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtPassword.Focus();

                return;
            }

            if (txtRole.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Đề nghị nhập quyền!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtRole.Focus();

                return;
            }

            if (txtPhone.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Đề nghị nhập số điện thoại!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtPhone.Focus();

                return;
            }

            if (txtLuongTheoGio.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Đề nghị nhập lương theo giờ!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtLuongTheoGio.Focus();

                return;
            }

            decimal luongTheoGio;
            if (!decimal.TryParse(txtLuongTheoGio.Text.Trim(), out luongTheoGio) || luongTheoGio < 0)
            {
                MessageBox.Show(
                    "Lương theo giờ không hợp lệ!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtLuongTheoGio.Focus();

                return;
            }

            // nếu modeNew = true thì đang ở chế độ thêm mới
            if (modeNew == true)
            {
                //tạo 1 dòng mới newrow
                DataRow addRow = dtUser.NewRow();
                //thêm các dữ liệu vào các text tương ứng vơi dữ liệu db 
                addRow["HoTenNhanVien"] = txtFullName.Text;
                addRow["TenDangNhap"] = txtUserName.Text;
                addRow["MatKhau"] = txtPassword.Text;
                addRow["MaQuyen"] = LayMaQuyen();
                addRow["SoDienThoai"] = txtPhone.Text;
                addRow["Email"] = txtEmail.Text;
                addRow["LuongTheoGio"] = luongTheoGio;
                //trạng thái checked chọn
                if (rbStatus1.Checked == true)
                    addRow["TrangThai"] = 1;
                else
                    addRow["TrangThai"] = 2;

                addRow["MoTa"] = txtNote.Text;
                //kiểm tra tendangnhap có bị trung hay ko 
                string sSql =
                    "SELECT MaNhanVien FROM tblNhanVien WHERE TenDangNhap = N'" +
                    txtUserName.Text + "'";
                //chạy hàm truy vấn để ở trên
                DataTable dtSearch = myDataServices.RunQuery(sSql);
                //nếu hàm chạy mà > 0 thì tức là tên đăng nhập này đã có và sẽ thông báo và trả về addrow
                if (dtSearch.Rows.Count > 0)
                {
                    MessageBox.Show(
                        "Đã nhập trùng tên tài khoản người dùng!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }
                //khi mà gàm chạy kiểm tra xem ko bị trung dữ liệu thì nó sẽ update dữ liệu thêm dòng mới
                dtUser.Rows.Add(addRow);
                //cập nhật lại dtuser khi vừa mới thêm 
                myDataServices.Update(dtUser);
            }
            else
            {
                //đây là sửa 
                int r = dataGridView1.CurrentRow.Index;

                DataRow editRow = dtUser.Rows[r];

                editRow["HoTenNhanVien"] = txtFullName.Text;
                editRow["TenDangNhap"] = txtUserName.Text;
                editRow["MatKhau"] = txtPassword.Text;
                editRow["MaQuyen"] = LayMaQuyen();
                editRow["SoDienThoai"] = txtPhone.Text;
                editRow["Email"] = txtEmail.Text;
                editRow["LuongTheoGio"] = luongTheoGio;

                if (rbStatus1.Checked == true)
                    editRow["TrangThai"] = 1;
                else
                    editRow["TrangThai"] = 2;

                editRow["MoTa"] = txtNote.Text;

                myDataServices.Update(dtUser);
            }

            Display();

            SetControls(false);
        }
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
