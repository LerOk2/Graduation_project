using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TransportApp.Models;

namespace TransportApp
{
    public partial class StorekeeperWindow : Window
    {
        public StorekeeperWindow()
        {
            InitializeComponent();
            LoadCargos();
            LoadTerminals();
        }

        private void LoadTerminals()
        {
            using var db = new AppDbContext();
            StorekeeperTerminalBox.ItemsSource = db.Terminals
                .AsNoTracking()
                .ToList();
        }

        private void LoadCargos()
        {
            using var db = new AppDbContext();
            StorekeeperCargoGrid.ItemsSource = db.Cargos
                .Include(c => c.Terminal)
                .AsNoTracking()
                .ToList();
        }
        private void AcceptCargo_Click(object sender, RoutedEventArgs e)
        {
            string markingid = StorekeeperMarkingBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(markingid))
            {
                MessageBox.Show("Введите номер маркировки!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!double.TryParse(StorekeeperWeightBox.Text, out var weight) || weight <= 0)
            {
                MessageBox.Show("Введите корректную массу груза (положительное число)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!double.TryParse(StorekeeperPlacesBox.Text, out var places) || places <= 0)
            {
                MessageBox.Show("Введите корректное количество грузовых мест (положительное число)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (StorekeeperTerminalBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите терминал!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();
            try
            {
                if (db.Cargos.Any(c => c.markingid == markingid))
                {
                    MessageBox.Show("Маркировка уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var cargo = new Cargo
                {
                    markingid = markingid,
                    weight = weight,
                    places = places,
                    notes = StorekeeperNotesBox.Text.Trim(),
                    status = "На складе",
                    payment_status = "Не оплачен",
                    terminalid = (int)StorekeeperTerminalBox.SelectedValue
                };

                db.Cargos.Add(cargo);
                db.SaveChanges();

                MessageBox.Show("Груз принят на склад!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadCargos();
                ClearAcceptForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении груза: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ReleaseCargo_Click(object sender, RoutedEventArgs e)
        {
            string marking = StorekeeperSearchMarkingBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(marking))
            {
                MessageBox.Show("Введите номер маркировки!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();
            try
            {
                var cargo = db.Cargos
                    .Include(c => c.Terminal)
                    .FirstOrDefault(c => c.markingid == marking);

                if (cargo == null)
                {
                    MessageBox.Show("Маркировка не найдена!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cargo.status != "Доставлен")
                {
                    MessageBox.Show($"Груз нельзя выдать. Текущий статус: {cargo.status}. Требуется: Доставлен.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cargo.payment_status != "Оплачен")
                {
                    MessageBox.Show($"Груз нельзя выдать. Статус оплаты: {cargo.payment_status}. Требуется: Оплачен.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cargo.status == "Получен")
                {
                    MessageBox.Show("Груз уже выдан!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                cargo.status = "Получен";
                db.SaveChanges();

                MessageBox.Show("Груз выдан получателю!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadCargos();
                ClearReleaseForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выдаче груза: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new MainWindow();
            loginWindow.Show();

            this.Close();
        }
        // Очистка формы принятия груза
        private void ClearAcceptForm()
        {
            StorekeeperMarkingBox.Clear();
            StorekeeperWeightBox.Clear();
            StorekeeperPlacesBox.Clear();
            StorekeeperNotesBox.Clear();
            StorekeeperTerminalBox.SelectedItem = null;
        }

        private void ClearReleaseForm()
        {
            StorekeeperSearchMarkingBox.Clear();
        }
    }
}