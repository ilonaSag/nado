using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pract7
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
<<<<<<< HEAD
        public int DoctorsCount { get; set; }
        public int PaсientsCount { get; set; }
        public List<int> listId = new List<int>();
        public Doctor doctor = new();
=======
        public List<int> listId = new List<int>();
        public Doctor doctor;
>>>>>>> 286057ae2e26ffbe2ad59413064300eb1ccd7608
        public Pacient pacient;
        public MainWindow()
        {
            doctor = new Doctor();
            pacient = new Pacient();
            InitializeComponent();
            OnePanel.DataContext = doctor;
            ThreePanel.DataContext = pacient;
<<<<<<< HEAD
            TwoPanel.DataContext = pacient;
            TwoPanel.IsEnabled = false;
            ThreePanel.IsEnabled = false;
            Update();
            this.DataContext = this;
        }
        public void Update()
        {
            string path = @"C:\Users\User\Desktop\отчеты\pract7\bin\Debug\net8.0-windows";

            if (Directory.Exists(path))
            {
                string[] doctorFiles = Directory.GetFiles(path, "D_*.txt");
                DoctorsCount = doctorFiles.Length;
                string[] paсientFiles = Directory.GetFiles(path, "P_*.txt");
                PaсientsCount = paсientFiles.Length;
            }
        }
=======
        }

>>>>>>> 286057ae2e26ffbe2ad59413064300eb1ccd7608
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!(Name.Text == "" || LastName.Text == "" || MiddleName.Text == "" || Special.Text == "" || Password.Text == "" || ReturnPassword.Text == ""))
            {
                if (Password.Text == ReturnPassword.Text)
                {
                    GenerateId(doctor);
                    MessageBox.Show("Вы зарегистрированы!");
                }
                else
                    MessageBox.Show("Пароли не совпадают");
            }
            else
            {
                MessageBox.Show("Заполните все поля");
            }
        }
        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            if (!(inputBox.Text == "" || inputId.Text == ""))
            {
                Clear(RegPanel);
<<<<<<< HEAD
                string[] all = Directory.GetFiles(@"C:\Users\User\Desktop\отчеты\pract7\bin\Debug\net8.0-windows", "*.txt", SearchOption.TopDirectoryOnly);
=======
                string[] all = Directory.GetFiles(@"C:\Users\User\Desktop\pract7\bin\Debug\net8.0-windows", "*.txt", SearchOption.TopDirectoryOnly);
>>>>>>> 286057ae2e26ffbe2ad59413064300eb1ccd7608
                for (int i = 0; i < all.Length; i++)
                {
                    string temp = System.IO.Path.GetFileName(all[i]);
                    if (temp.Contains(doctor.Id))
                    {
<<<<<<< HEAD
                        var userJson = File.ReadAllText($"{doctor.Id}.txt");
=======
                        var userJson = File.ReadAllText($"D_{doctor.Id}.txt");
>>>>>>> 286057ae2e26ffbe2ad59413064300eb1ccd7608
                        doctor = JsonSerializer.Deserialize<Doctor>(userJson);
                        int input = int.Parse(inputBox.Text);
                        if (input == doctor.Password)
                        {

<<<<<<< HEAD
                            MessageBox.Show("Вы вошли!");
                            OnePanel.DataContext = doctor;
                            Clear(RegPanel);
                            TwoPanel.IsEnabled = true;
                            ThreePanel.IsEnabled = true;
=======
                            MessageBox.Show("Вы вошли!"+doctor.Id);
                            DataContext = doctor;
                            Clear(RegPanel);
>>>>>>> 286057ae2e26ffbe2ad59413064300eb1ccd7608
                            break;
                        }
                        else
                        {
                            MessageBox.Show("Неверный пароль");
                            break;
                        }
                    }
<<<<<<< HEAD
                    else if (!(temp.Contains(doctor.Id)) && i == all.Length - 1)
=======
                    if (!(temp.Contains(doctor.Id)) && i == all.Length - 1)
>>>>>>> 286057ae2e26ffbe2ad59413064300eb1ccd7608
                    {
                        MessageBox.Show("Неверный id");
                        break;
                    }
                }
            }
            else
                MessageBox.Show("Заполните все поля");
            
        }
<<<<<<< HEAD
        public void Reset(StackPanel panel, StackPanel panel2)
        {
            foreach (TextBox textBox in panel.Children.OfType<TextBox>())
                textBox.Clear();
            foreach (TextBlock textBlock in panel2.Children.OfType<TextBlock>())
                textBlock.Text="";

        }
=======
>>>>>>> 286057ae2e26ffbe2ad59413064300eb1ccd7608
        public void Clear(StackPanel panel)
        {
            foreach (TextBox textBox in panel.Children.OfType<TextBox>())
                textBox.Clear();
        }
        public void Save(Doctor doctor)
        {
            var json = JsonSerializer.Serialize(doctor);
<<<<<<< HEAD
=======
            string folderPath = @"..\Doctor";
            string filePath = System.IO.Path.Combine(folderPath, "doc.txt");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
>>>>>>> 286057ae2e26ffbe2ad59413064300eb1ccd7608
            File.WriteAllText($"D_{doctor.Id}.txt", json);
        }
        public void GenerateId(Doctor doctor)
        {
            listId.Clear();
            Random rand = new Random();
<<<<<<< HEAD
            string[] all = Directory.GetFiles(@"C:\Users\User\Desktop\отчеты\pract7\bin\Debug\net8.0-windows", "*.txt", SearchOption.TopDirectoryOnly);
=======
            string[] all = Directory.GetFiles(@"C:\Users\User\Desktop\pract7\bin\Debug\net8.0-windows", "*.txt", SearchOption.TopDirectoryOnly);
>>>>>>> 286057ae2e26ffbe2ad59413064300eb1ccd7608
            doctor.Id = "";
            for (int i = 0; i < 5; i++) {
                doctor.Id += rand.Next(0, 9);
            }
            for (int i = 0; i < all.Length; i++) {
                if (!(all.Contains(doctor.Id)))
                {
                    Save(doctor);
                }
            }
            
        }

        private void Button2_Click(object sender, RoutedEventArgs e)
        {
<<<<<<< HEAD
            pacient.Search(pacient, inputId2);
            
            TwoPanel.DataContext = null;
            TwoPanel.DataContext = pacient;
            box.Text = pacient.NameP;
            lastBox.Text = pacient.LastNameP;
            middleBox.Text = pacient.MiddleNameP;
            birBox.Text = pacient.BirthdayP;
        }

        private void ButtonAddP_Click(object sender, RoutedEventArgs e)
        {
            
            if (!(NameP.Text == "" || LastNameP.Text == "" || MiddleNameP.Text == "" || BirthdayP.Text == "" || DateP.Text == "" || DoctorP.Text == "" || DiagnosisP.Text == "" || RecP.Text == ""))
            {
                pacient.GenerateId(pacient);
                MessageBox.Show("Пользователь добавлен!");
                Update();
            }
            else
            {
                MessageBox.Show("Заполните все поля");
            }
        }

        private void ButtonClear_Click(object sender, RoutedEventArgs e)
        {
            pacient.Clear(pacient, inputId2);

            box.Text = pacient.NameP;
            lastBox.Text = pacient.LastNameP;
            middleBox.Text = pacient.MiddleNameP;
            birBox.Text = pacient.BirthdayP;
        }

        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            pacient.Edit(pacient, inputId2);
        }

        private void inputId2_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            //pacient.SearchId(pacient, searchId);
            //ThreePanel.DataContext = null;
            //ThreePanel.DataContext = pacient;
=======
            pacient.Search(pacient, inputId);

>>>>>>> 286057ae2e26ffbe2ad59413064300eb1ccd7608
        }
    }
}