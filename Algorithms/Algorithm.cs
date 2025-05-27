using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using SpotDifferenceGame.Colors;

namespace SpotDifferenceGame.Algorithms
{
    public class Algorithm
    {
        private readonly Bitmap _img1, _img2;
        private readonly bool[,] _visited, _diffMap;
        private readonly int[,] _regions;
        private readonly int _width, _height, _stride;
        public int RegionCount { get; private set; }
        public Dictionary<int, List<Point>> Regions { get; } = new Dictionary<int, List<Point>>();

        public Algorithm(Bitmap img1, Bitmap img2)
        {
            if (img1.Width != img2.Width || img1.Height != img2.Height)
                throw new ArgumentException("Images must have the same dimensions.");

            _img1 = img1;
            _img2 = img2;
            _width = img1.Width;
            _height = img1.Height;
            _visited = new bool[_width, _height];
            _regions = new int[_width, _height];
            _diffMap = new bool[_width, _height];

            // --- 1) Lock bits & copy raw pixels into arrays ---
            _stride = GetStride(img1);
            var pixels1 = new byte[_height * _stride];
            var pixels2 = new byte[_height * _stride];
            CopyPixels(img1, pixels1);
            CopyPixels(img2, pixels2);

            // --- 2) Build a fast lookup map of “which pixels differ?” ---
            for (int y = 0; y < _height; y++)
            {
                int rowOffset = y * _stride;
                for (int x = 0; x < _width; x++)
                {
                    int idx = rowOffset + x * 3;
                    // Format24bppRgb = B, G, R
                    var c1 = Color.FromArgb(pixels1[idx + 2], pixels1[idx + 1], pixels1[idx]);
                    var c2 = Color.FromArgb(pixels2[idx + 2], pixels2[idx + 1], pixels2[idx]);
                    _diffMap[x, y] = ColorsComparison.DifferenceDeltaE(c1, c2);
                }
            }
            
            // --- 3) Flood-fill regions on that map ---
            ComputeRegions();
        }

        // Helper to get a bitmap’s stride without side-effects
        private static int GetStride(Bitmap bmp)
        {
            var bd = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height),
                                   ImageLockMode.ReadOnly,
                                   PixelFormat.Format24bppRgb);
            int s = bd.Stride;
            bmp.UnlockBits(bd);
            return s;
        }

        // Helper to copy pixels into a byte[] once
        private static void CopyPixels(Bitmap bmp, byte[] dest)
        {
            var bd = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height),
                                   ImageLockMode.ReadOnly,
                                   PixelFormat.Format24bppRgb);
            Marshal.Copy(bd.Scan0, dest, 0, dest.Length);
            bmp.UnlockBits(bd);
        }

        private void ComputeRegions()
        {
            for (int x = 0; x < _width; x++)
                for (int y = 0; y < _height; y++)
                {
                    if (!_visited[x, y] && _diffMap[x, y])
                    {
                        RegionCount++;
                        Regions[RegionCount] = new List<Point>();
                        BFS(x, y, RegionCount);
                    }
                }
        }

        private void BFS(int startX, int startY, int regionId)
        {
            var q = new Queue<Point>();
            q.Enqueue(new Point(startX, startY));
            _visited[startX, startY] = true;
            _regions[startX, startY] = regionId;

            while (q.Count > 0)
            {
                var p = q.Dequeue();
                Regions[regionId].Add(p);

                int bounds = 15;
                // 8-connected
                for (int dx = -bounds; dx <= bounds; dx++)
                    for (int dy = -bounds; dy <= bounds; dy++)
                    {
                        int nx = p.X + dx, ny = p.Y + dy;
                        if (nx >= 0 && nx < _width &&
                            ny >= 0 && ny < _height &&
                            !_visited[nx, ny] &&
                            _diffMap[nx, ny])
                        {
                            _visited[nx, ny] = true;
                            _regions[nx, ny] = regionId;
                            q.Enqueue(new Point(nx, ny));
                        }
                    }
            }
        }

        /// <summary>
        /// Returns the region ID under (x,y) (within the given space),
        /// and immediately draws a red, 60%-opaque outline around it.
        /// </summary>
        public int RegionAt(int x, int y, int space)
        {
            int x0 = Math.Max(0, x - space), x1 = Math.Min(_width - 1, x + space);
            int y0 = Math.Max(0, y - space), y1 = Math.Min(_height - 1, y + space);

            for (int i = x0; i <= x1; i++)
                for (int j = y0; j <= y1; j++)
                {
                    if (_regions[i, j] != 0)
                    {
                        int id = _regions[i, j];
                        HighlightRegion(id);
                        return id;
                    }
                }

            return 0;
        }

        /// <summary>
        /// Draws the convex hull of region #regionId
        /// onto both source images with a 60%-opaque red pen.
        /// </summary>
        private void HighlightRegion(int regionId)
        {
            var pts = Regions[regionId];
            if (pts.Count < 3) return;

            //var hull = ConvexHull(pts);
            var hull = Square(pts);

            // alpha = 153/255 ≈ 60%
            using (var pen = new Pen(Color.FromArgb(153, 255, 0, 0), 2))
            {
                using (var g1 = Graphics.FromImage(_img1))
                    g1.DrawPolygon(pen, hull.ToArray());

                using (var g2 = Graphics.FromImage(_img2))
                    g2.DrawPolygon(pen, hull.ToArray());
            }
        }

        public static List<Point> Square(List<Point> pts)
        {
            if (pts.Count <= 1) return pts;

            var square = new List<Point>();
            int minX,minY, maxX, maxY;
            minX = int.MaxValue;
            minY = int.MaxValue;
            maxX = int.MinValue;
            maxY = int.MinValue;

            for (int i = 0; i < pts.Count; i++)
            {
                if (pts[i].X<minX) minX = pts[i].X;
                if(pts[i].Y<minY) minY = pts[i].Y;
                if (pts[i].X> maxX)maxX = pts[i].X;
                if(pts[i].Y> maxY) maxY = pts[i].Y;
            }
            int margin = 5;
            square.Add(new Point(minX- margin, maxY+ margin));
            square.Add(new Point(maxX + margin, maxY + margin));
            square.Add(new Point(maxX + margin, minY - margin));
            square.Add(new Point(minX - margin, minY - margin));

            return square;
        }

        // Monotone‐chain convex hull (unchanged)
        public static List<Point> ConvexHull(List<Point> pts)
        {
            if (pts.Count <= 1) return pts;

            // sort by X, then Y
            var sorted = pts.OrderBy(p => p.X)
                            .ThenBy(p => p.Y)
                            .ToList();

            // build lower hull
            var lower = new List<Point>();
            foreach (var p in sorted)
            {
                while (lower.Count >= 2 &&
                       Cross(
                           lower[lower.Count - 2],
                           lower[lower.Count - 1],
                           p
                       ) <= 0)
                {
                    lower.RemoveAt(lower.Count - 1);
                }
                lower.Add(p);
            }

            // build upper hull
            var upper = new List<Point>();
            for (int i = sorted.Count - 1; i >= 0; i--)
            {
                var p = sorted[i];
                while (upper.Count >= 2 &&
                       Cross(
                           upper[upper.Count - 2],
                           upper[upper.Count - 1],
                           p
                       ) <= 0)
                {
                    upper.RemoveAt(upper.Count - 1);
                }
                upper.Add(p);
            }

            // remove last point of each (it's duplicated)
            lower.RemoveAt(lower.Count - 1);
            upper.RemoveAt(upper.Count - 1);

            // concatenate
            lower.AddRange(upper);
            return lower;
        }

        private static long Cross(Point a, Point b, Point c)
        {
            return (b.X - a.X) * (long)(c.Y - a.Y)
                 - (b.Y - a.Y) * (long)(c.X - a.X);
        }

    }
}
