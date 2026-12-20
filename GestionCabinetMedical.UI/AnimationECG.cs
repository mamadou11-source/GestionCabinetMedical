using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GestionCabinetMedical.UI
{
    public class AnimationECG : Control
    {
        private readonly System.Windows.Forms.Timer timer;
        private float deplacement = 0;

        public AnimationECG()
        {
            DoubleBuffered = true;
            BackColor = Color.FromArgb(244, 247, 251);

            timer = new System.Windows.Forms.Timer
            {
                Interval = 30
            };

            timer.Tick += (s, e) =>
            {
                deplacement += 3;

                if (deplacement > Width)
                    deplacement = 0;

                Invalidate();
            };

            timer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int milieu = Height / 2;

            using (Pen ligne = new Pen(
                Color.FromArgb(28, 150, 125), 3F))
            {
                ligne.StartCap = LineCap.Round;
                ligne.EndCap = LineCap.Round;

                PointF[] points =
                {
                    new PointF(0, milieu),
                    new PointF(Width * 0.15f, milieu),
                    new PointF(Width * 0.20f, milieu - 8),
                    new PointF(Width * 0.25f, milieu + 8),
                    new PointF(Width * 0.30f, milieu),
                    new PointF(Width * 0.42f, milieu),
                    new PointF(Width * 0.47f, milieu - 55),
                    new PointF(Width * 0.52f, milieu + 65),
                    new PointF(Width * 0.57f, milieu - 15),
                    new PointF(Width * 0.62f, milieu),
                    new PointF(Width, milieu)
                };

                g.DrawLines(ligne, points);
            }

            using (Font police = new Font(
                "Segoe UI", 18F, FontStyle.Bold))
            using (Brush pinceau = new SolidBrush(
                Color.FromArgb(20, 35, 60)))
            {
                string message = "Votre santé, notre priorité";

                SizeF taille = g.MeasureString(message, police);

                g.DrawString(
                    message,
                    police,
                    pinceau,
                    (Width - taille.Width) / 2,
                    milieu + 90);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer.Stop();
                timer.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}