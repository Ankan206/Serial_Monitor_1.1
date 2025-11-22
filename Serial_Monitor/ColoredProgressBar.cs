using System;
using System.Drawing;
using System.Windows.Forms;

namespace Serial_Monitor
{
    public class ColoredProgressBar : ProgressBar
    {
        public ColoredProgressBar()
        {
            this.SetStyle(ControlStyles.UserPaint, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Rectangle rect = e.ClipRectangle;

            if (Maximum == 0)
            {
                e.Graphics.DrawRectangle(Pens.Gray, rect);
                return;
            }

            ProgressBarRenderer.DrawHorizontalBar(e.Graphics, rect);
            rect.Inflate(-3, -3);

            if (Value > 0)
            {
                double percent = (double)Value / Maximum;

                Rectangle fill = new Rectangle(
                    rect.X,
                    rect.Y,
                    (int)(rect.Width * percent),
                    rect.Height
                );

                Color barColor = Color.LimeGreen;
                if (Value > 70) barColor = Color.Orange;
                if (Value > 90) barColor = Color.Red;

                using (SolidBrush brush = new SolidBrush(barColor))
                    e.Graphics.FillRectangle(brush, fill);
            }
        }
    }
}
