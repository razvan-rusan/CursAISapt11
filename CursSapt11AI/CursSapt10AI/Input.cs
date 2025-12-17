using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursSapt11AI
{
    public class Input
    {
        public int[,] inputValues;
        int outputValues; // <--cate categorii
        int expected;
        public Dictionary<int, string> output = new Dictionary<int, string>();
        public static float cellWidthX, cellWidthY;

        public Input(int rows, int columns, int outputValues)
        {
            this.inputValues = new int[rows, columns];
            this.outputValues = outputValues;
            for (int i=0; i<outputValues; i++)
            {
                output.Add(i, "Category " + i);
            }
        }

        public Input(string path)
        {
            Bitmap t = new Bitmap(Image.FromFile(path));
            inputValues = new int[t.Height, t.Width];
            for (int i = 0; i < t.Height; i++)
            {
                for (int j = 0; j < t.Width; j++)
                {
                    Color c = t.GetPixel(j, i);
                    int gray = (c.R + c.G + c.B) / 3;
                    inputValues[i, j] = gray < 128 ? 1 : 0;
                }
            }
            expected = int.Parse(path.Split('\\')[^2]);
            outputValues = 10;
        }

        public String SaveToString() {
            string t = "";
            for (int i = 0; i < inputValues.GetLength(0); i++)
            {
                for (int j = 0; j < inputValues.GetLength(1); j++)
                {
                    t += inputValues[i, j] + " ";
                }
            }
            t += expected.ToString();
            return t;
        }

        public void CalcDimensions(Graphics handler) {
            cellWidthX = handler.VisibleClipBounds.Width / inputValues.GetLength(1);
            cellWidthY = handler.VisibleClipBounds.Height / inputValues.GetLength(0);
        }

        public void Draw(Graphics handler)
        {
            for (int i=0; i< inputValues.GetLength(0); i++)
            {
                for (int j = 0; j < inputValues.GetLength(1); j++)
                {
                    Brush brush = inputValues[i, j] == 1 ? Brushes.Black : Brushes.White;
                    handler.FillRectangle(brush, j * cellWidthX, i * cellWidthY, cellWidthX, cellWidthY);
                    handler.DrawRectangle(Pens.Gray, j * cellWidthX, i * cellWidthY, cellWidthX, cellWidthY);
                }
            }
        }


    }
}
