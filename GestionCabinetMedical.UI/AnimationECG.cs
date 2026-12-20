using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GestionCabinetMedical.UI
{
    public class AnimationECG : Control
    {
        // Timer responsable de l'animation.
        private readonly System.Windows.Forms.Timer timer;

        // Position horizontale du tracé ECG.
        private float deplacement = 0;

        // Vitesse de déplacement du tracé.
        private const float Vitesse = 3.5f;

        public AnimationECG()
        {
            DoubleBuffered = true;
            BackColor = Color.FromArgb(244, 247, 251);

            timer = new System.Windows.Forms.Timer
            {
                Interval = 25
            };

            timer.Tick += (s, e) =>
            {
                deplacement += Vitesse;

                if (deplacement > Width)
                    deplacement = 0;

                Invalidate();
            };

            timer.Start();
        }

        // Dessine l'animation ECG.
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int milieu = Height / 2;

            // Dessine une ligne horizontale discrète.
            using (Pen ligneFond = new Pen(
                Color.FromArgb(215, 225, 230), 1F))
            {
                g.DrawLine(
                    ligneFond,
                    0,
                    milieu,
                    Width,
                    milieu);
            }

            // Points du tracé ECG.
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

            // Décalage horizontal du tracé.
            PointF[] pointsAnimes = new PointF[points.Length];

            for (int i = 0; i < points.Length; i++)
            {
                pointsAnimes[i] = new PointF(
                    points[i].X - deplacement,
                    points[i].Y);
            }

            // Dessine le tracé avec un effet lumineux.
            using (Pen ligneLumineuse = new Pen(
                Color.FromArgb(70, 28, 150, 125), 8F))
            using (Pen lignePrincipale = new Pen(
                Color.FromArgb(28, 150, 125), 3F))
            {
                ligneLumineuse.StartCap = LineCap.Round;
                ligneLumineuse.EndCap = LineCap.Round;

                lignePrincipale.StartCap = LineCap.Round;
                lignePrincipale.EndCap = LineCap.Round;

                g.DrawLines(ligneLumineuse, pointsAnimes);
                g.DrawLines(lignePrincipale, pointsAnimes);
            }

            // Petit point lumineux qui accompagne le mouvement.
            using (Brush pinceauPoint = new SolidBrush(
                Color.FromArgb(28, 150, 125)))
            {
                g.FillEllipse(
                    pinceauPoint,
                    Width - deplacement - 5,
                    milieu - 5,
                    10,
                    10);
            }

            // Message sous l'animation.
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
                    milieu + 100);
            }
        }

        // Arrête et libère le timer à la fermeture du contrôle.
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
