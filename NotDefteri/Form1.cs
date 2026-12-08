using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace NotDefteri
{
    public partial class Form1 : Form
    {
        private string dosyaYolu = string.Empty; // sürüklenen dosyanın yolunu tutan değişken
        private TextBox metinAlani;
        private PictureBox maskot; // :333
        private PictureBox glitter;
        private PictureBox btnSoru;
        private PictureBox btnTema;
        private PictureBox btnYeniDosya;

        // Tema menüsü
        private Panel pnlTema;
        private Panel kutuPembe;
        private Panel kutuMor;
        private Panel kutuMavi;
        private Panel kutuTuruncu;

        public Form1()
        {
            // Form ayarları
            this.Text = "Not Defterim";
            this.Width = 600;
            this.Height = 400;
            this.MinimumSize = new Size(300, 200);
            this.BackColor = Color.Pink;
            this.Icon = Properties.Resources.icon;
            this.KeyPreview = true; // Formun klavye kısayollarını dinlemesini sağlar
            this.KeyDown += Form1_KeyDown; // Ctrl+S için

            // maskot ayarları
            maskot = new PictureBox();
            maskot.Location = new Point(10, 3);
            maskot.Size = new Size(77, 77);
            maskot.SizeMode = PictureBoxSizeMode.Zoom; // Gifin en boy oranını koruyarak kutuya sığdırıyo
            maskot.Image = Properties.Resources.resim1;
            this.Controls.Add(maskot);

            // Banner
            glitter = new PictureBox();
            glitter.Location = new Point(100, 3);
            glitter.Size = new Size(250, 70);
            glitter.SizeMode = PictureBoxSizeMode.Zoom;
            glitter.Image = Properties.Resources.glitter;
            this.Controls.Add(glitter);

            // Yardım
            btnSoru = new PictureBox();
            btnSoru.Location = new Point(422, 23);
            btnSoru.Size = new Size(35, 35);
            btnSoru.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSoru.SizeMode = PictureBoxSizeMode.Zoom;
            btnSoru.Image = Properties.Resources.help1;
            btnSoru.Cursor = Cursors.Hand;
            btnSoru.Click += BtnSoru_Click;
            this.Controls.Add(btnSoru);

            // Tema Butonu
            btnTema = new PictureBox();
            btnTema.Location = new Point(470, 20);
            btnTema.Size = new Size(40, 40);
            btnTema.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTema.SizeMode = PictureBoxSizeMode.Zoom;
            btnTema.Image = Properties.Resources.tema;
            btnTema.Cursor = Cursors.Hand;
            btnTema.Click += BtnTema_Click;
            this.Controls.Add(btnTema);

            // Yeni Dosya Butonu
            btnYeniDosya = new PictureBox();
            btnYeniDosya.Location = new Point(520, 20);
            btnYeniDosya.Size = new Size(40, 40);
            btnYeniDosya.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYeniDosya.SizeMode = PictureBoxSizeMode.Zoom;
            btnYeniDosya.Image = Properties.Resources.yeni1;
            btnYeniDosya.Cursor = Cursors.Hand;
            btnYeniDosya.Click += BtnYeniDosya_Click;
            this.Controls.Add(btnYeniDosya);

            // tema paneli ayarları
            pnlTema = new Panel();
            pnlTema.Location = new Point(455, 65); // Tema butonunun tam altına hizalı
            pnlTema.Size = new Size(70, 70); // 2x2 sığacak boyutta
            pnlTema.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlTema.BackColor = Color.WhiteSmoke;
            pnlTema.Visible = false;
            pnlTema.BorderStyle = BorderStyle.FixedSingle; // çerçeve
            this.Controls.Add(pnlTema);

            // Tema Renk Kutuları
            kutuPembe = TemaKutusuOlustur(Color.Pink, 5, 5, 1);
            kutuMor = TemaKutusuOlustur(Color.MediumPurple, 35, 5, 2);
            kutuMavi = TemaKutusuOlustur(Color.LightSkyBlue, 5, 35, 3);
            kutuTuruncu = TemaKutusuOlustur(Color.SandyBrown, 35, 35, 4);

            pnlTema.Controls.Add(kutuPembe);
            pnlTema.Controls.Add(kutuMor);
            pnlTema.Controls.Add(kutuMavi);
            pnlTema.Controls.Add(kutuTuruncu);

            // TextBox ayarları
            metinAlani = new TextBox();
            metinAlani.Multiline = true;
            metinAlani.Location = new Point(10, 80); // Tepede kedi için boşluk bırakacak şekilde
            metinAlani.Size = new Size(560, 270); // Kenarlardan hafif boşluklu boyutta
            metinAlani.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; // Pencere büyütülünce onun da büyümesi için
            metinAlani.BackColor = Color.LavenderBlush;
            metinAlani.Font = new Font("Segoe UI", 12);
            metinAlani.ScrollBars = ScrollBars.Both; // Kaydırma çubukları
            metinAlani.AllowDrop = true; // Sürükle-bırak özelliğini aç

            // Sürükle-Bırak Olayları
            metinAlani.DragEnter += MetinAlani_DragEnter;
            metinAlani.DragDrop += MetinAlani_DragDrop;

            // TextBox'ı forma ekleme
            this.Controls.Add(metinAlani);

            //butonları en öne getirdim
            btnSoru.BringToFront();
            btnYeniDosya.BringToFront();
            btnTema.BringToFront();
            pnlTema.BringToFront();
        }

        private void BtnTema_Click(object sender, EventArgs e)
        {
            pnlTema.BringToFront();
            pnlTema.Visible = !pnlTema.Visible;
        }

        private Panel TemaKutusuOlustur(Color renk, int x, int y, int temaID)
        {
            Panel kutu = new Panel();
            kutu.BackColor = renk;
            kutu.Size = new Size(25, 25);
            kutu.Location = new Point(x, y);
            kutu.Cursor = Cursors.Hand;
            kutu.BorderStyle = BorderStyle.FixedSingle;

            // Kutucuğa tıklandığında temayı değiştirecek event
            kutu.Click += (s, e) => TemaDegistir(temaID);  //temaID 1=pembe, 2=mor, 3=mavi, 4=turuncu
            return kutu;
        }

        private void TemaDegistir(int id)
        {
            if (id == 1) // Pembe (Default)
            {
                this.BackColor = Color.Pink;
                metinAlani.BackColor = Color.LavenderBlush;
                maskot.Location = new Point(10, 3);
                maskot.Size = new Size(77, 77);
            }
            else if (id == 2) // Mor
            {
                this.BackColor = Color.Thistle;
                metinAlani.BackColor = Color.LavenderBlush;
                maskot.Location = new Point(10, 3);
                maskot.Size = new Size(75, 75);
            }
            else if (id == 3) // Mavi
            {
                this.BackColor = Color.LightSkyBlue;
                metinAlani.BackColor = Color.AliceBlue;
                maskot.Location = new Point(10, 5);
                maskot.Size = new Size(70, 70);
            }
            else if (id == 4) // Turuncu
            {
                this.BackColor = Color.SandyBrown;
                metinAlani.BackColor = Color.Bisque;
                maskot.Size = new Size(60,60);
                maskot.Location = new Point(15,10);
            }

            // Gif ve İkon ayarlamaları (resimX.gif, helpX.png, yeniX.png)
            maskot.Image = (Image)Properties.Resources.ResourceManager.GetObject("resim" + id);
            btnSoru.Image = (Image)Properties.Resources.ResourceManager.GetObject("help" + id);
            btnYeniDosya.Image = (Image)Properties.Resources.ResourceManager.GetObject("yeni" + id);

            // Seçim yapıldıktan sonra paneli otomatik kapat
            pnlTema.Visible = false;
        }

        private void BtnSoru_Click(object sender, EventArgs e)
        {
            string mesaj = "Cutecore Notepad Version 1.2 \n\n" +
                           "♥ Düzenlemek istediğin belgeleri bu pencereye sürükleyerek açabilirsin!! :33\n\n" +
                           "♥ Yeni boş bir sayfa açmak için sağ üstteki butonu kullanman yeterli.\n\n" +
                           "♥ Ctrl+S ile yaptığın değişiklikleri kaydedebilirsin.\n\n" +
                           "Diğer projelerimi görmek ve bana destek olmak için: https://github.com/nursezakarakaya";

            MessageBox.Show(mesaj, "Nasıl Kullanılır?", MessageBoxButtons.OK, MessageBoxIcon.None);
        }

        private void BtnYeniDosya_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Mevcut dosyayı kapatıp boş bir sayfa açmak istediğine emin misin?\n\n(Kaydedilmemiş değişiklikler varsa kaybolur!)", "Yeni Dosya", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                metinAlani.Clear();
                dosyaYolu = string.Empty;
                this.Text = "Not Defterim";
            }
        }

        // Sürüklenen öğenin bir dosya olup olmadığını kontrol eder
        private void MetinAlani_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy; // İmleci kopyalama ikonuna çevir
            else
                e.Effect = DragDropEffects.None;
        }

        // Dosya pencereye bırakıldığında çalışır
        private void MetinAlani_DragDrop(object sender, DragEventArgs e)
        {
            // Sürüklenen dosyaların yollarını dizi olarak al (sadece ilkini alıcaz)
            string[] dosyalar = (string[])e.Data.GetData(DataFormats.FileDrop);

            if (dosyalar != null && dosyalar.Length > 0)
            {
                dosyaYolu = dosyalar[0]; // Dosya yolunu hafızaya al

                // Dosya içeriğini oku ve TextBox'a yazdır
                metinAlani.Text = File.ReadAllText(dosyaYolu);

                // Form başlığına dosya adını ekleme
                this.Text = "Not Defterim - " + Path.GetFileName(dosyaYolu);
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Eğer basılan tuş Ctrl ve S ise
            if (e.Control && e.KeyCode == Keys.S)
            {
                e.SuppressKeyPress = true; //sesi engellemek için
                DosyayiKaydet();
            }
        }

        private void DosyayiKaydet()
        {
            // Eğer daha önceden sürüklenmiş veya kaydedilmiş bir dosya varsa, üzerine yaz
            if (!string.IsNullOrEmpty(dosyaYolu))
            {
                File.WriteAllText(dosyaYolu, metinAlani.Text);
                MessageBox.Show("Değişiklikler başarıyla kaydedildi.", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Eğer yeni bir dosyaysa, kullanıcıya nereye kaydedeceğini sor
                SaveFileDialog kaydetPenceresi = new SaveFileDialog();
                kaydetPenceresi.Title = "Yeni Dosyayı Kaydet";
                kaydetPenceresi.Filter = "Metin Belgeleri (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*"; // Sadece txt ve tüm dosyalar seçeneği
                kaydetPenceresi.DefaultExt = "txt"; // Varsayılan uzantı

                // Kullanıcı pencerede "Kaydet" butonuna basarsa
                if (kaydetPenceresi.ShowDialog() == DialogResult.OK)
                {
                    dosyaYolu = kaydetPenceresi.FileName; // Seçilen yeni konumu hafızaya al
                    File.WriteAllText(dosyaYolu, metinAlani.Text); // Dosyayı oluştur ve yazıyı içine kaydet

                    // Form başlığını yeni dosyanın adıyla güncelle
                    this.Text = "Not Defterim - " + Path.GetFileName(dosyaYolu);

                    MessageBox.Show("Yeni dosya başarıyla oluşturuldu ve kaydedildi.", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}