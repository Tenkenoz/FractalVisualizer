using System;
using System.Drawing;

namespace FractalVisualizer.Fractals
{
    public static class TreeFractal
    {
        public static void Draw(Graphics g, int depth, int width, int height)
        {
            DrawBranch(g, depth, width / 2, height - 50, -90, 100);
        }

        private static void DrawBranch(Graphics g, int depth, float x, float y, float angle, float length)
        {
            if (depth == 0) return;

            float x2 = x + (float)(Math.Cos(angle * Math.PI / 180) * length);
            float y2 = y + (float)(Math.Sin(angle * Math.PI / 180) * length);

            g.DrawLine(Pens.Green, x, y, x2, y2);
            DrawBranch(g, depth - 1, x2, y2, angle - 30, length * 0.7f);
            DrawBranch(g, depth - 1, x2, y2, angle + 30, length * 0.7f);
        }
    }
}
