namespace pr14._3
{
    public partial class Form1 : Form
    {
        Queue<int> queue = new Queue<int>();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите число!");
                return;
            }
            if (!int.TryParse(textBox1.Text, out int n))
            {
                MessageBox.Show("Введите корректное число!");
                return;
            }
            if (n > 0)
            {
                for (int i = 1; i <= n; i++)
                {
                    queue.Enqueue(i);
                }
                listBox1.Items.Clear();
                foreach (int item in queue)
                {
                    listBox1.Items.Add(item);
                }
            }
            else
            {
                MessageBox.Show("Нельзя добавить отрицательное число!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (queue.Count > 0)
            {
                int num = queue.Dequeue();
                listBox2.Items.Add(num);
                listBox1.Items.Clear();
                foreach (int item in queue)
                {
                    listBox1.Items.Add(item);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox2.Items.Clear();
        }
    }
}
