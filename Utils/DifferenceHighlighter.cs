using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;


namespace SpotDifferenceGame.Utils
{
    /// <summary>
    /// Draws highlight shapes (bounding boxes or convex polygons) on a Graphics surface.
    /// </summary>
    public static class DifferenceHighlighter
    {
        private static readonly Pen HighlightPen = new Pen(Color.Red, 2)
        {
            //DashStyle = DashStyle.Dash
            DashStyle = DashStyle.Solid

        };

        //private static readonly Brush FillBrush = new SolidBrush(Color.FromArgb(50, Color.Red)); // semi-transparent

        /// <summary>
        /// Draws a bounding box given two opposite corners.
        /// </summary>
        public static void DrawBoundingBox(Graphics g, Point p1, Point p2)
        {
            var rect = Rectangle.FromLTRB(
                System.Math.Min(p1.X, p2.X),
                System.Math.Min(p1.Y, p2.Y),
                System.Math.Max(p1.X, p2.X),
                System.Math.Max(p1.Y, p2.Y)
            );

            //g.FillRectangle(FillBrush, rect);
            g.DrawRectangle(HighlightPen, rect);
        }

        /// <summary>
        /// Draws a convex polygon (e.g., from hull detection).
        /// </summary>
        public static void DrawPolygon(Graphics g, List<Point> points)
        {
            if (points == null || points.Count < 3)
                return; // not enough points for polygon

            //g.FillPolygon(FillBrush, points.ToArray());
            g.DrawPolygon(HighlightPen, points.ToArray());
        }
    }
}
