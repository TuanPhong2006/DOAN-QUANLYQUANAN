using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyQuanAn
{
    public partial class DangNhap : Form
    {
        private lienket myDataServices;
        public static string UserID; // Lưu ID người dùng nếu cần dùng ở form khác

        public DangNhap()
        {
            InitializeComponent();
            //enter là bấm nút login
            this.AcceptButton = btnLogin;
        }

        //btnLogin_Click là even click của btnlogin
        private void btnLogin_Click(object sender, EventArgs e)
        {
            //tạo 1 dối tưởng thuộc class liên kết và gán cho biến mydatasevices
            myDataServices = new lienket();
            //gọi hang opendb của mydata kiểu tra false thì trả về tức là kết nối vs db thất bại là ko mở form 
            if (myDataServices.OpenDB() == false) return;
            //tạo chuỗi use và pass gán vào txt
            //trim là xóa khoảng trắng 
            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim();
            // Truy vấn kiểm tra tài khoản và mật khẩu
            string sSql = $@"
                SELECT MaNhanVien, TenDangNhap, MatKhau, MaQuyen
                FROM tblNhanVien
                WHERE TenDangNhap = N'{username}' AND MatKhau = N'{password}'";
            //kiểm tra xem hàm truy vấn ở trên có đúng tk và pass hay ko
            DataTable dtUser = myDataServices.RunQuery(sSql);
            //nếu dtuser kt có dữ liệu hay ko nếu ko thì thông báo
            //rows là toàn bộ các dữ liệu dòng ngang trên databass 
            //row[0] là đòng ngang đầu tiên
            //Rows.count là đếm số dòng 
            //Rows.Count == 0 la Kiểm tra có dữ liệu hay không
            if (dtUser.Rows.Count == 0)
            {
                MessageBox.Show("Không đúng tên truy nhập/mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //focus là chuyển con trỏ vào lên txtusername
                txtUserName.Focus();
                return;
            }
            //lấy dòng đầy tiên của dtuser gán vào row
            DataRow row = dtUser.Rows[0];
            //lẫy dlieu maquyen và chuyeerm kiểu dữ liệu sang số nguyên rồi gnas vào maQuyen
            int maQuyen = Convert.ToInt32(row["MaQuyen"]);
            //nếu mã quền =1 thì sẽ show ra form admin
            if (maQuyen == 1) // Admin
            {
                MainAdmin adminForm = new MainAdmin();
                adminForm.Show();
            }
            //nếu mã quền =2 thì sẽ show ra form nhan vien
            else if (maQuyen == 2) // Nhân viên
            {
                MainNhanVien nhanVienForm = new MainNhanVien();
                nhanVienForm.Show();
            }
            //hide ẩn bảng dangnhap nhưng vẫn có ghi nhớ
            this.Hide();
        }
        //even khi thoát chương trình 
        private void DangNhap_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có thật sự muốn thoát chương trình?", "Thông Báo", MessageBoxButtons.OKCancel) != DialogResult.OK)
            {
                e.Cancel = true;
            }
        }
        //đóng
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void DangNhap_Load(object sender, EventArgs e)
        {

        }
    }
}