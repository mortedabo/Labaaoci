using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.CvEnum;
using Emgu.CV.Util;

namespace Lab1
{
    public partial class Form1 : Form
    {
        private Image<Bgr, byte> originalImg;
        private Image<Hsv, byte> hsvImg;
        private Image<Bgr, byte> img1;
        private Image<Bgr, byte> img2;
        public Form1()
        {
           InitializeComponent();
           MessageBox.Show("Форма загрузилась");
        }

        private void btnLoad1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Filter = "Image Files|*.jpg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                originalImg = new Image<Bgr, byte>(ofd.FileName);

                hsvImg = originalImg.Convert<Hsv, byte>();

                pbOriginal.Image = originalImg.ToBitmap();
                pbResult.Image = originalImg.ToBitmap();
            }
        }
        private void btnHSV_Click(object sender, EventArgs e)
        {
        }

        private void btnLoad2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Filter = "Image Files|*.jpg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                img2 = new Image<Bgr, byte>(ofd.FileName);

                pbResult.Image = img2.ToBitmap();
            }
        }

        private void btnRed_Click(object sender, EventArgs e)
        {
          
            if (originalImg == null) return;

            Image<Bgr, byte> temp = originalImg.Copy();

            for (int y = 0; y < temp.Height; y++)
            {
                for (int x = 0; x < temp.Width; x++)
                {
                    var pixel = temp[y, x];

                    pixel.Blue = 0;
                    pixel.Green = 0;

                    temp[y, x] = pixel;
                }
            }

            pbResult.Image = temp.ToBitmap();
        }

        private void btnGreen_Click(object sender, EventArgs e)
        {
            if (originalImg == null) return;

            Image<Bgr, byte> temp = originalImg.Copy();

            for (int y = 0; y < temp.Height; y++)
            {
                for (int x = 0; x < temp.Width; x++)
                {
                    var pixel = temp[y, x];

                    pixel.Blue = 0;
                    pixel.Red = 0;

                    temp[y, x] = pixel;
                }
            }

            pbResult.Image = temp.ToBitmap();
        }

        private void btnBlue_Click(object sender, EventArgs e)
        {
            if (originalImg == null) return;

            Image<Bgr, byte> temp = originalImg.Copy();

            for (int y = 0; y < temp.Height; y++)
            {
                for (int x = 0; x < temp.Width; x++)
                {
                    var pixel = temp[y, x];

                    pixel.Green = 0;
                    pixel.Red = 0;

                    temp[y, x] = pixel;
                }
            }

            pbResult.Image = temp.ToBitmap();
        }

        private void btnGray_Click(object sender, EventArgs e)
        {
            if (originalImg == null) return;

            Image<Gray, byte> gray = originalImg.Convert<Gray, byte>();

            pbResult.Image = gray.ToBitmap();
        }

        private void btnSepia_Click(object sender, EventArgs e)
        {
            if (originalImg == null) return;

            Image<Bgr, byte> temp = originalImg.Copy();

            for (int y = 0; y < temp.Height; y++)
            {
                for (int x = 0; x < temp.Width; x++)
                {
                    Bgr p = temp[y, x];

                    double r = p.Red;
                    double g = p.Green;
                    double b = p.Blue;

                    double tr = 0.393 * r + 0.769 * g + 0.189 * b;
                    double tg = 0.349 * r + 0.686 * g + 0.168 * b;
                    double tb = 0.272 * r + 0.534 * g + 0.131 * b;

                    temp[y, x] = new Bgr(
                        Math.Min(255, tb),
                        Math.Min(255, tg),
                        Math.Min(255, tr)
                    );
                }
            }

            pbResult.Image = temp.ToBitmap();
        }

        private void tbBrightness_Scroll(object sender, EventArgs e)
        {
            ApplyBrightnessContrast();
        }

        private void tbContrast_Scroll(object sender, EventArgs e)
        {
            ApplyBrightnessContrast();
        }
        private void ApplyBrightnessContrast()
        {
            if (originalImg == null) return;

            double alpha = 1.0 + tbContrast.Value / 100.0;   // контраст
            int beta = tbBrightness.Value;                   // яркость

            Image<Bgr, byte> result = originalImg.Copy();

            for (int y = 0; y < result.Height; y++)
            {
                for (int x = 0; x < result.Width; x++)
                {
                    var p = result[y, x];

                    double b = alpha * p.Blue + beta;
                    double g = alpha * p.Green + beta;
                    double r = alpha * p.Red + beta;

                    p.Blue = (byte)Math.Max(0, Math.Min(255, b));
                    p.Green = (byte)Math.Max(0, Math.Min(255, g));
                    p.Red = (byte)Math.Max(0, Math.Min(255, r));

                    result[y, x] = p;
                }
            }

            pbResult.Image = result.ToBitmap();
        }

        private void tbH_Scroll(object sender, EventArgs e)
        {
            ApplyHSV();
        }

        private void tbS_Scroll(object sender, EventArgs e)
        {
            ApplyHSV();
        }

        private void tbV_Scroll(object sender, EventArgs e)
        {
            ApplyHSV();
        }
        private void ApplyHSV()
        {
            if (hsvImg == null) return;

            Image<Hsv, byte> result = hsvImg.Copy();

            for (int y = 0; y < result.Height; y++)
            {
                for (int x = 0; x < result.Width; x++)
                {
                    Hsv p = result[y, x];

                    int h = (int)p.Hue + tbH.Value;
                    int s = (int)p.Satuation + tbS.Value;
                    int v = (int)p.Value + tbV.Value;

                    p.Hue = (byte)((h % 180 + 180) % 180);
                    p.Satuation = (byte)Math.Min(255, Math.Max(0, s));
                    p.Value = (byte)Math.Min(255, Math.Max(0, v));

                    result[y, x] = p;
                }
            }

            pbResult.Image = result.Convert<Bgr, byte>().ToBitmap();
        }

        private void btnUnion_Click(object sender, EventArgs e)
        {
            if (originalImg == null || img2 == null) return;
            img2 = img2.Resize(originalImg.Width, originalImg.Height, Emgu.CV.CvEnum.Inter.Linear);
            Image<Bgr, byte> result = originalImg.Copy();

            for (int y = 0; y < result.Height; y++)
            {
                for (int x = 0; x < result.Width; x++)
                {
                    var p1 = originalImg[y, x];
                    var p2 = img2[y, x];

                    result[y, x] = new Bgr(
                        Math.Max(p1.Blue, p2.Blue),
                        Math.Max(p1.Green, p2.Green),
                        Math.Max(p1.Red, p2.Red)
                    );
                }
            }

            pbResult.Image = result.ToBitmap();
        }

        private void btnIntersection_Click(object sender, EventArgs e)
        {
            if (originalImg == null || img2 == null) return;
            img2 = img2.Resize(originalImg.Width, originalImg.Height, Emgu.CV.CvEnum.Inter.Linear);
            Image<Bgr, byte> result = originalImg.Copy();

            for (int y = 0; y < result.Height; y++)
            {
                for (int x = 0; x < result.Width; x++)
                {
                    var p1 = originalImg[y, x];
                    var p2 = img2[y, x];

                    result[y, x] = new Bgr(
                        Math.Min(p1.Blue, p2.Blue),
                        Math.Min(p1.Green, p2.Green),
                        Math.Min(p1.Red, p2.Red)
                    );
                }
            }

            pbResult.Image = result.ToBitmap();
        }

        private void btnXor_Click(object sender, EventArgs e)
        {
            if (originalImg == null || img2 == null) return;
            img2 = img2.Resize(originalImg.Width, originalImg.Height, Emgu.CV.CvEnum.Inter.Linear);
            Image<Bgr, byte> result = originalImg.Copy();

            for (int y = 0; y < result.Height; y++)
            {
                for (int x = 0; x < result.Width; x++)
                {
                    var p1 = originalImg[y, x];
                    var p2 = img2[y, x];

                    result[y, x] = new Bgr(
                        (byte)((int)p1.Blue ^ (int)p2.Blue),
                        (byte)((int)p1.Green ^ (int)p2.Green),
                        (byte)((int)p1.Red ^ (int)p2.Red)
                    );
                }
            }

            pbResult.Image = result.ToBitmap();
        }

        private void btnMedian_Click(object sender, EventArgs e)
        {
            if (originalImg == null) return;

            Image<Bgr, byte> src = originalImg.Copy();
            Image<Bgr, byte> result = originalImg.Copy();

            for (int y = 1; y < src.Height - 1; y++)
            {
                for (int x = 1; x < src.Width - 1; x++)
                {
                    List<byte> blue = new List<byte>();
                    List<byte> green = new List<byte>();
                    List<byte> red = new List<byte>();

                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            var p = src[y + dy, x + dx];

                            blue.Add((byte)p.Blue);
                            green.Add((byte)p.Green);
                            red.Add((byte)p.Red);
                        }
                    }

                    blue.Sort();
                    green.Sort();
                    red.Sort();

                    result[y, x] = new Bgr(
                        blue[4],
                        green[4],
                        red[4]
                    );
                }
            }

            pbResult.Image = result.ToBitmap();
        }
        private double[,] kernel = new double[3, 3]
{
    {1,1,1},
    {1,1,1},
    {1,1,1}
};
        private void ApplyKernel(double[,] kernel)
        {
            if (originalImg == null) return;

            Image<Bgr, byte> src = originalImg.Copy();
            Image<Bgr, byte> result = originalImg.Copy();

            for (int y = 1; y < src.Height - 1; y++)
            {
                for (int x = 1; x < src.Width - 1; x++)
                {
                    double b = 0;
                    double g = 0;
                    double r = 0;

                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            var p = src[y + dy, x + dx];

                            double k = kernel[dy + 1, dx + 1];

                            b += p.Blue * k;
                            g += p.Green * k;
                            r += p.Red * k;
                        }
                    }

                    b = Math.Max(0, Math.Min(255, b));
                    g = Math.Max(0, Math.Min(255, g));
                    r = Math.Max(0, Math.Min(255, r));

                    result[y, x] = new Bgr(b, g, r);
                }
            }

            pbResult.Image = result.ToBitmap();
        }
        private void btnWindowFilter_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();

            if (form.ShowDialog() == DialogResult.OK)
            {
                double[,] kernel = form.Kernel;

                ApplyKernel(kernel);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
