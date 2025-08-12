using System.Drawing;

namespace FractalVisualizer.Fractals
{
    public static class JuliaFractal
    {
        public static void Draw(Graphics g, int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            double cx = -0.7, cy = 0.27015;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    double zx = 1.5 * (x - width / 2) / (0.5 * width);
                    double zy = (y - height / 2) / (0.5 * height);
                    int i = 0;
                    const int max = 100;

                    while (zx * zx + zy * zy < 4 && i < max)
                    {
                        double tmp = zx * zx - zy * zy + cx;
                        zy = 2.0 * zx * zy + cy;
                        zx = tmp;
                        i++;
                    }

                    int color = 255 - (i * 255 / max);
                    bmp.SetPixel(x, y, Color.FromArgb(color, 0, color));
                }
            }

            g.DrawImage(bmp, 0, 0);
        }
    }
}
