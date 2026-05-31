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
    public partial class MainAdmin : Form
    {
        public MainAdmin()
        {
            InitializeComponent();
        }

        private void MenuAdmin_Load(object sender, EventArgs e)
        {

        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
            DangNhap frmDangNhap = new DangNhap();
            frmDangNhap.Show();
        }

        private void thôngTinNhàCungCấpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (NhaCungCap frmNhaCungCap = new NhaCungCap())
            {
                frmNhaCungCap.ShowDialog();
            }
            //hien lai form đã ẩn
            this.Show();
        }

        private void thêmSửaXóaNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (NhanVien frmNhanVien = new NhanVien())
            {
                frmNhanVien.ShowDialog();
            }
            //hien lai form đã ẩn
            this.Show();

        }

        private void caToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (CaLam frmCaLam = new CaLam())
            {
                frmCaLam.ShowDialog();
            }

            this.Show();
        }

        private void lươngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (Luong frmLuong = new Luong())
            {
                frmLuong.ShowDialog();
            }

            this.Show();
        }

        private void lichLamViecToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (LichLamViec frmLich = new LichLamViec())
            {
                frmLich.ShowDialog();
            }

            this.Show();
        }

        private void thôngTinSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (SanPham frmSanPham = new SanPham())
            {
                frmSanPham.ShowDialog();
            }

            this.Show();
        }

        private void phiếuNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (PhieuNhap frmPhieuNhap = new PhieuNhap())
            {
                frmPhieuNhap.ShowDialog();
            }

            this.Show();
        }

        private void phiếuXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (PhieuXuat frmPhieuXuat = new PhieuXuat())
            {
                frmPhieuXuat.ShowDialog();
            }

            this.Show();
        }

        private void thốngKệNhậpHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (ThongKeNhapHang frmNhapHang = new ThongKeNhapHang())
            {
                frmNhapHang.ShowDialog();
            }

            this.Show();
        }

        private void thốngKêBánHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (ThongKeBanHang frmBanHang = new ThongKeBanHang())
            {
                frmBanHang.ShowDialog();
            }

            this.Show();
        }
    }
}
