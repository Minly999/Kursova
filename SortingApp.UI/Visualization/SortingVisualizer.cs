using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;

namespace SortingApp.UI.Visualization
{
    public static class SortingVisualizer
    {
        /// <summary>
        /// Draws the array as a bar chart on the provided Graphics context.
        /// </summary>
        public static void DrawArray(Graphics g, int width, int height, int[] array, bool isTruncated = false)
        {
            g.Clear(Color.White);

            if (array == null || array.Length == 0)
                return;

            int n = array.Length;

            float gapWidth = isTruncated ? 40f : 0f;
            float effectiveWidth = width - gapWidth;
            float barWidth = effectiveWidth / n;

            int maxAbs = array.Select(Math.Abs).Max();
            if (maxAbs == 0) maxAbs = 1;

            float centerY = height / 2f;
            float scaleY = centerY / maxAbs;

            using (Brush positiveBrush = new SolidBrush(Color.SteelBlue))
            using (Brush negativeBrush = new SolidBrush(Color.IndianRed))
            using (Pen axisPen = new Pen(Color.Black, 1))
            {
                g.DrawLine(axisPen, 0, centerY, width, centerY);

                for (int i = 0; i < n; i++)
                {
                    float barHeight = Math.Abs(array[i]) * scaleY;

                    float x = i * barWidth;
                    if (isTruncated && i >= 50)
                    {
                        x += gapWidth;
                    }

                    float y = array[i] >= 0 ? centerY - barHeight : centerY;

                    Brush currentBrush = array[i] >= 0 ? positiveBrush : negativeBrush;
                    float widthWithGap = barWidth > 2 ? barWidth - 1 : barWidth;

                    g.FillRectangle(currentBrush, x, y, widthWithGap, barHeight);
                }
            }

            if (isTruncated)
            {
                using (Pen dashedPen = new Pen(Color.DimGray, 2) { DashStyle = DashStyle.Dash })
                using (Brush textBrush = new SolidBrush(Color.DimGray))
                using (Font font = new Font("Segoe UI", 10, FontStyle.Bold))
                {
                    float centerX = width / 2f;

                    g.DrawLine(dashedPen, centerX - (gapWidth / 2), 10, centerX - (gapWidth / 2), height - 10);
                    g.DrawLine(dashedPen, centerX + (gapWidth / 2), 10, centerX + (gapWidth / 2), height - 10);

                    var label = "...";
                    var textSize = g.MeasureString(label, font);
                    g.DrawString(label, font, textBrush, centerX - (textSize.Width / 2), 170);
                }
            }
        }
    }
}