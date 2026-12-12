using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HastaneOtomosyanu
{
    public static class ButonStil
    {
        public static void Uygula(Control anaKontrol, int ovalYaricap = 16)
        {
            foreach (Control c in anaKontrol.Controls)
            {
                // 1. BUTONLAR (Oval Köşeli ve Gri Temalı)
                if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;

                    if (!btn.Text.Contains(".00"))
                    {
                        btn.BackColor = Color.FromArgb(95, 99, 104);
                        btn.ForeColor = Color.White;
                        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(128, 134, 139);
                        btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 64, 67);
                    }

                    GraphicsPath path = new GraphicsPath();
                    int r = ovalYaricap;
                    path.AddArc(0, 0, r, r, 180, 90);
                    path.AddArc(btn.Width - r, 0, r, r, 270, 90);
                    path.AddArc(btn.Width - r, btn.Height - r, r, r, 0, 90);
                    path.AddArc(0, btn.Height - r, r, r, 90, 90);
                    path.CloseAllFigures();
                    btn.Region = new Region(path);
                }

                // 2. LABELLAR (Yeri ve arka planı aynı kalır, sadece yazı kalın ve belirgin olur)
                else if (c is Label lbl)
                {
                    // Alttaki kırmızı şeritteki imzaya dokunma
                    if (lbl.Text.Contains("24.11.2026")) continue;

                    if (lbl.Text.Contains("DOĞUŞ HASTANESİ"))
                    {
                        lbl.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
                        lbl.ForeColor = Color.Black;
                    }
                    else if (lbl.Text.Contains("SAYFASI") || lbl.Text.Contains("SİSTEMİ") || lbl.Text.Contains("PANELİ"))
                    {
                        lbl.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
                        lbl.ForeColor = Color.Black;
                    }
                    else
                    {
                        lbl.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                        lbl.ForeColor = Color.Black;
                    }
                }

                // 3. YAZI KUTULARI
                else if (c is TextBox txt)
                {
                    txt.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }

                if (c.HasChildren)
                {
                    Uygula(c, ovalYaricap);
                }
            }
        }
    }
}