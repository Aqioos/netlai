using System;
using System.Windows.Forms;

namespace SiPustakkkkkaaaaaaaa.Helpers
{
    public static class FormTransition
    {
        public static void FadeIn(Form form)
        {
            Timer t = new Timer();
            form.Opacity = 0;
            t.Interval = 20;

            t.Tick += (s, e) =>
            {
                if (form.Opacity < 1)
                    form.Opacity += 0.05;
                else
                    t.Stop();
            };

            t.Start();
        }

        public static void FadeOut(Form current, Form next)
        {
            Timer t = new Timer();
            t.Interval = 20;

            t.Tick += (s, e) =>
            {
                if (current.Opacity > 0)
                    current.Opacity -= 0.05;
                else
                {
                    t.Stop();
                    current.Hide();
                    next.Show();
                    FadeIn(next);
                }
            };

            t.Start();
        }
    }
}