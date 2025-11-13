using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;
<<<<<<< HEAD
using System.Numerics;
using System.Text.Json;
using System.Printing;
=======
>>>>>>> 286057ae2e26ffbe2ad59413064300eb1ccd7608

namespace pract7
{
    public class Pacient
    {
<<<<<<< HEAD
        public string IdP { get; set; }
        public string NameP { get; set; }
        public string LastNameP { get; set; }
        public string MiddleNameP { get; set; }
        public string BirthdayP { get; set; }
        public string LastAppointmentP { get; set; }
        public string LastDoctorP { get; set; }
        public string DiagnosisP { get; set; }
        public string RecomendationsP { get; set; }
        public List<string> pacients = new List<string>();
        public List<string> listId = new List<string>();
        public void Edit(Pacient pacient, TextBox inputId)
        {
            if (string.IsNullOrEmpty(inputId.Text))
            {
                MessageBox.Show("Введите ID пациента");
                return;
            }

            string fileName = inputId.Text + ".txt";
            string filePath = Path.Combine(@"C:\Users\User\Desktop\отчеты\pract7\bin\Debug\net8.0-windows", fileName);

            if (File.Exists(filePath))
            {
                    Pacient updatedPacient = new Pacient
                    {
                        IdP = this.IdP,
                        NameP = this.NameP,
                        LastNameP = this.LastNameP,
                        MiddleNameP = this.MiddleNameP,
                        BirthdayP = this.BirthdayP,
                        LastAppointmentP = this.LastAppointmentP,
                        LastDoctorP = this.LastDoctorP,
                        DiagnosisP = this.DiagnosisP,
                        RecomendationsP = this.RecomendationsP
                    };

                    var json = JsonSerializer.Serialize(updatedPacient);
                    File.WriteAllText(filePath, json);

                    MessageBox.Show("Данные пациента успешно обновлены!");
            }
            else
            {
                MessageBox.Show("Файл пациента не найден");
            }
        }
        public void Clear(Pacient pacient, TextBox inputId)
        {
            string fileName = inputId.Text + ".txt";
            string filePath = Path.Combine(@"C:\Users\User\Desktop\отчеты\pract7\bin\Debug\net8.0-windows", fileName);

            if (File.Exists(filePath))
            {
                var userJson = File.ReadAllText(filePath);
                Pacient foundPacient = JsonSerializer.Deserialize<Pacient>(userJson);
                this.IdP = foundPacient.IdP;
                this.NameP = foundPacient.NameP;
                this.LastNameP = foundPacient.LastNameP;
                this.MiddleNameP = foundPacient.MiddleNameP;
                this.BirthdayP = foundPacient.BirthdayP;
                this.LastAppointmentP = foundPacient.LastAppointmentP;
                this.LastDoctorP = foundPacient.LastDoctorP;
                this.DiagnosisP = foundPacient.DiagnosisP;
                this.RecomendationsP = foundPacient.RecomendationsP;

                MessageBox.Show("Данные сброшены");
            }
            else
            {
                MessageBox.Show("Файл не найден");
            }
        }
        public void Search(Pacient pacient, TextBox inputId)
        {
            string[] files = Directory.GetFiles(@"C:\Users\User\Desktop\отчеты\pract7\bin\Debug\net8.0-windows", "*.txt");
=======
        public string Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Birthday { get; set; }
        public string LastAppointment { get; set; }
        public string LastDoctor { get; set; }
        public string Diagnosis { get; set; }
        public string Recomendations { get; set; }
        public List<string> pacients = new List<string>();
        public void Search(Pacient pacient, TextBox inputId)
        {
            string[] files = Directory.GetFiles("C:\\Users\\st310-06\\Desktop\\Сагутдинова\\pract7\\bin\\Debug\\net8.0-windows", "*.txt");
>>>>>>> 286057ae2e26ffbe2ad59413064300eb1ccd7608
            for (int j = 0; j < files.Length; j++)
            {
                string temp = Path.GetFileName(files[j]);
                pacients.Add(temp);
            }
            for (int i = 0; i < files.Length; i++)
            {
                string input = inputId.Text + ".txt";
                if (pacients.Contains(input))
                {
                    MessageBox.Show("Пациент найден!");
<<<<<<< HEAD
                    var userJson = File.ReadAllText($"{inputId.Text}.txt");
                    Pacient foundPacient = JsonSerializer.Deserialize<Pacient>(userJson);
                    this.IdP = foundPacient.IdP;
                    this.NameP = foundPacient.NameP;
                    this.LastNameP = foundPacient.LastNameP;
                    this.MiddleNameP = foundPacient.MiddleNameP;
                    this.BirthdayP = foundPacient.BirthdayP;
                    this.LastAppointmentP = foundPacient.LastAppointmentP;
                    this.LastDoctorP = foundPacient.LastDoctorP;
                    this.DiagnosisP = foundPacient.DiagnosisP;
                    this.RecomendationsP = foundPacient.RecomendationsP;
=======
>>>>>>> 286057ae2e26ffbe2ad59413064300eb1ccd7608
                    break;
                }
                else if (pacients.Contains(input) && i == files.Length - 1)
                {
                    MessageBox.Show("Пациент найден!");
                    break;

                }
                else
                {
                    MessageBox.Show("Такого пациента нет");
                    break;
                }
            }
        }
<<<<<<< HEAD
        public void Save(Pacient pacient)
        {
            var json = JsonSerializer.Serialize(pacient);
            File.WriteAllText($"P_{pacient.IdP}.txt", json);
        }
        public void GenerateId(Pacient pacient)
        {
            listId.Clear();
            Random rand = new Random();
            string[] all = Directory.GetFiles(@"C:\Users\User\Desktop\отчеты\pract7\bin\Debug\net8.0-windows", "*.txt", SearchOption.TopDirectoryOnly);
            pacient.IdP = "";
            for (int i = 0; i < 5; i++)
            {
                pacient.IdP += rand.Next(0, 9);
            }
            for (int i = 0; i < all.Length; i++)
            {
                if (!(all.Contains(pacient.IdP)))
                {
                    Save(pacient);
                }
            }
        }
=======

>>>>>>> 286057ae2e26ffbe2ad59413064300eb1ccd7608
    }
}
