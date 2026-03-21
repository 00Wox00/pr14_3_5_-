namespace pr14._4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.Title = "Выберите файл с информацией о людях";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        listBox1.Items.Clear();
                        string[] lines = File.ReadAllLines(openFileDialog.FileName);
                        List<string> youngPeople = new List<string>();
                        List<string> olderPeople = new List<string>();
                        foreach (string line in lines)
                        {
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                string[] parts = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                                if (parts.Length >= 5)
                                {
                                    string lastName = parts[0];
                                    string firstName = parts[1];
                                    string patronymic = parts[2];
                                    if (int.TryParse(parts[3], out int age))
                                    {
                                        if (double.TryParse(parts[4], out double weight))
                                        {
                                            string personInfo = $"{lastName} {firstName} {patronymic}, {age} лет, вес: {weight} кг";
                                            if (age < 40)
                                            {
                                                youngPeople.Add(personInfo);
                                            }
                                            else
                                            {
                                                olderPeople.Add(personInfo);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        if (youngPeople.Count > 0)
                        {
                            listBox1.Items.Add("младше 40");
                            foreach (string person in youngPeople)
                            {
                                listBox1.Items.Add(person);
                            }
                            listBox1.Items.Add("");
                        }

                        if (olderPeople.Count > 0)
                        {
                            listBox1.Items.Add("cтарше 40");

                            foreach (string person in olderPeople)
                            {
                                listBox1.Items.Add(person);
                            }
                        }
                        if (youngPeople.Count == 0 && olderPeople.Count == 0)
                        {
                            listBox1.Items.Add("В файле некоректные данные");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при чтении файла: {ex.Message}","Ошибка");
                    }
                }
            }
        }
    }
}
