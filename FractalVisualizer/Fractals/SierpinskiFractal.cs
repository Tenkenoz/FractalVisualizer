using System.Drawing;

namespace FractalVisualizer.Fractals
{
    public static class SierpinskiFractal
    {
        public static void Draw(Graphics g, int depth, int width, int height)
        {
            PointF a = new PointF(width / 2, 20);
            PointF b = new PointF(20, height - 20);
            PointF c = new PointF(width - 20, height - 20);
            DrawTriangle(g, a, b, c, depth);
        }

        private static void DrawTriangle(Graphics g, PointF a, PointF b, PointF c, int depth)
        {
            if (depth == 0)
            {
                g.FillPolygon(Brushes.Red, new[] { a, b, c });
                return;
            }

            PointF ab = Mid(a, b);
            PointF bc = Mid(b, c);
            PointF ca = Mid(c, a);

            DrawTriangle(g, a, ab, ca, depth - 1);
            DrawTriangle(g, ab, b, bc, depth - 1);
            DrawTriangle(g, ca, bc, c, depth - 1);
        }

        private static PointF Mid(PointF p1, PointF p2)
        {
            return new PointF((p1.X + p2.X) / 2f, (p1.Y + p2.Y) / 2f);
        }
    }
}
