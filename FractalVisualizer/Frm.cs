using System;
using System.Drawing;
using System.Windows.Forms;
using FractalVisualizer.Fractals;

namespace FractalVisualizer
{
    public partial class Frm : Form
    {
        Bitmap bmp;
        Graphics g;
        int iterations = 3;
        string selectedFractal = "Koch";

        float zoom = 1.0f;
        float offsetX = 0f, offsetY = 0f;
        float angle = 0f;
        Point lastMousePos;
        bool isPanning = false;

        private bool isDarkMode = true;

        public Frm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            comboFractals.Items.AddRange(new string[]
            {
                "Koch", "Sierpinski", "Tree", "Mandelbrot", "Julia"
            });
            comboFractals.SelectedIndex = 0;

            bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(bmp);

            ApplyTheme(isDarkMode);
            DrawFractal();
        }

        private void DrawFractal()
        {
            g.Clear(pictureBox1.BackColor);
            g.ResetTransform();

            // Transformaciones interactivas
            g.TranslateTransform(pictureBox1.Width / 2 + offsetX, pictureBox1.Height / 2 + offsetY);
            g.RotateTransform(angle);
            g.ScaleTransform(zoom, zoom);
            g.TranslateTransform(-pictureBox1.Width / 2, -pictureBox1.Height / 2);

            switch (selectedFractal)
            {
                case "Koch":
                    KochFractal.Draw(g, iterations, pictureBox1.Width, pictureBox1.Height);
                    break;
                case "Sierpinski":
                    SierpinskiFractal.Draw(g, iterations, pictureBox1.Width, pictureBox1.Height);
                    break;
                case "Tree":
                    TreeFractal.Draw(g, iterations, pictureBox1.Width, pictureBox1.Height);
                    break;
                case "Mandelbrot":
                    MandelbrotFractal.Draw(g, pictureBox1.Width, pictureBox1.Height);
                    break;
                case "Julia":
                    JuliaFractal.Draw(g, pictureBox1.Width, pictureBox1.Height);
                    break;
            }

            pictureBox1.Image = bmp;
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            iterations = (int)numIterations.Value;
            selectedFractal = comboFractals.SelectedItem.ToString();
            DrawFractal();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "PNG Image|*.png";
            save.Title = "Guardar fractal como imagen";
            save.FileName = "fractal.png";

            if (save.ShowDialog() == DialogResult.OK)
            {
                bmp.Save(save.FileName);
                MessageBox.Show("Imagen guardada exitosamente.");
            }
        }

        private void trackRotation_Scroll(object sender, EventArgs e)
        {
            angle = trackRotation.Value;
            DrawFractal();
        }

        private void pictureBox1_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0)
                zoom *= 1.1f;
            else
                zoom /= 1.1f;

            DrawFractal();
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            isPanning = true;
            lastMousePos = e.Location;
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isPanning && e.Button == MouseButtons.Left)
            {
                offsetX += e.X - lastMousePos.X;
                offsetY += e.Y - lastMousePos.Y;
                lastMousePos = e.Location;
                DrawFractal();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            isPanning = false;
            base.OnMouseUp(e);
        }

        private void btnToggleTheme_Click(object sender, EventArgs e)
        {
            isDarkMode = !isDarkMode;
            ApplyTheme(isDarkMode);
            DrawFractal();
        }

        private void ApplyTheme(bool dark)
        {
            if (dark)
            {
                this.BackColor = Color.FromArgb(40, 44, 52);
                topPanel.BackColor = Color.FromArgb(60, 63, 68);
                pictureBox1.BackColor = Color.FromArgb(30, 30, 30);

                lblFractal.ForeColor = Color.LightGray;
                lblIter.ForeColor = Color.LightGray;
                lblRotation.ForeColor = Color.LightGray;

                comboFractals.BackColor = Color.FromArgb(30, 30, 30);
                comboFractals.ForeColor = Color.White;

                numIterations.BackColor = Color.FromArgb(30, 30, 30);
                numIterations.ForeColor = Color.White;

                trackRotation.BackColor = Color.FromArgb(60, 63, 68);
                trackRotation.ForeColor = Color.LightGray;

                btnDraw.BackColor = Color.FromArgb(0, 122, 204);
                btnDraw.ForeColor = Color.White;

                btnSave.BackColor = Color.FromArgb(0, 153, 76);
                btnSave.ForeColor = Color.White;

                btnToggleTheme.BackColor = Color.FromArgb(70, 70, 70);
                btnToggleTheme.ForeColor = Color.White;
                btnToggleTheme.Text = "Modo Claro";
            }
            else
            {
                // Tema claro
                this.BackColor = Color.WhiteSmoke;
                topPanel.BackColor = Color.White;
                pictureBox1.BackColor = Color.White;

                lblFractal.ForeColor = Color.Black;
                lblIter.ForeColor = Color.Black;
                lblRotation.ForeColor = Color.Black;

                comboFractals.BackColor = Color.White;
                comboFractals.ForeColor = Color.Black;

                numIterations.BackColor = Color.White;
                numIterations.ForeColor = Color.Black;

                trackRotation.BackColor = Color.White;
                trackRotation.ForeColor = Color.Black;

                btnDraw.BackColor = Color.LightSteelBlue;
                btnDraw.ForeColor = Color.Black;

                btnSave.BackColor = Color.LightGreen;
                btnSave.ForeColor = Color.Black;

                btnToggleTheme.BackColor = Color.LightGray;
                btnToggleTheme.ForeColor = Color.Black;
                btnToggleTheme.Text = "Modo Oscuro";
            }
        }
        private void BtnDraw_MouseEnter(object sender, EventArgs e)
        {
            btnDraw.BackColor = Color.FromArgb(0, 150, 255);
        }

        private void BtnDraw_MouseLeave(object sender, EventArgs e)
        {
            btnDraw.BackColor = Color.FromArgb(0, 122, 204);
        }

        private void BtnSave_MouseEnter(object sender, EventArgs e)
        {
            btnSave.BackColor = Color.FromArgb(0, 180, 90);
        }

        private void BtnSave_MouseLeave(object sender, EventArgs e)
        {
            btnSave.BackColor = Color.FromArgb(0, 153, 76);
        }

    }
}
