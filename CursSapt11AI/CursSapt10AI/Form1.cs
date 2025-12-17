using System.Windows.Markup;
using System.IO;

namespace CursSapt11AI
{
    public partial class Form1 : Form
    {
        Graphics g;
        Bitmap b;
        Input demo;
        Random rng = new Random();
        string buf = "";
        TextWriter writer;
        List<string> epoch = new List<string>();
        List<Bitmap> epochBitmaps = new List<Bitmap>();
        List<int> epochCategories = new List<int>();
        public Form1()
        {
            InitializeComponent();
            b = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(b);
            demo = new Input(28, 28, 10);
            demo.CalcDimensions(g);
            demo.Draw(g);
            pictureBox1.Image = b;
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (string s in demo.output.Values)
            {
                comboBox1.Items.Add(s);
            }

            for (int i = 0; i < 10; i++)
            {
                string[] filePaths = Directory.GetFiles("C:\\Users\\razvan\\Downloads\\archive (1)\\mnist_png\\train\\" + i.ToString());
                int[] picked = new int[filePaths.Length];
                for (int j = 0; j < filePaths.Length; j++)
                {
                    picked[j] = j;
                }
                for (int j = 0; j < filePaths.Length; j++)
                {
                    int k = rng.Next(0, filePaths.Length);
                    int temp = picked[j];
                    picked[j] = picked[k];
                    picked[k] = temp;
                }
                for (int j = 0; j < 10; j++)
                {
                    epoch.Add(filePaths[picked[j]]);
                }
            }
            writer = new StreamWriter(@"../../Epoch.txt");
            foreach (string s in epoch)
            {
                writer.WriteLine(s);
            }
            writer.Close();
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            PointF t = pictureBox1.PointToClient(MousePosition);
            t.X = (int)(t.X / Input.cellWidthX);
            t.Y = (int)(t.Y / Input.cellWidthY);
            if (demo.inputValues[(int)t.Y, (int)t.X] != 0) { demo.inputValues[(int)t.Y, (int)t.X] = 0; }
            else { demo.inputValues[(int)t.Y, (int)t.X] = 1; }
            demo.Draw(g);
            pictureBox1.Image = b;
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            PointF t = pictureBox1.PointToClient(MousePosition);
            t.X = (int)(t.X / Input.cellWidthX);
            t.Y = (int)(t.Y / Input.cellWidthY);
            label1.Text = "rows: " + t.Y + " columns: " + t.X;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string t = "";
            for (int i = 0; i < demo.inputValues.GetLength(0); i++)
            {
                for (int j = 0; j < demo.inputValues.GetLength(1); j++)
                {
                    t += demo.inputValues[i, j] + " ";
                }
            }
            t += comboBox1.SelectedIndex.ToString();
            MessageBox.Show(t);
        }

        //static public string root = ""
        private void import(string fileName)
        {
            Bitmap t = new Bitmap(Image.FromFile(fileName));
            pictureBox2.Image = t;
            for (int i = 0; i < 28; i++)
            {
                for (int j = 0; j < 28; j++)
                {
                    Color c = t.GetPixel(i, j);
                    if (c.R <= 125 && c.G <= 125 && c.B <= 125)
                    {
                        demo.inputValues[j, i] = 0;
                    }
                    else
                    {
                        demo.inputValues[j, i] = 1;
                    }

                    listBox1.Items.Add($"Pixel at ({i},{j}): R={c.R}, G={c.G}, B={c.B}");
                }
            }
            comboBox1.SelectedIndex = 5;
            demo.Draw(g);
            pictureBox1.Image = b;
        }

        private void import2(string fileName)
        {
            Bitmap t = new Bitmap(Image.FromFile(fileName));
            epochBitmaps.Add(t);
            epochCategories.Add(int.Parse(fileName.Split('\\')[^2]));
        }

        private void saveEpoch()
        {
            TextWriter writer = new StreamWriter(@"../../EpochBitmapData.txt");
            foreach (Bitmap b in epochBitmaps)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    b.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    byte[] imageBytes = ms.ToArray();
                    string base64String = Convert.ToBase64String(imageBytes);
                    writer.WriteLine(base64String);
                }
            }
            writer.Close();
        }

        private void loadBitmaps()
        {
            string buf = "";
            TextReader load = new StreamReader(@"../../Epoch.txt");
            TextWriter save = new StreamWriter(@"../../EpochData2.txt");
            while ((buf = load.ReadLine()) != null)
            {
                Input i = new Input(buf);
                save.WriteLine(i.SaveToString());
            }
            load.Close();
            save.Close();
        }

        private void loadEpoch()
        {
            TextReader reader = new StreamReader(@"../../EpochBitmapData.txt");
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string base64String = reader.ReadLine();
                byte[] imageBytes = Convert.FromBase64String(base64String);
                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    Bitmap bitmap = new Bitmap(ms);
                    epochBitmaps.Add(bitmap);
                }
            }
            //
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            //foreach (string s in epoch)
            //{
            //    import2(s);
            //    //writer.WriteLine(s);
            //}
            //saveEpoch();
            loadEpoch();
            Console.WriteLine("Done");
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            string filePath = openFileDialog1.FileName;
            import(filePath);
            string[] data = filePath.Split('\\');
            int category = int.Parse(data[^2]);
            comboBox1.SelectedIndex = category;
            //MessageBox.Show(filePath+ " " +category.ToString());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            loadBitmaps();

        }
    }
}
