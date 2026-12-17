namespace Responsi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pbLogo = new PictureBox();
            lblJudul = new Label();
            lblSub = new Label();
            lblDataDev = new Label();
            lblNama = new Label();
            txtNama = new TextBox();
            lblProyek = new Label();
            cbProyek = new ComboBox();
            lblStatus = new Label();
            cbStatus = new ComboBox();
            lblDataKinerja = new Label();
            lblFitur = new Label();
            txtFitur = new TextBox();
            lblBug = new Label();
            txtBug = new TextBox();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            lblDaftar = new Label();
            dgvData = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            //
            // pbLogo
            //
            pbLogo.Location = new Point(24, 16);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(72, 72);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabStop = false;
            //
            // lblJudul
            //
            lblJudul.Location = new Point(112, 20);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(600, 34);
            lblJudul.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblJudul.Text = "DevTrack";
            //
            // lblSub
            //
            lblSub.Location = new Point(114, 56);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(600, 24);
            lblSub.Text = "Developer Team Performance Tracker";
            //
            // lblDataDev
            //
            lblDataDev.Location = new Point(24, 104);
            lblDataDev.Name = "lblDataDev";
            lblDataDev.Size = new Size(300, 22);
            lblDataDev.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDataDev.Text = "DATA DEVELOPER";
            //
            // lblNama
            //
            lblNama.Location = new Point(24, 134);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(120, 23);
            lblNama.Text = "Nama Developer";
            //
            // txtNama
            //
            txtNama.Location = new Point(150, 131);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(250, 23);
            txtNama.TabIndex = 0;
            //
            // lblProyek
            //
            lblProyek.Location = new Point(24, 166);
            lblProyek.Name = "lblProyek";
            lblProyek.Size = new Size(120, 23);
            lblProyek.Text = "Nama Proyek";
            //
            // cbProyek
            //
            cbProyek.Location = new Point(150, 163);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(250, 23);
            cbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProyek.TabIndex = 1;
            //
            // lblStatus
            //
            lblStatus.Location = new Point(24, 198);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(120, 23);
            lblStatus.Text = "Status Kontrak";
            //
            // cbStatus
            //
            cbStatus.Location = new Point(150, 195);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(250, 23);
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.TabIndex = 2;
            //
            // lblDataKinerja
            //
            lblDataKinerja.Location = new Point(440, 104);
            lblDataKinerja.Name = "lblDataKinerja";
            lblDataKinerja.Size = new Size(300, 22);
            lblDataKinerja.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDataKinerja.Text = "DATA KINERJA";
            //
            // lblFitur
            //
            lblFitur.Location = new Point(440, 134);
            lblFitur.Name = "lblFitur";
            lblFitur.Size = new Size(110, 23);
            lblFitur.Text = "Fitur Selesai";
            //
            // txtFitur
            //
            txtFitur.Location = new Point(556, 131);
            txtFitur.Name = "txtFitur";
            txtFitur.Size = new Size(100, 23);
            txtFitur.TabIndex = 3;
            //
            // lblBug
            //
            lblBug.Location = new Point(440, 166);
            lblBug.Name = "lblBug";
            lblBug.Size = new Size(110, 23);
            lblBug.Text = "Jumlah Bug";
            //
            // txtBug
            //
            txtBug.Location = new Point(556, 163);
            txtBug.Name = "txtBug";
            txtBug.Size = new Size(100, 23);
            txtBug.TabIndex = 4;
            //
            // btnInsert
            //
            btnInsert.Location = new Point(24, 240);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(118, 34);
            btnInsert.TabIndex = 5;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            //
            // btnUpdate
            //
            btnUpdate.Location = new Point(154, 240);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(118, 34);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            //
            // btnDelete
            //
            btnDelete.Location = new Point(284, 240);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(118, 34);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            //
            // lblDaftar
            //
            lblDaftar.Location = new Point(24, 290);
            lblDaftar.Name = "lblDaftar";
            lblDaftar.Size = new Size(300, 22);
            lblDaftar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDaftar.Text = "DAFTAR PERFORMA TIM";
            //
            // dgvData
            //
            dgvData.Location = new Point(24, 316);
            dgvData.Name = "dgvData";
            dgvData.Size = new Size(732, 220);
            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvData.MultiSelect = false;
            dgvData.ReadOnly = true;
            dgvData.RowHeadersVisible = false;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.TabIndex = 8;
            dgvData.CellClick += dgvData_CellClick;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 560);
            Controls.Add(pbLogo);
            Controls.Add(lblJudul);
            Controls.Add(lblSub);
            Controls.Add(lblDataDev);
            Controls.Add(lblNama);
            Controls.Add(txtNama);
            Controls.Add(lblProyek);
            Controls.Add(cbProyek);
            Controls.Add(lblStatus);
            Controls.Add(cbStatus);
            Controls.Add(lblDataKinerja);
            Controls.Add(lblFitur);
            Controls.Add(txtFitur);
            Controls.Add(lblBug);
            Controls.Add(txtBug);
            Controls.Add(btnInsert);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(lblDaftar);
            Controls.Add(dgvData);
            MinimumSize = new Size(796, 599);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Responsi Junior Project";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbLogo;
        private Label lblJudul;
        private Label lblSub;
        private Label lblDataDev;
        private Label lblNama;
        private TextBox txtNama;
        private Label lblProyek;
        private ComboBox cbProyek;
        private Label lblStatus;
        private ComboBox cbStatus;
        private Label lblDataKinerja;
        private Label lblFitur;
        private TextBox txtFitur;
        private Label lblBug;
        private TextBox txtBug;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private Label lblDaftar;
        private DataGridView dgvData;
    }
}
