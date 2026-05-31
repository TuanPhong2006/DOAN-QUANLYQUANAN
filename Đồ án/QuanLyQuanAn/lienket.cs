using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanAn
{
    internal class lienket
    {
        private static SqlConnection mySqlConnection;
        private SqlDataAdapter myDataAdapter;

        //Tóm lại: OpenDB kết nối c# với SQL Server trước khi đọc/ghi dữ liệu.

        //hàm kết nối với CSDL
        public bool OpenDB()
        {
            //Chuỗi kết nối thông tin để kn vài db 'Máy chủ sql '
            string conStr = "Data Source=DESKTOP-1RQOJIU\\SQLEXPRESS;Initial Catalog=QLQuanAn;Integrated Security=True";
            try
            {
                //Tạo đối tượng kết nối SQL
                mySqlConnection = new SqlConnection(conStr);
                //Mở kết nối 
                mySqlConnection.Open();

                // Tự động kiểm tra và thêm cột LuongTheoGio nếu chưa có
                string alterSql = "IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('tblNhanVien') AND name = 'LuongTheoGio') " +
                                  "ALTER TABLE tblNhanVien ADD LuongTheoGio DECIMAL(18,2) NOT NULL DEFAULT 0;";
                using (SqlCommand cmd = new SqlCommand(alterSql, mySqlConnection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            //bắt lỗi từ sql 
            catch (SqlException ex)
            {
                //Hiện họp thoại báo lỗi
                DisplayError(ex);
                //xóa kết nối, tránh dùng tiếp
                mySqlConnection = null;
                //Báo kết nối thất bại
                return false;
            }
            //báo kết nối thành công
            return true;
        }

        //Tóm lại: RunQuery = cầu nối giữa C# và SQL Server để đọc dữ liệu (SELECT) và trả về dạng bảng DataTable.

        //Hàm truy vấn dữ liệu
        //Hàm public, tên RunQuery, nhận tham số sSql (câu SQL), trả về DataTable
        public DataTable RunQuery(string sSql)
        {
            DataTable myDataTable = new DataTable();
            try
            {
                myDataAdapter = new SqlDataAdapter(sSql, mySqlConnection);
                SqlCommandBuilder mySqlCommandBuilder = new SqlCommandBuilder(myDataAdapter);
                myDataAdapter.Fill(myDataTable);
            }
            catch (SqlException ex)
            {
                DisplayError(ex);
                return null;
            }
            return myDataTable;
        }

        //Tóm lại: DisplayError = báo lỗi thân thiện — ưu tiên text từ bảng Errors, không có thì dùng message SQL gốc.

        //Hiển thị lỗi (tránh gọi RunQuery để không đệ quy lỗi)
        public void DisplayError(SqlException ex)
        {
            MessageBox.Show(
                ex.Message,
                "Lỗi " + ex.Number.ToString(),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        //Tóm lại: Update = lưu những thay đổi trong DataTable xuống SQL Server qua SqlDataAdapter.

        //Hàm nhận bảng dữ liệu cần lưu, không trả về giá trị (void)
        public void Update(DataTable myDataTable)
        {
            try
            {
                //SqlDataAdapter so sánh bảng trong RAM với DB, tự tạo INSERT/UPDATE/DELETE cho dòng thêm/sửa/xóa
                myDataAdapter.Update(myDataTable);
            }
            //bắt lỗi khi ghi
            catch (SqlException ex)
            {
                //hiện hộp thoại lỗi
                DisplayError(ex);
            }
        }

        
    }

}
