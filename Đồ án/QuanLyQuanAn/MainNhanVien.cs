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
    public partial class MainNhanVien : Form
    {
        public MainNhanVien()
        {
            InitializeComponent();
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
            DangNhap frmDangNhap = new DangNhap();
            frmDangNhap.Show();
        }

        private void caLàmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (CaLam frmCaLam = new CaLam())
            {
                frmCaLam.ShowDialog();
            }
            //hien lai form đã ẩn
            this.Show();

        }
        private void xemDanhMụcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (DanhMuc frmDanhMuc = new DanhMuc())
            {
                frmDanhMuc.ShowDialog();
            }
            //hien lai form đã ẩn
            this.Show();

        }

        private void thêmSửaXóaSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (SanPham frmNhanVien = new SanPham())
            {
                frmNhanVien.ShowDialog();
            }
            //hien lai form đã ẩn
            this.Show();
        }

        private void thêmSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (PhieuNhap frmPhieuNhap = new PhieuNhap())
            {
                frmPhieuNhap.ShowDialog();
            }
            //hien lai form đã ẩn
            this.Show();
        }

        private void bánSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (PhieuXuat frmPhieuXuat = new PhieuXuat())
            {
                frmPhieuXuat.ShowDialog();
            }
            //hien lai form đã ẩn
            this.Show();
        }

        private void thốngKêNhậpHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (ThongKeNhapHang frmNhapHang = new ThongKeNhapHang())
            {
                frmNhapHang.ShowDialog();
            }
            //hien lai form đã ẩn
            this.Show();

        }

        private void thốngKêBánHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (ThongKeBanHang frmBanHang = new ThongKeBanHang())
            {
                frmBanHang.ShowDialog();
            }
            //hien lai form đã ẩn
            this.Show();
        }

        private void MainNhanVien_Load(object sender, EventArgs e)
        {

        }

        private void chấmCôngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (LichLamViec frmlichLamViec = new LichLamViec())
            {
                frmlichLamViec.ShowDialog();
            }
            //hien lai form đã ẩn
            this.Show();
        }
    }
}
