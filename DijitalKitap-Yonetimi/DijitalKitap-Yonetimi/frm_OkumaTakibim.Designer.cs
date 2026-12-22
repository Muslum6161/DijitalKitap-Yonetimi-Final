namespace DijitalKitap_Yonetimi
{
    partial class frm_OkumaTakibim
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbl_ToplamKitap = new Label();
            btn_DetayGoster = new Button();
            dgv_Kitaplar = new DataGridView();
            panel1 = new Panel();
            groupBox1 = new GroupBox();
            btn_FiltreTemizle = new Button();
            label2 = new Label();
            label1 = new Label();
            cmb_DurumFiltre = new ComboBox();
            cmb_KategoriFiltre = new ComboBox();
            lbl_YazarAra = new Label();
            txt_YazarArama = new TextBox();
            lbl_KitapAra = new Label();
            txt_KitapAdiArama = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgv_Kitaplar).BeginInit();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lbl_ToplamKitap
            // 
            lbl_ToplamKitap.AutoSize = true;
            lbl_ToplamKitap.Location = new Point(451, 376);
            lbl_ToplamKitap.Name = "lbl_ToplamKitap";
            lbl_ToplamKitap.Size = new Size(142, 20);
            lbl_ToplamKitap.TabIndex = 11;
            lbl_ToplamKitap.Text = "Toplam Kitap Sayısı:";
            // 
            // btn_DetayGoster
            // 
            btn_DetayGoster.Location = new Point(320, 440);
            btn_DetayGoster.Name = "btn_DetayGoster";
            btn_DetayGoster.Size = new Size(187, 29);
            btn_DetayGoster.TabIndex = 8;
            btn_DetayGoster.Text = "Okuma Detayı Ve Notlar";
            btn_DetayGoster.UseVisualStyleBackColor = true;
            // 
            // dgv_Kitaplar
            // 
            dgv_Kitaplar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Kitaplar.Location = new Point(451, 10);
            dgv_Kitaplar.Name = "dgv_Kitaplar";
            dgv_Kitaplar.RowHeadersWidth = 51;
            dgv_Kitaplar.Size = new Size(320, 352);
            dgv_Kitaplar.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Highlight;
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(30, -5);
            panel1.Name = "panel1";
            panel1.Size = new Size(390, 367);
            panel1.TabIndex = 6;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(btn_FiltreTemizle);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cmb_DurumFiltre);
            groupBox1.Controls.Add(cmb_KategoriFiltre);
            groupBox1.Controls.Add(lbl_YazarAra);
            groupBox1.Controls.Add(txt_YazarArama);
            groupBox1.Controls.Add(lbl_KitapAra);
            groupBox1.Controls.Add(txt_KitapAdiArama);
            groupBox1.Location = new Point(20, 28);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(337, 320);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kitap Filtreleme";
            // 
            // btn_FiltreTemizle
            // 
            btn_FiltreTemizle.Location = new Point(123, 244);
            btn_FiltreTemizle.Name = "btn_FiltreTemizle";
            btn_FiltreTemizle.Size = new Size(133, 29);
            btn_FiltreTemizle.TabIndex = 8;
            btn_FiltreTemizle.Text = "Filtreleri Sıfırla";
            btn_FiltreTemizle.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 196);
            label2.Name = "label2";
            label2.Size = new Size(57, 20);
            label2.TabIndex = 7;
            label2.Text = "Durum:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 144);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 6;
            label1.Text = "Kategori:";
            // 
            // cmb_DurumFiltre
            // 
            cmb_DurumFiltre.FormattingEnabled = true;
            cmb_DurumFiltre.Location = new Point(123, 188);
            cmb_DurumFiltre.Name = "cmb_DurumFiltre";
            cmb_DurumFiltre.Size = new Size(151, 28);
            cmb_DurumFiltre.TabIndex = 5;
            // 
            // cmb_KategoriFiltre
            // 
            cmb_KategoriFiltre.FormattingEnabled = true;
            cmb_KategoriFiltre.Location = new Point(123, 141);
            cmb_KategoriFiltre.Name = "cmb_KategoriFiltre";
            cmb_KategoriFiltre.Size = new Size(151, 28);
            cmb_KategoriFiltre.TabIndex = 4;
            // 
            // lbl_YazarAra
            // 
            lbl_YazarAra.AutoSize = true;
            lbl_YazarAra.Location = new Point(33, 89);
            lbl_YazarAra.Name = "lbl_YazarAra";
            lbl_YazarAra.Size = new Size(74, 20);
            lbl_YazarAra.TabIndex = 3;
            lbl_YazarAra.Text = "Yazar Adı:";
            // 
            // txt_YazarArama
            // 
            txt_YazarArama.Location = new Point(123, 86);
            txt_YazarArama.Name = "txt_YazarArama";
            txt_YazarArama.Size = new Size(157, 27);
            txt_YazarArama.TabIndex = 2;
            // 
            // lbl_KitapAra
            // 
            lbl_KitapAra.AutoSize = true;
            lbl_KitapAra.Location = new Point(33, 37);
            lbl_KitapAra.Name = "lbl_KitapAra";
            lbl_KitapAra.Size = new Size(74, 20);
            lbl_KitapAra.TabIndex = 1;
            lbl_KitapAra.Text = "Kitap Adı:";
            // 
            // txt_KitapAdiArama
            // 
            txt_KitapAdiArama.Location = new Point(123, 34);
            txt_KitapAdiArama.Name = "txt_KitapAdiArama";
            txt_KitapAdiArama.Size = new Size(157, 27);
            txt_KitapAdiArama.TabIndex = 0;
            // 
            // frm_OkumaTakibim
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(848, 535);
            Controls.Add(lbl_ToplamKitap);
            Controls.Add(btn_DetayGoster);
            Controls.Add(dgv_Kitaplar);
            Controls.Add(panel1);
            Name = "frm_OkumaTakibim";
            Text = "frm_OkumaTakibim";
            ((System.ComponentModel.ISupportInitialize)dgv_Kitaplar).EndInit();
            panel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_ToplamKitap;
        private Button btn_DetayGoster;
        private DataGridView dgv_Kitaplar;
        private Panel panel1;
        private GroupBox groupBox1;
        private Button btn_FiltreTemizle;
        private Label label2;
        private Label label1;
        private ComboBox cmb_DurumFiltre;
        private ComboBox cmb_KategoriFiltre;
        private Label lbl_YazarAra;
        private TextBox txt_YazarArama;
        private Label lbl_KitapAra;
        private TextBox txt_KitapAdiArama;
    }
}