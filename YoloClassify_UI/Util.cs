using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TGMT;
using TGMTcs;

namespace YoloClassify
{
    public class Util
    {
        private static Random random = new Random();
        static List<Color> m_colors = new List<Color> {
            Color.FromArgb(214, 40, 40),
            Color.FromArgb(255, 1, 228),
            Color.FromArgb(247, 127, 0),
            Color.FromArgb(255, 169, 221),
            Color.FromArgb(28, 221, 218)};
        static List<Pen> m_pens = new List<Pen>();

        static List<Brush> m_brushes = new List<Brush>();

        //static SolidBrush redBrush = new SolidBrush(Color.FromArgb(255, 1, 228));
        static Font myFont = new Font("Arial", 14);
        static SolidBrush whiteBrush = new SolidBrush(Color.White);

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //public static string GenAnnotationRow(double width, double height, YOLOobject obj)
        //{
        //    double x = obj.rect.X / width;
        //    double y = obj.rect.Y / height;
        //    double w = obj.rect.Width / width;
        //    double h = obj.rect.Height / height;
        //    double cx = x + w / 2;
        //    double cy = y + h / 2;

        //    return obj.classID + " " + cx + " " + cy + " " + w + " " + h;
        //}

        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //public static Bitmap DrawObject(Bitmap bmp, Predicted predicted, int selectedIndex = -1)
        //{
        //    Image image = (Image)bmp;

        //    using (Graphics g = Graphics.FromImage(image))
        //    {               

        //        for (int i = 0; i < predicted.objects.Length; i++)
        //        {
        //            YOLOobject obj = predicted.objects[i];
        //            Rectangle rect = obj.rect;

        //            if(obj.classID >= m_pens.Count)
        //            {
        //                for(int j = m_pens.Count; j <= obj.classID; j++)
        //                {
        //                    int colorIndex = j % m_colors.Count;
        //                    Color c = m_colors[colorIndex];
        //                    //m_colors.Add(c);
        //                    m_pens.Add(new Pen(c, 4));
        //                    m_brushes.Add(new SolidBrush(c));
        //                }
        //            }

        //            if(i == selectedIndex)
        //            {
        //                Pen highlightPen = new Pen(Color.FromArgb(214, 40, 40), 4);
        //                g.DrawRectangle(highlightPen, rect);
        //            }
        //            else
        //            {
        //                Pen p = m_pens[obj.classID];
        //                g.DrawRectangle(p, rect);
        //            }

        //            Brush brush = m_brushes[obj.classID];
        //            string className = obj.className + " " + obj.confident.ToString("N2");
        //            SizeF textSize = g.MeasureString(className, myFont);                    
        //            g.FillRectangle(brush, rect.X - 2, rect.Y - textSize.Height, textSize.Width + 4, textSize.Height);
        //            g.DrawString(className, myFont, whiteBrush, rect.X, rect.Y - textSize.Height);
        //        }
        //    }

        //    return (Bitmap)image;
        //}

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private static Color GenerateRandomColor()
        {
            int r = random.Next(0, 100); // Generates a value between 0 and 255
            int g = random.Next(0, 100);
            int b = random.Next(0, 100);

            return Color.FromArgb(r, g, b);
        }
    }
}
