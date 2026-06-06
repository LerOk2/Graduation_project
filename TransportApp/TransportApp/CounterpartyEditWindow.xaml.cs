using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using TransportApp.Models;
using System.Windows.Data;

namespace TransportApp.Views
{
    public partial class CounterpartyEditWindow : Window
    {
        public Counterparty Counterparty { get; set; }

        public CounterpartyEditWindow(Counterparty counterparty)
        {
            InitializeComponent();
            Counterparty = counterparty ?? throw new ArgumentNullException(nameof(counterparty));
            DataContext = Counterparty;



            LoadSpecificFields();
        }

        private void LoadSpecificFields()
        {
            SpecificFieldsPanel.Children.Clear();

            if (Counterparty.type == "Физ")
            {
                AddField("ФИО:", "fullname", Counterparty.fullname);
                AddField("Паспорт:", "passportnumber", Counterparty.passportnumber);
                AddField("Кем выдан:", "passportissuedby", Counterparty.passportissuedby);
                AddDateField("Дата выдачи:", "passportissueddate", Counterparty.passportissueddate);
                AddDateField("Дата рождения:", "birthdate", Counterparty.birthdate);
                AddField("Прописка:", "regestration_adress", Counterparty.regestration_adress);
            }
            else if (Counterparty.type == "Юр")
            {
                AddField("Организация:", "organizationname", Counterparty.organizationname);
                AddField("УНП:", "unp", Counterparty.unp);
                AddField("Юр. адрес:", "legaladdress", Counterparty.legaladdress);
                AddField("Контактное лицо:", "contactperson", Counterparty.contactperson);
                AddField("№ договора:", "contractnumber", Counterparty.contractnumber);
            }
        }

        private void AddField(string label, string propertyName, string value)
        {
            var row = SpecificFieldsPanel.Children.Count;

            var tb = new TextBlock
            {
                Text = label,
                Margin = new Thickness(0, 8, 10, 8),
                VerticalAlignment = VerticalAlignment.Center,
                FontWeight = FontWeights.Medium
            };

            var textBox = new TextBox
            {
                Margin = new Thickness(5),
                Padding = new Thickness(5),
                Text = value ?? ""
            };
            textBox.SetBinding(TextBox.TextProperty, new Binding(propertyName) { UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });

            // Сохраняем имя свойства для валидации
            textBox.Tag = propertyName;

            var stackPanel = new StackPanel { Orientation = Orientation.Horizontal };
            stackPanel.Children.Add(tb);
            stackPanel.Children.Add(textBox);

            SpecificFieldsPanel.Children.Add(stackPanel);
        }

        private void AddDateField(string label, string propertyName, DateOnly? value)
        {
            var row = SpecificFieldsPanel.Children.Count;

            var tb = new TextBlock
            {
                Text = label,
                Margin = new Thickness(0, 8, 10, 8),
                VerticalAlignment = VerticalAlignment.Center,
                FontWeight = FontWeights.Medium
            };

            var datePicker = new DatePicker
            {
                Margin = new Thickness(5),
                Padding = new Thickness(5),
                SelectedDate = value.HasValue
                    ? new DateTime(value.Value.Year, value.Value.Month, value.Value.Day)
                    : (DateTime?)null
            };
            datePicker.SetBinding(DatePicker.SelectedDateProperty, new Binding(propertyName)
            {
                Converter = new DateOnlyConverter(),
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });

            datePicker.Tag = propertyName;

            var stackPanel = new StackPanel { Orientation = Orientation.Horizontal };
            stackPanel.Children.Add(tb);
            stackPanel.Children.Add(datePicker);

            SpecificFieldsPanel.Children.Add(stackPanel);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Принудительно обновляем привязки перед валидацией
            this.DataContext = null;
            this.DataContext = Counterparty;

            if (!ValidateForm())
                return;

            DialogResult = true;
            Close();
        }

        private bool ValidateForm()
        {
            // Общие проверки
            if (string.IsNullOrWhiteSpace(Counterparty.phone) || !IsValidPhone(Counterparty.phone))
            {
                MessageBox.Show("Введите корректный номер телефона (например: +375291234567).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(Counterparty.email) || !IsValidEmail(Counterparty.email))
            {
                MessageBox.Show("Введите корректный Email.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (Counterparty.type == "Физ")
                return ValidateIndividual();
            else if (Counterparty.type == "Юр")
                return ValidateOrganization();

            return true;
        }

        private bool ValidateIndividual()
        {
            if (string.IsNullOrWhiteSpace(Counterparty.fullname) || !IsValidFullName(Counterparty.fullname))
            {
                MessageBox.Show("Введите корректное ФИО (минимум имя и фамилия, только буквы, пробелы и дефисы).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(Counterparty.passportnumber) || !IsValidPassportNumber(Counterparty.passportnumber))
            {
                MessageBox.Show("Введите корректный номер паспорта (например, AB1234567 для Беларуси (Кириллица)).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(Counterparty.passportissuedby))
            {
                MessageBox.Show("Введите орган, выдавший паспорт.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!Counterparty.passportissueddate.HasValue || !Counterparty.birthdate.HasValue)
            {
                MessageBox.Show("Выберите даты выдачи паспорта и рождения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            var issueDate = new DateTime(Counterparty.passportissueddate.Value.Year, Counterparty.passportissueddate.Value.Month, Counterparty.passportissueddate.Value.Day);
            var birthDate = new DateTime(Counterparty.birthdate.Value.Year, Counterparty.birthdate.Value.Month, Counterparty.birthdate.Value.Day);

            if (issueDate < birthDate.AddYears(14))
            {
                MessageBox.Show("Паспорт не может быть выдан раньше 14 лет с даты рождения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (issueDate > DateTime.Now.Date)
            {
                MessageBox.Show("Дата выдачи паспорта не может быть в будущем.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(Counterparty.regestration_adress))
            {
                MessageBox.Show("Введите адрес прописки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private bool ValidateOrganization()
        {
            if (string.IsNullOrWhiteSpace(Counterparty.organizationname))
            {
                MessageBox.Show("Введите название организации.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(Counterparty.unp) || !IsValidUNP(Counterparty.unp))
            {
                MessageBox.Show("Введите корректный УНП (ровно 9 цифр).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(Counterparty.legaladdress))
            {
                MessageBox.Show("Введите юридический адрес.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(Counterparty.contactperson) || !IsValidFullName(Counterparty.contactperson))
            {
                MessageBox.Show("Введите корректное ФИО контактного лица.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(Counterparty.contractnumber))
            {
                MessageBox.Show("Введите номер договора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        // === Вспомогательные методы валидации ===

        private bool IsValidFullName(string name)
        {
            return Regex.IsMatch(name.Trim(), @"^[А-ЯЁA-Z][а-яёa-z]+\s+[А-ЯЁA-Z][а-яёa-z]+(?:\s+[А-ЯЁA-Z][а-яёa-z]+)?(?:[-–]\s*[А-ЯЁA-Z][а-яёa-z]+)?$");
        }

        private bool IsValidPassportNumber(string number)
        {
            return Regex.IsMatch(number.Trim(), @"^[А-Я]{2}\d{7}$", RegexOptions.IgnoreCase);
        }

        private bool IsValidUNP(string unp)
        {
            return Regex.IsMatch(unp.Trim(), @"^\d{9}$");
        }

        private bool IsValidPhone(string phone)
        {
            return Regex.IsMatch(phone.Trim(), @"^\+375\s?\(?\d{2}\)?\s?\d{3}[\s-]?\d{2}[\s-]?\d{2}$|^\\+375\d{9}$");
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            email = email.Trim();

            // Простая, но очень надёжная проверка (охватывает 99.9% реальных адресов)
            var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
            if (!regex.IsMatch(email))
                return false;

            // Дополнительно: запрещаем подозрительные символы
            if (email.Contains(" ") || email.EndsWith(".") || email.StartsWith("."))
                return false;

            // Запрещаем двойные точки и @ подряд
            if (email.Contains("..") || email.Contains("@@"))
                return false;

            return true;
        }
    }

    // Конвертер DateOnly ↔ DateTime
    public class DateOnlyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is DateOnly dateOnly)
                return new DateTime(dateOnly.Year, dateOnly.Month, dateOnly.Day);
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is DateTime dateTime)
                return DateOnly.FromDateTime(dateTime);
            return default(DateOnly);
        }
    }
}