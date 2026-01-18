using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// 2D Rotation With Clockwise
namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private PointF[] originalPoints =
        {
            new PointF(300, 100),
            new PointF(400, 100),
            new PointF(350, 200)
        };

        private PointF[] rotatedPoints = new PointF[3];

        private float angle = 45 * (float)Math.PI / 180; 
        private float centerX = 350;
        private float centerY = 150;

        public Form1()
        {
            InitializeComponent();
        }

        //rotation with clockwise
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            using (Pen pen1 = new Pen(Color.Black))
            using (Pen pen2 = new Pen(Color.Blue))
            {
                // Draw original shape
                g.DrawPolygon(pen1, originalPoints);

                // Rotate clockwise around center
                for (int i = 0; i < originalPoints.Length; i++)
                {
                    float x = originalPoints[i].X - centerX;
                    float y = originalPoints[i].Y - centerY;

                    float newX = (float)(x * Math.Cos(angle) + y * Math.Sin(angle));
                    float newY = (float)(-x * Math.Sin(angle) + y * Math.Cos(angle));

                    rotatedPoints[i] = new PointF(newX + centerX, newY + centerY);
                }

                // Draw rotated shape
                g.DrawPolygon(pen2, rotatedPoints);
            }
        }
    }
}

