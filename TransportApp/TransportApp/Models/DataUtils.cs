using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using TransportApp.Models;

namespace TransportApp
{
    public static class DataUtils
    {
        // Валидация ФИО (имя и фамилия, только буквы и дефисы)
        public static bool IsValidFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return false;

            // Проверяем, что ФИО содержит минимум имя и фамилию, допускаются буквы, пробелы и дефисы
            return Regex.IsMatch(fullName, @"^[a-zA-Zа-яА-Я\s-]{2,}\s+[a-zA-Zа-яА-Я\s-]{2,}$");
        }

        // Валидация номера паспорта (для Беларуси, формат: 7 цифр + 2 буквы, например, 1234567AB)
        public static bool IsValidPassportNumber(string passportNumber)
        {
            if (string.IsNullOrWhiteSpace(passportNumber))
                return false;

            // Проверяем формат паспорта: 7 цифр + 2 буквы
            return Regex.IsMatch(passportNumber, @"^\d{7}[A-Z]{2}$");
        }

        // Валидация УНП (9 цифр для Беларуси)
        public static bool IsValidUNP(string unp)
        {
            if (string.IsNullOrWhiteSpace(unp))
                return false;

            // Проверяем, что УНП состоит из 9 цифр
            return Regex.IsMatch(unp, @"^\d{9}$");
        }

        // Валидация номера телефона (например, +375291234567)
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Проверяем формат телефона: +375 и 9 цифр
            return Regex.IsMatch(phone, @"^\+375\d{9}$");
        }

        // Валидация Email
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Проверяем формат email
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        // Загрузка контрагентов в ComboBox
        public static void LoadCounterparties(ComboBox comboBox, string type = null)
        {
            using var db = new AppDbContext();
            var counterparties = db.Counterparties
                .Where(c => type == null || c.type == type)
                .Select(c => new
                {
                    c.id,
                    DisplayName = c.type == "Физ" ? c.fullname : c.organizationname,
                    c.type
                })
                .AsNoTracking()
                .ToList();

            comboBox.ItemsSource = counterparties;
            comboBox.DisplayMemberPath = "DisplayName";
            comboBox.SelectedValuePath = "id";
        }
    }
}