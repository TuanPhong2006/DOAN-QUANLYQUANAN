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
    public partial class DanhMuc : Form
    {
        private lienket myDataServices;
        private DataTable dtdanhmuc;
        private bool modeNew;
        public DanhMuc()
        {
            InitializeComponent();
        }

        private void Display()
        {
            string sSql = "SELECT * FROM tblDanhMuc Order By MaDanhMuc";
            dtdanhmuc = myDataServices.RunQuery(sSql);
            dataGridView1.DataSource = dtdanhmuc;
        }

        private void DanhMuc_Load(object sender, EventArgs e)
        {
            myDataServices = new lienket();
            if (myDataServices.OpenDB() == false) return;
            Display();
            //ẩn các text 
            SetControls(false);
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


        }

        private void SetControls(bool edit)
        {
            //thiết lập trạng thái các textBox
            txtCategoryName.Enabled = edit;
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
            txtCategoryName.Clear();
            txtDescription.Clear();

            txtCategoryName.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            modeNew = false;
            SetControls(true);

            txtCategoryName.Focus();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            SetControls(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtCategoryName.Text.Trim() == "")
            {
                MessageBox.Show("Đề nghị nhập tên Danh Mục!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCategoryName.Focus();
                return;
            }

            if (modeNew == true)
            {
                // Thêm mới dữ liệu
                // 1. Tạo 1 dòng có cấu trúc như dtUser
                DataRow addRow = dtdanhmuc.NewRow();
                addRow["TenDanhMuc"] = txtCategoryName.Text;
                addRow["MoTa"] = txtDescription.Text;
                //tìm kiếm tên nhà cung cấp đã tồn tại trong CSDL
                string sSql = "SELECT MaDanhMuc FROM tblDanhMuc WHERE TenDanhMuc = N'" + txtCategoryName.Text.Replace("'", "''") + "'";
                lienket dsKiemTra = new lienket();
                DataTable dtSearch = dsKiemTra.RunQuery(sSql);
                if (dtSearch != null && dtSearch.Rows.Count > 0)
                {
                    MessageBox.Show("Đã nhập trùng tên danh mục !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                // 2. Thêm dòng vừa tạo vào dtUser
                dtdanhmuc.Rows.Add(addRow);

                // 3. Cập nhật dtUser vào bảng dữ liệu Users
                myDataServices.Update(dtdanhmuc);
            }
            else
            {
                // Sửa dữ liệu
                // 1. Lấy dòng con trỏ đang chọn trên lưới -> dòng cần sửa
                int r = dataGridView1.CurrentRow.Index;
                DataRow editRow = dtdanhmuc.Rows[r];
                editRow["TenDanhMuc"] = txtCategoryName.Text;
                editRow["MoTa"] = txtDescription.Text;
                // 2. Cập nhật dtUser vào bảng dữ liệu Users
                myDataServices.Update(dtdanhmuc);
            }
            //hiển thị lại dữ liệu
            Display();
            //thiết lập lại trạng thái các điều khiển
            SetControls(false);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult dr;
            dr = MessageBox.Show("Chắc chắn xóa dòng đang chọn không? Các dữ liệu cung cấp và chi tiết hóa đơn liên quan sẽ bị xóa theo.", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No) return;

            //2. lấy dòng con trỏ đang chọn trên lưới -> dòng cần xóa
            int r = dataGridView1.CurrentRow.Index;

            //3. xóa dòng r trong dtCustomer
            dtdanhmuc.Rows[r].Delete();

            //4. cập nhật lại dtCustomer vào bảng Customers
            myDataServices.Update(dtdanhmuc);

            Display();
        }

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            txtCategoryName.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtDescription.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
        }
    }
}
