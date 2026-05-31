using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//Them thu vien
using System.Drawing.Printing;

namespace QuanLyQuanAn
{
    public partial class PhieuXuat : Form
    {
        private lienket myDataServices;
        private DataTable dtBan;
        private DataTable dtsp;
        private DataTable dtHoaDon;

        private DateTime hoaDonNgayThanhToan;

        private PrintDocument printDocument = new PrintDocument();

        public PhieuXuat()
        {
            InitializeComponent();
            printDocument.PrintPage += printDocument_PrintPage;
        }
        private void PhieuXuat_Load(object sender, EventArgs e)
        {
            myDataServices = new lienket();
            if (myDataServices.OpenDB() == false) return;

            txtNgay.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            dataGridView1.ReadOnly = true;
            dataGridView2.ReadOnly = true;
            dataGridView3.ReadOnly = false;   // Cho phép sửa số lượng

            DisplayBan();
            DisplaySanPham();
            SetControls(false);

            KhoiTaoDtBan();   
        }

        private void DisplaySanPham()
        {
            //định nghĩa câu lệnh SQL để truy vấn dữ liệu
            string sSql = "select * from tblSanPham where SoLuong > 0 order by MaSanPham";
            dtsp = myDataServices.RunQuery(sSql);
            //hiển thị dữ liệu trong dtUser lên lưới
            dataGridView2.DataSource = dtsp;
        }

        private void DisplayBan()
        {
            //định nghĩa câu lệnh SQL để truy vấn dữ liệu
            string sSql = @"SELECT MaBanAn,SoBan,SucChua,
                    CASE 
                        WHEN TrangThai = 0 THEN N'Trống'
                        WHEN TrangThai = 1 THEN N'Đang phục vụ'
                    END AS TrangThai
                FROM tblBanAn
                ORDER BY MaBanAn";
            dtBan = myDataServices.RunQuery(sSql);
            //hiển thị dữ liệu trong dtUser lên lưới
            dataGridView1.DataSource = dtBan;

        }

        private void SetControls(bool edit)
        {
            //thiết lập trạng thái các textBox
            txtSoBan.Enabled = false;
            txtSucChua.Enabled = false;
            txtTrangThai.Enabled = false;
            txtNgay.Enabled = false;

            btnMoi.Enabled = !edit;
            btnThanhToan.Enabled = edit;
            btnXacNhan.Enabled = edit;
            btnHuy.Enabled = edit;
            btnAdd.Enabled = edit;
            btnDelete.Enabled = edit;
        }

        private void KhoiTaoDtBan()
        {
            dtBan = new DataTable("ChiTietDonHang");

            //typeof là toán tử để lấy thông tin từ class
            //string là 1 chuỗi chữ
            //int là kiểu số
            //decimal là số tiền
            dtBan.Columns.Add("MaSanPham", typeof(int));
            dtBan.Columns.Add("TenSanPham", typeof(string));
            dtBan.Columns.Add("SoLuong", typeof(int));
            dtBan.Columns.Add("GiaTien", typeof(decimal));
            dtBan.Columns.Add("MoTa", typeof(string));

            dataGridView3.DataSource = dtBan;

            // Đặt tiêu đề cột
            //HeaderText là tiêu đề cột
            dataGridView3.Columns["MaSanPham"].HeaderText = "Mã SP";
            dataGridView3.Columns["TenSanPham"].HeaderText = "Tên sản phẩm";
            dataGridView3.Columns["SoLuong"].HeaderText = "Số lượng";
            dataGridView3.Columns["GiaTien"].HeaderText = "Giá tiền";
            dataGridView3.Columns["MoTa"].HeaderText = "Mô tả";

            //Visible thuộc tính của các control dùng để ẩn hiện
            dataGridView3.Columns["MaSanPham"].Visible = false; // Ẩn cột mã
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            dtBan = null;
            dataGridView3.DataSource = null;
            SetControls(false);
            txtSoBan.Clear();
            txtSucChua.Clear();
            txtTrangThai.Clear();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (dtBan == null || dtBan.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có món nào trong đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn bàn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int rBan = dataGridView1.CurrentRow.Index;
                string MaBanAn = dataGridView1.Rows[rBan].Cells[0].Value.ToString();
                string NgayGioDatHang = txtNgay.Text;

                // ================== VALIDATE VÀ KIỂM TRA ĐỦ TỒN KHO ==================
                foreach (DataRow row in dtBan.Rows)
                {
                    if (row.RowState == DataRowState.Deleted) continue;

                    string TenSanPham = row["TenSanPham"].ToString();
                    string SoLuong = row["SoLuong"].ToString();

                    // Validate số lượng
                    if (!int.TryParse(SoLuong, out int qty) || qty <= 0)
                    {
                        MessageBox.Show("Số lượng của sản phẩm '" + TenSanPham + "' phải là số nguyên dương lớn hơn 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int MaSanPham = Convert.ToInt32(row["MaSanPham"]);

                    // Kiểm tra tồn kho
                    DataTable dtStock = myDataServices.RunQuery($"SELECT SoLuong FROM tblSanPham WHERE MaSanPham = {MaSanPham}");
                    if (dtStock != null && dtStock.Rows.Count > 0)
                    {
                        int tonKhoHienTai = Convert.ToInt32(dtStock.Rows[0]["SoLuong"]);
                        
                        // Lấy số lượng trong đơn cũ của bàn này (nếu có)
                        int soLuongDonCu = 0;
                        string selectOldQty = $@"SELECT ctd.SoLuong FROM tblChiTietDon ctd 
                                               INNER JOIN tblDonHang dh ON dh.MaDonHang = ctd.MaDonHang 
                                               WHERE dh.MaBanAn = {MaBanAn} AND dh.TrangThai = 0 AND ctd.MaSanPham = {MaSanPham}";
                        DataTable dtOldQty = myDataServices.RunQuery(selectOldQty);
                        if (dtOldQty != null && dtOldQty.Rows.Count > 0)
                        {
                            soLuongDonCu = Convert.ToInt32(dtOldQty.Rows[0]["SoLuong"]);
                        }

                        if (tonKhoHienTai + soLuongDonCu < qty)
                        {
                            MessageBox.Show($"Sản phẩm '{TenSanPham}' không đủ hàng trong kho! (Còn lại: {tonKhoHienTai}, Cần thêm: {qty - soLuongDonCu} món)", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                // ================== HOÀN LẠI TỒN KHO ĐƠN CŨ TRƯỚC KHI XÓA ==================
                string selectOldDetails = @"SELECT MaSanPham, SoLuong FROM tblChiTietDon 
                                           WHERE MaDonHang IN (SELECT MaDonHang FROM tblDonHang WHERE MaBanAn = " + MaBanAn + " AND TrangThai = 0)";
                DataTable dtOldDetails = myDataServices.RunQuery(selectOldDetails);
                if (dtOldDetails != null)
                {
                    foreach (DataRow oldRow in dtOldDetails.Rows)
                    {
                        string oldSP = oldRow["MaSanPham"].ToString();
                        string oldQty = oldRow["SoLuong"].ToString();
                        string restoreSql = $"UPDATE tblSanPham SET SoLuong = SoLuong + {oldQty} WHERE MaSanPham = {oldSP}";
                        myDataServices.RunQuery(restoreSql);
                    }
                }

                // ================== XÓA ĐƠN CŨ CHƯA THANH TOÁN ==================
                myDataServices.RunQuery("DELETE FROM tblChiTietDon WHERE MaDonHang IN (SELECT MaDonHang FROM tblDonHang WHERE MaBanAn = " + MaBanAn + " AND TrangThai = 0)");
                myDataServices.RunQuery("DELETE FROM tblDonHang WHERE MaBanAn = " + MaBanAn + " AND TrangThai = 0");

                // ================== TÍNH TỔNG TIỀN & TRỪ TỒN KHO ==================
                decimal TongTien = 0;
                foreach (DataRow row in dtBan.Rows)
                {
                    if (row.RowState == DataRowState.Deleted) continue;

                    int MaSanPham = Convert.ToInt32(row["MaSanPham"]);
                    int SoLuongBan = Convert.ToInt32(row["SoLuong"]);
                    decimal GiaTien = Convert.ToDecimal(row["GiaTien"]);

                    decimal ThanhTien = GiaTien * SoLuongBan;
                    TongTien += ThanhTien;

                    // Trừ tồn kho thực tế
                    string updateTonKho = $"UPDATE tblSanPham SET SoLuong = SoLuong - {SoLuongBan} WHERE MaSanPham = {MaSanPham}";
                    myDataServices.RunQuery(updateTonKho);
                }

                // ================== THÊM ĐƠN HÀNG MỚI ==================
                string insertDon = @"INSERT INTO tblDonHang (MaBanAn, NgayGioDatHang, TongTien, TrangThai) 
                             VALUES (" + MaBanAn + ", '" + NgayGioDatHang + "', " + TongTien + ", 0)";
                myDataServices.RunQuery(insertDon);

                // Lấy MaDonHang vừa tạo
                DataTable dtID = myDataServices.RunQuery("SELECT TOP 1 MaDonHang FROM tblDonHang WHERE MaBanAn = " + MaBanAn + " ORDER BY MaDonHang DESC");

                if (dtID.Rows.Count == 0)
                {
                    MessageBox.Show("Lỗi khi lấy mã đơn hàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string MaDonHang = dtID.Rows[0]["MaDonHang"].ToString();

                // ================== THÊM CHI TIẾT ĐƠN ==================
                foreach (DataRow row in dtBan.Rows)
                {
                    if (row.RowState == DataRowState.Deleted) continue;

                    decimal giaTien = Convert.ToDecimal(row["GiaTien"]);
                    int soLuong = Convert.ToInt32(row["SoLuong"]);
                    decimal thanhTien = giaTien * soLuong;

                    string insertCT = @"INSERT INTO tblChiTietDon (MaDonHang, MaSanPham, SoLuong, ThanhTien, MoTa)
                                VALUES (" + MaDonHang + ", " + row["MaSanPham"] + ", "
                                        + soLuong + ", " + thanhTien
                                        + ", N'" + row["MoTa"].ToString().Replace("'", "''") + "')";
                    myDataServices.RunQuery(insertCT);
                }

                // ================== CẬP NHẬT TRẠNG THÁI BÀN ==================
                myDataServices.RunQuery("UPDATE tblBanAn SET TrangThai = 1 WHERE MaBanAn = " + MaBanAn);

                MessageBox.Show("Xác nhận đơn hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset form
                dtBan.Rows.Clear();
                dataGridView3.DataSource = null;
                SetControls(false);
                DisplayBan();
                DisplaySanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn bàn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int r = dataGridView1.CurrentRow.Index;
            string IdBan = dataGridView1.Rows[r].Cells["MaBanAn"].Value.ToString();

            // Kiểm tra có đơn chưa thanh toán không
            string checkSql = @"SELECT dh.MaDonHang, dh.TongTien, ba.SoBan 
                        FROM tblDonHang dh 
                        INNER JOIN tblBanAn ba ON dh.MaBanAn = ba.MaBanAn
                        WHERE dh.MaBanAn = " + IdBan + " AND dh.TrangThai = 0";

            DataTable dtCheck = myDataServices.RunQuery(checkSql);

            if (dtCheck.Rows.Count == 0)
            {
                MessageBox.Show("Bàn này chưa có đơn hoặc đã thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string MaDonHang = dtCheck.Rows[0]["MaDonHang"].ToString();
            decimal TongTien = Convert.ToDecimal(dtCheck.Rows[0]["TongTien"]);
            string SoBan = dtCheck.Rows[0]["SoBan"].ToString();

            DialogResult dr = MessageBox.Show(
                $"Thanh toán bàn {SoBan}\nTổng tiền: {TongTien:N0} VNĐ\n\nBạn có chắc chắn muốn thanh toán?",
                "Xác nhận thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.No) return;

            try
            {
                // ====================== 1. CHUẨN BỊ DỮ LIỆU HÓA ĐƠN ======================
                LayDuLieuHoaDon(MaDonHang, SoBan, TongTien);

                // ====================== 2. HIỂN THỊ XEM TRƯỚC HÓA ĐƠN ======================
                PrintPreviewDialog preview = new PrintPreviewDialog();
                preview.Document = printDocument;
                preview.WindowState = FormWindowState.Maximized;
                preview.Text = "Xem trước hóa đơn - Bàn " + SoBan;
                preview.ShowDialog();

                // ====================== 3. HỎI CÓ MUỐN IN THẬT KHÔNG ======================
                if (MessageBox.Show("Bạn có muốn in hóa đơn này không?",
                                    "In hóa đơn",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    printDocument.Print();
                }

                // ====================== 4. CẬP NHẬT CSDL SAU KHI XỬ LÝ HÓA ĐƠN ======================
                string sqlDonHang = @"UPDATE tblDonHang SET TrangThai = 1 WHERE MaDonHang = " + MaDonHang;
                myDataServices.RunQuery(sqlDonHang);

                string sqlThanhToan = $@"
            INSERT INTO tblThanhToan (MaDonHang, NgayGioThanhToan, SoTien)
            VALUES ({MaDonHang}, GETDATE(), {TongTien})";
                myDataServices.RunQuery(sqlThanhToan);

                string sqlBan = @"UPDATE tblBanAn SET TrangThai = 0 WHERE MaBanAn = " + IdBan;
                myDataServices.RunQuery(sqlBan);

                MessageBox.Show("Thanh toán thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh giao diện
                dataGridView3.DataSource = null;
                DisplayBan();
                DisplaySanPham();
                KhoiTaoDtBan();
                SetControls(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn bàn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int r = dataGridView1.CurrentRow.Index;
            string IdBan = dataGridView1.Rows[r].Cells[0].Value.ToString();

            SetControls(true);

            // Load đơn cũ nếu có (bao gồm đơn giá GiaTien để tránh bị trống khi hiển thị)
            string sSql = @"SELECT 
                        sp.MaSanPham,
                        sp.TenSanPham,
                        ctd.SoLuong,
                        sp.GiaBan AS GiaTien,
                        ctd.MoTa
                    FROM tblChiTietDon ctd
                    INNER JOIN tblSanPham sp ON ctd.MaSanPham = sp.MaSanPham
                    INNER JOIN tblDonHang dh ON dh.MaDonHang = ctd.MaDonHang
                    WHERE dh.MaBanAn = " + IdBan + " AND dh.TrangThai = 0";

            DataTable dtOld = myDataServices.RunQuery(sSql);

            // Khởi tạo cấu trúc bảng dtBan chuẩn
            dtBan = new DataTable("ChiTietDonHang");
            dtBan.Columns.Add("MaSanPham", typeof(int));
            dtBan.Columns.Add("TenSanPham", typeof(string));
            dtBan.Columns.Add("SoLuong", typeof(int));
            dtBan.Columns.Add("GiaTien", typeof(decimal));
            dtBan.Columns.Add("MoTa", typeof(string));

            // Đổ dữ liệu cũ vào dtBan (nếu có)
            if (dtOld != null && dtOld.Rows.Count > 0)
            {
                foreach (DataRow oldRow in dtOld.Rows)
                {
                    DataRow newRow = dtBan.NewRow();
                    newRow["MaSanPham"] = oldRow["MaSanPham"];
                    newRow["TenSanPham"] = oldRow["TenSanPham"];
                    newRow["SoLuong"] = oldRow["SoLuong"];
                    newRow["GiaTien"] = oldRow["GiaTien"];
                    newRow["MoTa"] = oldRow["MoTa"];
                    dtBan.Rows.Add(newRow);
                }
            }

            dataGridView3.DataSource = dtBan;

            // Thiết lập hiển thị cho các cột
            if (dataGridView3.Columns.Count > 0)
            {
                dataGridView3.Columns["MaSanPham"].HeaderText = "Mã SP";
                dataGridView3.Columns["TenSanPham"].HeaderText = "Tên sản phẩm";
                dataGridView3.Columns["SoLuong"].HeaderText = "Số lượng";
                dataGridView3.Columns["GiaTien"].HeaderText = "Giá tiền";
                dataGridView3.Columns["MoTa"].HeaderText = "Mô tả";
                dataGridView3.Columns["MaSanPham"].Visible = false;
            }
        }

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            txtSoBan.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? "";
            txtSucChua.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value?.ToString() ?? "";
            txtTrangThai.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value?.ToString() ?? "";
        }

        private void dataGridView3_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            // Để trống để tránh ghi đè thông tin bàn khi chọn dòng chi tiết đơn hàng
        }


        //chua test
        private void btnAdd_Click(object sender, EventArgs e)
        {

            if (dataGridView2.CurrentRow == null) return;
            int r = dataGridView2.CurrentRow.Index;

            string MaSanPhamStr = dataGridView2.Rows[r].Cells["MaSanPham"].Value?.ToString() ?? "0";
            string TenSanPham = dataGridView2.Rows[r].Cells["TenSanPham"].Value?.ToString() ?? "";
            string GiaBanStr = dataGridView2.Rows[r].Cells["GiaBan"].Value?.ToString() ?? "0";
            string MoTa = dataGridView2.Rows[r].Cells["MoTa"].Value?.ToString() ?? "";

            // Kiểm tra trùng lặp sản phẩm
            foreach (DataRow row in dtBan.Rows)
            {
                if (row.RowState != DataRowState.Deleted && row["MaSanPham"].ToString() == MaSanPhamStr)
                {
                    MessageBox.Show("Sản phẩm '" + TenSanPham + "' đã được thêm vào đơn hàng rồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            DataRow addRow = dtBan.NewRow();
            //kdl.parse là chuyển dữ liệu
            addRow["MaSanPham"] = int.Parse(MaSanPhamStr);
            addRow["TenSanPham"] = TenSanPham;
            addRow["SoLuong"] = 1;
            addRow["GiaTien"] = decimal.Parse(GiaBanStr);
            addRow["MoTa"] = MoTa;

            dtBan.Rows.Add(addRow);
        }

        private void btnTimBan_Click(object sender, EventArgs e)
        {

            string keyword = txtTimBan.Text.Trim();

            string sSql = $@"SELECT 
                        MaBanAn AS [Mã Bàn],
                        SoBan AS [Số Bàn],
                        SucChua AS [Sức Chứa],
                        CASE 
                            WHEN TrangThai = 0 THEN N'Trống' 
                            ELSE N'Đang phục vụ' 
                        END AS [Trạng Thái]
                    FROM tblBanAn 
                    WHERE SoBan LIKE N'%{keyword}%' 
                    ORDER BY MaBanAn";

            dataGridView1.DataSource = myDataServices.RunQuery(sSql);
        }

        private void BanTrong_Click(object sender, EventArgs e)
        {
            string sSql = @"SELECT 
                        MaBanAn AS [Mã Bàn],
                        SoBan AS [Số Bàn],
                        SucChua AS [Sức Chứa],
                        CASE 
                            WHEN TrangThai = 0 THEN N'Trống' 
                            ELSE N'Đang phục vụ' 
                        END AS [Trạng Thái]
                    FROM tblBanAn 
                    WHERE TrangThai = 0 
                    ORDER BY MaBanAn";

            dataGridView1.DataSource = myDataServices.RunQuery(sSql);
        }

        private void HienThiALL_Click(object sender, EventArgs e)
        {
            DisplayBan();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView3.CurrentRow == null) return;
            DataRowView rowView = dataGridView3.CurrentRow.DataBoundItem as DataRowView;
            if (rowView != null)
            {
                rowView.Row.Delete();
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string keyword = txtTimSanPham.Text.Trim();
            string sSql = "SELECT * FROM tblSanPham";
            if (!string.IsNullOrEmpty(keyword))
            {
                sSql += " WHERE TenSanPham LIKE N'%" + keyword + "%'";
            }
            sSql += " ORDER BY MaSanPham";
            dtsp = myDataServices.RunQuery(sSql);
            dataGridView2.DataSource = dtsp;
        }

        private void LayDuLieuHoaDon(string maDonHang, string soBan, decimal tongTien)
        {
            hoaDonMaDonHang = maDonHang;
            hoaDonSoBan = soBan;
            hoaDonTongTien = tongTien;
            hoaDonNgayThanhToan = DateTime.Now;

            string sSql = @"SELECT 
                                sp.TenSanPham,
                                ctd.SoLuong,
                                CASE 
                                    WHEN ctd.SoLuong = 0 THEN 0 
                                    ELSE ctd.ThanhTien / ctd.SoLuong 
                                END AS DonGia,
                                ctd.ThanhTien
                            FROM tblChiTietDon ctd
                            INNER JOIN tblSanPham sp ON ctd.MaSanPham = sp.MaSanPham
                            WHERE ctd.MaDonHang = " + maDonHang + @"
                            ORDER BY sp.TenSanPham";
            //chạy lệnh sql và lưu vào dtHoaDon
            dtHoaDon = myDataServices.RunQuery(sSql);
        }

        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font fontTitle = new Font("Arial", 16, FontStyle.Bold);
            Font fontHeader = new Font("Arial", 10, FontStyle.Bold);
            Font fontNormal = new Font("Arial", 10);
            Font fontSmall = new Font("Arial", 9);
            Brush brush = Brushes.Black;

            int x = 50;
            int y = 40;
            int lineHeight = 25;

            e.Graphics.DrawString("HOA DON THANH TOAN", fontTitle, brush, x + 170, y);
            y += 40;
            e.Graphics.DrawString("Ma don hang: " + hoaDonMaDonHang, fontNormal, brush, x, y);
            y += lineHeight;
            e.Graphics.DrawString("Ban: " + hoaDonSoBan, fontNormal, brush, x, y);
            y += lineHeight;
            e.Graphics.DrawString("Ngay thanh toan: " + hoaDonNgayThanhToan.ToString("dd/MM/yyyy HH:mm:ss"), fontNormal, brush, x, y);
            y += 35;

            e.Graphics.DrawLine(Pens.Black, x, y, x + 700, y);
            y += 8;
            e.Graphics.DrawString("San pham", fontHeader, brush, x, y);
            e.Graphics.DrawString("SL", fontHeader, brush, x + 330, y);
            e.Graphics.DrawString("Don gia", fontHeader, brush, x + 400, y);
            e.Graphics.DrawString("Thanh tien", fontHeader, brush, x + 550, y);
            y += lineHeight;
            e.Graphics.DrawLine(Pens.Black, x, y, x + 700, y);
            y += 8;

            if (dtHoaDon != null)
            {
                foreach (DataRow row in dtHoaDon.Rows)
                {
                    string tenSanPham = row["TenSanPham"].ToString();
                    string soLuong = row["SoLuong"].ToString();
                    decimal donGia = Convert.ToDecimal(row["DonGia"]);
                    decimal thanhTien = Convert.ToDecimal(row["ThanhTien"]);

                    e.Graphics.DrawString(tenSanPham, fontSmall, brush, x, y);
                    e.Graphics.DrawString(soLuong, fontSmall, brush, x + 330, y);
                    e.Graphics.DrawString(donGia.ToString("N0"), fontSmall, brush, x + 400, y);
                    e.Graphics.DrawString(thanhTien.ToString("N0"), fontSmall, brush, x + 550, y);
                    y += lineHeight;
                }
            }

            y += 10;
            e.Graphics.DrawLine(Pens.Black, x, y, x + 700, y);
            y += 15;
            e.Graphics.DrawString("Tong tien: " + hoaDonTongTien.ToString("N0") + " VND", fontHeader, brush, x + 430, y);
            y += 40;
            e.Graphics.DrawString("Cam on quy khach!", fontNormal, brush, x + 260, y);
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void dataGridView4_RowEnter(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_RowEnter(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView3_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
