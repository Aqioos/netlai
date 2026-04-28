using System;
using System.Drawing;
using System.Windows.Forms;

namespace SiPustakkkkkaaaaaaaa.Helpers
{
    public class RippleButton : Button
    {
        private Timer rippleTimer = new Timer();
        private int rippleSize = 0;
        private Point ripplePoint;

        public RippleButton()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.BackColor = Color.White;

            rippleTimer.Interval = 15;
            rippleTimer.Tick += RippleTimer_Tick;
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            ripplePoint = mevent.Location;
            rippleSize = 0;
            rippleTimer.Start();
            base.OnMouseDown(mevent);
        }

        private void RippleTimer_Tick(object sender, EventArgs e)
        {
            rippleSize += 20;
            if (rippleSize > this.Width * 2)
                rippleTimer.Stop();

            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);

            if (rippleSize > 0)
            {
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(50, Color.Gray)))
                {
                    pevent.Graphics.FillEllipse(
                        brush,
                        ripplePoint.X - rippleSize / 2,
                        ripplePoint.Y - rippleSize / 2,
                        rippleSize,
                        rippleSize);
                }
            }
        }
    }
}