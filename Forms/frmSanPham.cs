using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Imaging;

namespace QuanLyBanHang.Forms
{
    public partial class frmSanPham : Form
    {
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không?
        int id;
        string imagesFolder = Path.Combine(Application.StartupPath, "Images");
        public frmSanPham()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            cboHangSanXuat.Enabled = giaTri;
            cboLoaiSanPham.Enabled = giaTri;
            txtTenSanPham.Enabled = giaTri;
            numSoLuong.Enabled = giaTri;
            numDonGia.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;
            picHinhAnh.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnDoiAnh.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }
        public void LayLoaiSanPhamVaoComboBox()
        {
            cboLoaiSanPham.DataSource = context.LoaiSanPham.ToList();
            cboLoaiSanPham.ValueMember = "ID";
            cboLoaiSanPham.DisplayMember = "TenLoai";
        }
        public void LayHangSanXuatVaoComboBox()
        {
            cboHangSanXuat.DataSource = context.HangSanXuat.ToList();
            cboHangSanXuat.ValueMember = "ID";
            cboHangSanXuat.DisplayMember = "TenHangSanXuat";
        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LayLoaiSanPhamVaoComboBox();
            LayHangSanXuatVaoComboBox();
            dataGridView.AutoGenerateColumns = false;
            List<DanhSachSanPham> sp = new List<DanhSachSanPham>();
            sp = context.SanPham.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                LoaiSanPhamID = r.LoaiSanPhamID,
                TenLoai = r.LoaiSanPham.TenLoai,
                HangSanXuatID = r.HangSanXuatID,
                TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                TenSanPham = r.TenSanPham,
                SoLuong = r.SoLuong,
                DonGia = r.DonGia,
                HinhAnh = r.HinhAnh
            }).ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = sp;
            cboLoaiSanPham.DataBindings.Clear();
            cboLoaiSanPham.DataBindings.Add("SelectedValue", bindingSource, "LoaiSanPhamID", false, DataSourceUpdateMode.Never);

            cboHangSanXuat.DataBindings.Clear();
            cboHangSanXuat.DataBindings.Add("SelectedValue", bindingSource, "HangSanXuatID", false, DataSourceUpdateMode.Never);

            txtTenSanPham.DataBindings.Clear();
            txtTenSanPham.DataBindings.Add("Text", bindingSource, "TenSanPham", false, DataSourceUpdateMode.Never);

            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);

            numSoLuong.DataBindings.Clear();
            numSoLuong.DataBindings.Add("Value", bindingSource, "SoLuong", false, DataSourceUpdateMode.Never);

            numDonGia.Maximum = 1000000000;
            numDonGia.DataBindings.Clear();
            numDonGia.DataBindings.Add("Value", bindingSource, "DonGia", false, DataSourceUpdateMode.Never);

            picHinhAnh.DataBindings.Clear();
            Binding hinhAnh = new Binding("ImageLocation", bindingSource, "HinhAnh");
            hinhAnh.Format += (s, e) =>
            {
                if (e.Value != null)
                {
                    string fullPath = Path.Combine(imagesFolder, e.Value.ToString());
                    e.Value = File.Exists(fullPath) ? fullPath : Path.Combine(imagesFolder, "default.png");
                }
                else
                {
                    e.Value = Path.Combine(imagesFolder, "default.png");
                    // or: e.Value = null; // to clear the image
                }
            };
            picHinhAnh.DataBindings.Add(hinhAnh);
            dataGridView.DataSource = bindingSource;

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cboLoaiSanPham.Text = "";
            cboHangSanXuat.Text = "";
            txtTenSanPham.Clear();
            txtMoTa.Clear();
            numSoLuong.Value = 0;
            numDonGia.Value = 0;
            if (picHinhAnh.Image != null)
            {
                picHinhAnh.Image.Dispose();
                picHinhAnh.Image = null;
            }
            selectedImagePath = null;
        }

        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //if (dataGridView.Columns[e.ColumnIndex].Name == "HinhAnh")
            //{
            //    Image image = Image.FromFile(Path.Combine(imagesFolder, e.Value.ToString()));
            //    image = new Bitmap(image, 24, 24);
            //    e.Value = image;
            //}

            if (dataGridView.Columns[e.ColumnIndex].Name == "HinhAnh" && e.Value != null)
            {
                string fileName = e.Value.ToString();
                string fullPath = Path.Combine(imagesFolder, fileName);

                // Kiểm tra file có tồn tại không
                if (File.Exists(fullPath))
                {
                    try
                    {
                        Image image = Image.FromFile(fullPath);
                        image = new Bitmap(image, 24, 24); // Resize về 24x24
                        e.Value = image;
                    }
                    catch (Exception ex)
                    {
                        // Nếu có lỗi khi đọc file, để trống hoặc dùng ảnh mặc định
                        e.Value = null;
                    }
                }
                else
                {
                    // File không tồn tại - để trống
                    e.Value = null;
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboLoaiSanPham.Text))
                MessageBox.Show("Vui lòng chọn loại sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cboHangSanXuat.Text))
                MessageBox.Show("Vui lòng chọn hãng sản xuất.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(txtTenSanPham.Text))
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numSoLuong.Value <= 0)
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numDonGia.Value <= 0)
                MessageBox.Show("Đơn giá sản phẩm phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (xuLyThem)
                {
                    SanPham sp = new SanPham();
                    sp.LoaiSanPhamID = Convert.ToInt32(cboLoaiSanPham.SelectedValue);
                    sp.HangSanXuatID = Convert.ToInt32(cboHangSanXuat.SelectedValue);
                    sp.TenSanPham = txtTenSanPham.Text.Trim();
                    sp.DonGia = Convert.ToInt32(numDonGia.Value);
                    sp.SoLuong = Convert.ToInt32(numSoLuong.Value);
                    sp.MoTa = txtMoTa.Text.Trim();
                    sp.HinhAnh = SaveImageToFolder();
                    context.SanPham.Add(sp);


                    context.SaveChanges();
                }
                else
                {
                    SanPham sp = context.SanPham.Find(id);
                    if (sp != null)
                    {
                        sp.LoaiSanPhamID = Convert.ToInt32(cboLoaiSanPham.SelectedValue);
                        sp.HangSanXuatID = Convert.ToInt32(cboHangSanXuat.SelectedValue);
                        sp.TenSanPham = txtTenSanPham.Text.Trim();
                        sp.DonGia = Convert.ToInt32(numDonGia.Value);
                        sp.SoLuong = Convert.ToInt32(numSoLuong.Value);
                        sp.MoTa = txtMoTa.Text.Trim();
                        string newImage = SaveImageToFolder();
                        if (!string.IsNullOrEmpty(newImage))
                        {
                            // Xóa ảnh cũ nếu có
                            if (!string.IsNullOrEmpty(sp.HinhAnh) && sp.HinhAnh != "default.png")
                            {
                                string oldImagePath = Path.Combine(imagesFolder, sp.HinhAnh);
                                if (File.Exists(oldImagePath))
                                {
                                    try
                                    {
                                        File.Delete(oldImagePath);
                                    }
                                    catch { }
                                }
                            }
                            sp.HinhAnh = newImage;
                        }
                        context.SanPham.Update(sp);
                        context.SaveChanges();
                    }
                }
                frmSanPham_Load(sender, e);
            }
        }
        // Biến toàn cục
        private string selectedImagePath = null;

        // Sự kiện khi click vào PictureBox để chọn hình
        private void picHinhAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                ofd.Title = "Chọn hình ảnh sản phẩm";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = ofd.FileName;
                    picHinhAnh.Image = Image.FromFile(selectedImagePath);
                    picHinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }

        // Hàm lưu hình vào thư mục Images và trả về tên file
        private string SaveImageToFolder()
        {
            // Nếu không chọn hình, trả về null
            if (string.IsNullOrEmpty(selectedImagePath))
                return null;

            try
            {
                string imagesFolder = Path.Combine(Application.StartupPath, "Images");

                // Tạo thư mục Images nếu chưa có
                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                // Tạo tên file mới (tránh trùng tên)
                string extension = Path.GetExtension(selectedImagePath);
                string productName = txtTenSanPham.Text.Trim()
                    .Replace(" ", "-")
                    .ToLower();
                string fileName = $"{productName}-{DateTime.Now:yyyyMMddHHmmss}{extension}";

                string destinationPath = Path.Combine(imagesFolder, fileName);

                // Copy file vào thư mục Images
                File.Copy(selectedImagePath, destinationPath, true);

                return fileName;  // Chỉ lưu tên file vào database
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu hình ảnh: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần đổi ảnh.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int idSanPham = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
            SanPham sp = context.SanPham.Find(idSanPham);
            if (sp == null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                openFileDialog.Title = "Chọn ảnh mới cho sản phẩm";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string oldImageName = sp.HinhAnh;

                        string newImagePath = openFileDialog.FileName;
                        string extension = Path.GetExtension(newImagePath);
                        string productName = sp.TenSanPham.Trim().Replace(" ", "-").ToLower();
                        string newFileName = $"{productName}-{extension}";

                        string destinationPath = Path.Combine(imagesFolder, newFileName);

                        File.Copy(newImagePath, destinationPath, true);

                        sp.HinhAnh = newFileName;
                        context.SaveChanges();
                        if (!string.IsNullOrEmpty(oldImageName) && oldImageName != "default.jpg")
                        {
                            string oldImagePath = Path.Combine(imagesFolder, oldImageName);
                            if (File.Exists(oldImagePath))
                            {
                                try
                                {
                                    File.Delete(oldImagePath);
                                }
                                catch { }
                            }
                        }
                        MessageBox.Show("Đổi ảnh thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Reload lại form để hiển thị ảnh mới
                        frmSanPham_Load(sender, e);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi đổi ảnh: {ex.Message}", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());

        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmSanPham_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult trloi = MessageBox.Show("Xác nhận thoát khỏi Form Sản Phẩm?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (trloi == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnXoayAnh_Click(object sender, EventArgs e)
        { 
            if (picHinhAnh.Image == null)
            {
                MessageBox.Show("Chưa có ảnh để xoay?", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            

            picHinhAnh.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);
            picHinhAnh.Refresh();
        }
    }
}
