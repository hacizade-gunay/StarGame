namespace StarGame
{
    public partial class Form1 : Form
    {
        int xal = 0;
        int vaxt = 30;
        readonly Random rnd = new Random();

        readonly Button ulduz = new Button();
        readonly System.Windows.Forms.Timer timerGeriSay = new System.Windows.Forms.Timer();
        readonly System.Windows.Forms.Timer timerUlduz = new System.Windows.Forms.Timer();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Ulduz düyməsi
            ulduz.Text = "★";
            ulduz.Font = new Font("Segoe UI Symbol", 20, FontStyle.Bold);
            ulduz.ForeColor = Color.Goldenrod;
            ulduz.Size = new Size(55, 55);
            ulduz.Click += Ulduz_Click;
            Controls.Add(ulduz);
            ulduz.BringToFront();

            // Qayda 1: ulduz yalnız "Başla" basılandan sonra görünür
            ulduz.Visible = false;

            // Geri sayma taymeri: 1 saniyə
            timerGeriSay.Interval = 1000;
            timerGeriSay.Tick += TimerGeriSay_Tick;

            // Ulduz taymeri: 0.8 saniyə
            timerUlduz.Interval = 800;
            timerUlduz.Tick += (s, ev) => UlduzuKocur();
        }

        private void BtnBasla_Click(object sender, EventArgs e)
        {
            xal = 0;
            vaxt = 30;
            lblXal.Text = "Xal: 0";
            lblVaxt.Text = "Vaxt: 30";

            btnBasla.Enabled = false;
            ulduz.Visible = true;
            UlduzuKocur();

            timerGeriSay.Start();
            timerUlduz.Start();
        }

        private void Ulduz_Click(object sender, EventArgs e)
        {
            // Oyun getmirsə (Başla-dan əvvəl) xal artmasın
            if (!timerGeriSay.Enabled)
            {
                return;
            }

            xal++;
            lblXal.Text = "Xal: " + xal;

            UlduzuKocur();

            // 0.8 saniyəlik sayğacı sıfırla ki, yeni yer tam müddət qalsın
            timerUlduz.Stop();
            timerUlduz.Start();
        }

        private void UlduzuKocur()
        {
            // Oyun sahəsi: yuxarıdakı panelin altındakı hissə
            int minY = pnlUst.Bottom + 5;

            int maxX = Math.Max(1, ClientSize.Width - ulduz.Width);
            int maxY = Math.Max(minY + 1, ClientSize.Height - ulduz.Height);

            ulduz.Location = new Point(rnd.Next(0, maxX), rnd.Next(minY, maxY));
        }

        private void TimerGeriSay_Tick(object sender, EventArgs e)
        {
            vaxt--;
            lblVaxt.Text = "Vaxt: " + vaxt;

            if (vaxt <= 0)
            {
                OyunuBitir();
            }
        }

        private void OyunuBitir()
        {
            timerGeriSay.Stop();
            timerUlduz.Stop();
            ulduz.Visible = false;

            MessageBox.Show("Oyun bitdi! Yekun xal: " + xal);

            btnBasla.Enabled = true;
        }
    }
}
