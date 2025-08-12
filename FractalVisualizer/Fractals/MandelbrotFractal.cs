using System.Drawing;

namespace FractalVisualizer.Fractals
{
    public static class MandelbrotFractal
    {
        public static void Draw(Graphics g, int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    double a = (x - width / 2.0) * 4.0 / width;
                    double b = (y - height / 2.0) * 4.0 / height;

                    double ca = a;
                    double cb = b;
                    int n = 0;
                    const int max = 100;

                    while (n < max)
                    {
                        double aa = a * a - b * b;
                        double bb = 2 * a * b;
                        a = aa + ca;
                        b = bb + cb;
                        if (a * a + b * b > 16.0) break;
                        n++;
                    }

                    int color = 255 - (n * 255 / max);
                    bmp.SetPixel(x, y, Color.FromArgb(color, color, color));
                }
            }

            g.DrawImage(bmp, 0, 0);
        }
    }
}
