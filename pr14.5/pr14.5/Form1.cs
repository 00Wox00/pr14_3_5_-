using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace pr14._5
{
    public partial class Form1 : Form
    {
        private List<string[]> data = new List<string[]>();
        private string file1 = "";
        private string file2 = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void LoadData()
        {
            if (string.IsNullOrEmpty(file1) || string.IsNullOrEmpty(file2))
                return;

            try
            {
                string[] lines1 = File.ReadAllLines(file1);
                string[] lines2 = File.ReadAllLines(file2);

                data.Clear();

                int n = Math.Min(lines1.Length, lines2.Length);

                for (int i = 0; i < n; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines1[i]) || string.IsNullOrWhiteSpace(lines2[i]))
                        continue;

                    string[] fio = lines1[i].Split(' ');
                    string[] av = lines2[i].Split(' ');

                    if (fio.Length >= 3 && av.Length >= 2)
                    {
                        string[] row = new string[5];
                        row[0] = fio[0];
                        row[1] = fio[1];
                        row[2] = fio[2];
                        row[3] = av[0];
                        row[4] = av[1];
                        data.Add(row);
                    }
                }

                listBox1.Items.Clear();

                var sorted = data.OrderBy(x => int.Parse(x[3])).ToList();
                var grouped = sorted.GroupBy(x => char.ToUpper(x[0][0])).OrderBy(g => g.Key);

                foreach (var g in grouped)
                {
                    foreach (var p in g)
                    {
                        string line = p[0] + " " + p[1] + " " + p[2] + " " + p[3] + " " + p[4];
                        listBox1.Items.Add(line);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Выберите файл с ФИО";
            openFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                file1 = openFileDialog1.FileName;
                MessageBox.Show("Файл успешно загружен!");
                LoadData();
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Выберите файл с возрастом и весом";
            openFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                file2 = openFileDialog1.FileName;
                MessageBox.Show("Файл успешно загружен!");
                LoadData();
            }
        }
    }
}
