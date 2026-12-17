using System.Data;

namespace Responsi
{
    public partial class Form1 : Form
    {
        private int id = -1;   // id baris yang dipilih, -1 = belum ada

        public Form1()
        {
            InitializeComponent();
            // Saat responsi cukup lewat Properties -> Image pada PictureBox.
            pbLogo.Image = new Bitmap(typeof(Form1).Assembly.GetManifestResourceStream("logo.png")!);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                cbStatus.Items.Add("Full Time");
                cbStatus.Items.Add("Freelance");

                cbProyek.DisplayMember = "_nama";   // yang terlihat
                cbProyek.ValueMember = "_id";       // yang disimpan
                cbProyek.DataSource = Db.Get("select * from proyek_select()");
                LoadData();
                Bersihkan();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void LoadData()
        {
            var dt = Db.Get("select * from dev_select()");
            dt.Columns.Add("Skor", typeof(double));
            dt.Columns.Add("Gaji", typeof(decimal));
            foreach (DataRow r in dt.Rows)
            {
                var d = Developer.Buat((string)r["_status"], (string)r["_nama"],
                                       (int)r["_fitur"], (int)r["_bug"]);
                r["Skor"] = Math.Round(d.HitungSkor(), 2);
                r["Gaji"] = d.HitungGaji();
            }
            dgvData.DataSource = dt;
            id = -1;

            dgvData.Columns["_idp"]!.Visible = false;
            dgvData.Columns["_id"]!.HeaderText = "ID";
            dgvData.Columns["_nama"]!.HeaderText = "Nama";
            dgvData.Columns["_proyek"]!.HeaderText = "Proyek";
            dgvData.Columns["_proyek"]!.FillWeight = 180;
            dgvData.Columns["_status"]!.HeaderText = "Status";
            dgvData.Columns["_fitur"]!.HeaderText = "Fitur";
            dgvData.Columns["_bug"]!.HeaderText = "Bug";
            dgvData.Columns["Gaji"]!.DefaultCellStyle.Format = "N0";
        }

        private void Bersihkan()
        {
            txtNama.Text = txtFitur.Text = txtBug.Text = "";
            cbStatus.SelectedIndex = -1;
            cbProyek.SelectedIndex = -1;
            cbProyek.SelectedIndex = -1;   // dua kali: ComboBox dengan DataSource bisa balik ke item 0
            dgvData.ClearSelection();
            id = -1;
        }

        // Baca input form menjadi objek. Input yang salah melempar Exception.
        private Developer Baca()
        {
            if (cbProyek.SelectedIndex < 0 || cbStatus.SelectedIndex < 0)
                throw new Exception("Pilih proyek dan status");
            if (!int.TryParse(txtFitur.Text, out int f) || !int.TryParse(txtBug.Text, out int b))
                throw new Exception("Fitur dan bug harus angka");
            return Developer.Buat(cbStatus.Text, txtNama.Text, f, b);
        }

        // Tolak jika total gaji di proyek ini melebihi budget. kecuali = id baris yang sedang diedit.
        private void CekBudget(Developer d, int kecuali)
        {
            int idp = (int)cbProyek.SelectedValue!;
            decimal total = d.HitungGaji();
            foreach (DataRow r in ((DataTable)dgvData.DataSource!).Rows)
                if ((int)r["_idp"] == idp && (int)r["_id"] != kecuali)
                    total += (decimal)r["Gaji"];
            var budget = (decimal)((DataRowView)cbProyek.SelectedItem!)["_budget"];
            if (total > budget) throw new Exception("Total gaji melebihi budget proyek");
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                var d = Baca();
                CekBudget(d, -1);
                if (Db.Run("select dev_insert(@n,@p,@s,@f,@b)",
                    ("n", d.Nama), ("p", cbProyek.SelectedValue!), ("s", cbStatus.Text),
                    ("f", d.Fitur), ("b", d.Bug)))
                {
                    MessageBox.Show("Data berhasil ditambahkan");
                    LoadData();
                    Bersihkan();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (id < 0) throw new Exception("Pilih baris dulu");
                var d = Baca();
                CekBudget(d, id);
                if (Db.Run("select dev_update(@i,@n,@p,@s,@f,@b)",
                    ("i", id), ("n", d.Nama), ("p", cbProyek.SelectedValue!), ("s", cbStatus.Text),
                    ("f", d.Fitur), ("b", d.Bug)))
                {
                    MessageBox.Show("Data berhasil diubah");
                    LoadData();
                    Bersihkan();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (id < 0) throw new Exception("Pilih baris dulu");
                if (MessageBox.Show("Hapus data ini?", "Konfirmasi",
                    MessageBoxButtons.YesNo) == DialogResult.No) return;
                if (Db.Run("select dev_delete(@i)", ("i", id)))
                {
                    MessageBox.Show("Data berhasil dihapus");
                    LoadData();
                    Bersihkan();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // klik di header
            var r = dgvData.Rows[e.RowIndex];
            id = (int)r.Cells["_id"].Value!;
            txtNama.Text = r.Cells["_nama"].Value!.ToString();
            cbProyek.SelectedValue = r.Cells["_idp"].Value!;
            cbStatus.Text = r.Cells["_status"].Value!.ToString();
            txtFitur.Text = r.Cells["_fitur"].Value!.ToString();
            txtBug.Text = r.Cells["_bug"].Value!.ToString();
        }
    }
}
