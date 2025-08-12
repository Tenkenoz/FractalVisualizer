using System;
using System.Drawing;

namespace FractalVisualizer.Fractals
{
    public static class KochFractal
    {
        public static void Draw(Graphics g, int depth, int width, int height)
        {
            PointF a = new PointF(50, height / 2);
            PointF b = new PointF(width - 50, height / 2);
            DrawSegment(g, a, b, depth);
        }

        private static void DrawSegment(Graphics g, PointF a, PointF b, int depth)
        {
            if (depth == 0)
            {
                g.DrawLine(Pens.Blue, a, b);
                return;
            }

            float dx = (b.X - a.X) / 3f;
            float dy = (b.Y - a.Y) / 3f;

            PointF p1 = new PointF(a.X + dx, a.Y + dy);
            PointF p2 = new PointF(a.X + 2 * dx, a.Y + 2 * dy);

            PointF peak = new PointF(
                (float)(0.5 * (a.X + b.X) - Math.Sqrt(3) * (a.Y - b.Y) / 6),
                (float)(0.5 * (a.Y + b.Y) - Math.Sqrt(3) * (b.X - a.X) / 6)
            );

            DrawSegment(g, a, p1, depth - 1);
            DrawSegment(g, p1, peak, depth - 1);
            DrawSegment(g, peak, p2, depth - 1);
            DrawSegment(g, p2, b, depth - 1);
        }
    }
}
