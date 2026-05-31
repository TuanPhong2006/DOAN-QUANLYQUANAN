using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
// Xuất Excel
using Excel = Microsoft.Office.Interop.Excel;

namespace QuanLyQuanAn
{
    public partial class ThongKeBanHang : Form
    {
        private lienket myDataServices;
        private DataTable dtThongKe;

        public ThongKeBanHang()
        {
            InitializeComponent();
        }

        private void ThongKeBanHang_Load(object sender, EventArgs e)
        {
            myDataServices = new lienket();
            if (myDataServices.OpenDB() == false) return;

            dateTBatDau.Value = DateTime.Now.AddDays(-30);
            dateTKetThuc.Value = DateTime.Now;

            dataGridView1.ReadOnly = true;

            txtTongTien.ReadOnly = true;
            txtTongSLBan.ReadOnly = true;
            txtSanPhamBanChay.ReadOnly = true;

            DisplayThongKe();
            LoadChart();
            HienTongTien();
            HienTongSoLuongBan();
            HienSanPhamBanChayNhat();
        }

        // ====================== HIỂN THỊ DANH SÁCH ======================
        private void DisplayThongKe()
        {
            string startDate = dateTBatDau.Value.ToString("yyyy-MM-dd");
            string endDate = dateTKetThuc.Value.ToString("yyyy-MM-dd") + " 23:59:59";

            string sSql = $@"SELECT 
                                sp.TenSanPham AS [Tên sản phẩm],
                                SUM(ctd.SoLuong) AS [Số lượng bán],
                                SUM(ctd.ThanhTien * ctd.SoLuong) AS [Tổng tiền]
                            FROM tblSanPham sp
                            INNER JOIN tblChiTietDon ctd ON sp.MaSanPham = ctd.MaSanPham
                            INNER JOIN tblDonHang dh ON ctd.MaDonHang = dh.MaDonHang
                            INNER JOIN tblThanhToan tt ON tt.MaDonHang = dh.MaDonHang
                            WHERE tt.NgayGioThanhToan BETWEEN '{startDate}' AND '{endDate}'
                            GROUP BY sp.TenSanPham
                            ORDER BY SUM(ctd.SoLuong) DESC";

            dtThongKe = myDataServices.RunQuery(sSql);
            dataGridView1.DataSource = dtThongKe;

            // Format cột
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["Tên sản phẩm"].Width = 220;
                dataGridView1.Columns["Số lượng bán"].Width = 130;
                dataGridView1.Columns["Tổng tiền"].Width = 160;
                dataGridView1.Columns["Tổng tiền"].DefaultCellStyle.Format = "N0";
                dataGridView1.Columns["Tổng tiền"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        // ====================== BIỂU ĐỒ ======================
        private void LoadChart()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

            ChartArea chartArea = new ChartArea("PieArea");
            chart1.ChartAreas.Add(chartArea);

            Series series = new Series("Số lượng bán");
            series.ChartType = SeriesChartType.Pie;
            series["PieLabelStyle"] = "Outside";
            series["PieLineColor"] = "Black";
            series["CollectedThreshold"] = "5";
            series["CollectedLabel"] = "Khác";

            if (dtThongKe != null && dtThongKe.Rows.Count > 0)
            {
                foreach (DataRow row in dtThongKe.Rows)
                {
                    string tenSP = row["Tên sản phẩm"].ToString();
                    double soLuong = Convert.ToDouble(row["Số lượng bán"]);
                    series.Points.AddXY(tenSP, soLuong);
                }
            }
            else
            {
                series.Points.AddXY("Không có dữ liệu", 1);
            }

            chart1.Series.Add(series);
            chart1.Refresh();
        }

        // ====================== THỐNG KÊ TỔNG HỢP ======================
        private void HienTongTien()
        {
            string startDate = dateTBatDau.Value.ToString("yyyy-MM-dd");
            string endDate = dateTKetThuc.Value.ToString("yyyy-MM-dd") + " 23:59:59";

            string sql = $@"SELECT SUM(ctd.ThanhTien * ctd.SoLuong) 
                            FROM tblChiTietDon ctd
                            INNER JOIN tblDonHang dh ON ctd.MaDonHang = dh.MaDonHang
                            INNER JOIN tblThanhToan tt ON tt.MaDonHang = dh.MaDonHang
                            WHERE tt.NgayGioThanhToan BETWEEN '{startDate}' AND '{endDate}'";

            DataTable dt = myDataServices.RunQuery(sql);
            decimal tongTien = dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value
                                ? Convert.ToDecimal(dt.Rows[0][0]) : 0;

            txtTongTien.Text = tongTien.ToString("N0") + " đ";
        }

        private void HienTongSoLuongBan()
        {
            string startDate = dateTBatDau.Value.ToString("yyyy-MM-dd");
            string endDate = dateTKetThuc.Value.ToString("yyyy-MM-dd") + " 23:59:59";

            string sql = $@"SELECT SUM(ctd.SoLuong) 
                            FROM tblChiTietDon ctd
                            INNER JOIN tblDonHang dh ON ctd.MaDonHang = dh.MaDonHang
                            INNER JOIN tblThanhToan tt ON tt.MaDonHang = dh.MaDonHang
                            WHERE tt.NgayGioThanhToan BETWEEN '{startDate}' AND '{endDate}'";

            DataTable dt = myDataServices.RunQuery(sql);
            decimal tongSL = dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value
                                ? Convert.ToDecimal(dt.Rows[0][0]) : 0;

            txtTongSLBan.Text = tongSL.ToString("N0");
        }

        private void HienSanPhamBanChayNhat()
        {
            string startDate = dateTBatDau.Value.ToString("yyyy-MM-dd");
            string endDate = dateTKetThuc.Value.ToString("yyyy-MM-dd") + " 23:59:59";

            string sql = $@"SELECT TOP 1 sp.TenSanPham
                            FROM tblSanPham sp
                            INNER JOIN tblChiTietDon ctd ON sp.MaSanPham = ctd.MaSanPham
                            INNER JOIN tblDonHang dh ON ctd.MaDonHang = dh.MaDonHang
                            INNER JOIN tblThanhToan tt ON tt.MaDonHang = dh.MaDonHang
                            WHERE tt.NgayGioThanhToan BETWEEN '{startDate}' AND '{endDate}'
                            GROUP BY sp.TenSanPham
                            ORDER BY SUM(ctd.SoLuong) DESC";

            DataTable dt = myDataServices.RunQuery(sql);
            txtSanPhamBanChay.Text = dt.Rows.Count > 0 ? dt.Rows[0][0].ToString() : "Không có dữ liệu";
        }

        // ====================== NÚT CHỨC NĂNG ======================
        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (dateTKetThuc.Value.Date < dateTBatDau.Value.Date)
            {
                MessageBox.Show("Ngày kết thúc không được nhỏ hơn ngày bắt đầu!",
                                "Lỗi chọn ngày",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                dateTKetThuc.Value = dateTBatDau.Value;
                return;
            }

            // Nếu ngày hợp lệ thì load
            DisplayThongKe();
            LoadChart();
            HienTongTien();
            HienTongSoLuongBan();
            HienSanPhamBanChayNhat();
        }

        private void btnXoaLoc_Click(object sender, EventArgs e)
        {
            dateTBatDau.Value = DateTime.Now.AddDays(-30);
            dateTKetThuc.Value = DateTime.Now;
            DisplayThongKe();
            LoadChart();
            HienTongTien();
            HienTongSoLuongBan();
            HienSanPhamBanChayNhat();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTim.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                DisplayThongKe();
                return;
            }

            string startDate = dateTBatDau.Value.ToString("yyyy-MM-dd");
            string endDate = dateTKetThuc.Value.ToString("yyyy-MM-dd") + " 23:59:59";

            string sSql = $@"SELECT 
                                sp.TenSanPham AS [Tên sản phẩm],
                                SUM(ctd.SoLuong) AS [Số lượng bán],
                                SUM(ctd.ThanhTien * ctd.SoLuong) AS [Tổng tiền]
                            FROM tblSanPham sp
                            INNER JOIN tblChiTietDon ctd ON sp.MaSanPham = ctd.MaSanPham
                            INNER JOIN tblDonHang dh ON ctd.MaDonHang = dh.MaDonHang
                            INNER JOIN tblThanhToan tt ON tt.MaDonHang = dh.MaDonHang
                            WHERE tt.NgayGioThanhToan BETWEEN '{startDate}' AND '{endDate}'
                              AND sp.TenSanPham LIKE N'%{keyword}%'
                            GROUP BY sp.TenSanPham
                            ORDER BY SUM(ctd.SoLuong) DESC";

            dtThongKe = myDataServices.RunQuery(sSql);
            dataGridView1.DataSource = dtThongKe;
            LoadChart();
        }

        // ====================== XUẤT EXCEL ======================
        private void Excel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Excel.Application excelApp = new Excel.Application();
            Excel.Workbook workbook = excelApp.Workbooks.Add(Type.Missing);
            Excel.Worksheet worksheet = (Excel.Worksheet)workbook.ActiveSheet;
            worksheet.Name = "Thống kê bán hàng";

            // Tiêu đề
            for (int i = 1; i <= dataGridView1.Columns.Count; i++)
            {
                worksheet.Cells[1, i] = dataGridView1.Columns[i - 1].HeaderText;
            }

            // Dữ liệu
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                {
                    if (dataGridView1.Rows[i].Cells[j].Value != null)
                    {
                        worksheet.Cells[i + 2, j + 1] = dataGridView1.Rows[i].Cells[j].Value.ToString();
                    }
                }
            }

            excelApp.Visible = true;
            MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void dateTBatDau_ValueChanged(object sender, EventArgs e)
        {
        }

        private void dateTKetThuc_ValueChanged(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}