using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TransportApp.Models;

namespace TransportApp
{
    public partial class AccountantWindow : Window
    {
        public AccountantWindow()
        {
            InitializeComponent();
            LoadCargos();
            LoadCargoComboBox();
        }

        private void LoadCargos(string markingFilter = "", string paymentStatusFilter = "")
        {
            using var db = new AppDbContext();

            // Загружаем все грузы
            var cargos = db.Cargos
                .AsNoTracking()
                .ToList();

            // Применяем фильтры
            if (!string.IsNullOrWhiteSpace(markingFilter))
                cargos = cargos.Where(c => c.markingid.Contains(markingFilter, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrEmpty(paymentStatusFilter) && paymentStatusFilter != "Все")
                cargos = cargos.Where(c => c.payment_status == paymentStatusFilter).ToList();

            // Подгружаем транспорт и маршрутные листы
            var transports = db.Transports
                .Include(t => t.Sender)
                .Include(t => t.Receiver)
                .AsNoTracking()
                .ToList();

            var waybills = db.Waybills
                .AsNoTracking()
                .ToList();

            // Формируем таблицу для DataGrid
            var data = cargos.Select(c =>
            {
                // Находим транспорт и маршрутный лист по маркировке
                var transport = transports.FirstOrDefault(t =>
                    !string.IsNullOrEmpty(t.markingid) &&
                    t.markingid.Contains(c.markingid));

                var waybill = waybills.FirstOrDefault(w =>
                    w.markingid.Contains(c.markingid));

                return new
                {
                    c.markingid,
                    c.weight,
                    c.places,
                    c.status,
                    c.payment_status,
                    c.terminalid,
                    Sender = transport?.Sender?.type == "Физ"
                        ? transport?.Sender?.fullname
                        : transport?.Sender?.organizationname ?? "—",
                    Receiver = transport?.Receiver?.type == "Физ"
                        ? transport?.Receiver?.fullname
                        : transport?.Receiver?.organizationname ?? "—",
                    Amount = transport?.cost ?? 0,
                    ArrivalDate = waybill?.arrivaldate.ToString("dd.MM.yyyy") ?? "—"
                };
            }).ToList();

            CargosGrid.ItemsSource = data;
        }



        private void LoadCargoComboBox()
        {
            using var db = new AppDbContext();
            CargoComboBox.ItemsSource = db.Cargos.AsNoTracking().ToList();
        }

        private void MarkingFilterBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var paymentStatus = (PaymentStatusFilterComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Все";
            LoadCargos(MarkingFilterBox.Text, paymentStatus);
        }

        private void PaymentStatusFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var paymentStatus = (PaymentStatusFilterComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Все";
            LoadCargos(MarkingFilterBox.Text, paymentStatus);
        }

        private void ChangePaymentStatus_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null)
            {
                string markingId = button.Tag.ToString();
                CargoComboBox.SelectedValue = markingId;
                using var db = new AppDbContext();
                var cargo = db.Cargos.FirstOrDefault(c => c.markingid == markingId);
                if (cargo != null)
                {
                    PaymentStatusComboBox.SelectedItem = PaymentStatusComboBox.Items.Cast<ComboBoxItem>()
                        .FirstOrDefault(item => item.Content.ToString() == cargo.payment_status);
                }
            }
        }

        private void SavePaymentStatus_Click(object sender, RoutedEventArgs e)
        {
            if (CargoComboBox.SelectedValue == null || PaymentStatusComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите груз и статус оплаты.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string markingId = CargoComboBox.SelectedValue.ToString();
            string newPaymentStatus = (PaymentStatusComboBox.SelectedItem as ComboBoxItem).Content.ToString();

            using var db = new AppDbContext();
            try
            {
                var cargo = db.Cargos.FirstOrDefault(c => c.markingid == markingId);
                if (cargo == null)
                {
                    MessageBox.Show("Груз не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                cargo.payment_status = newPaymentStatus;
                db.SaveChanges();
                MessageBox.Show("Статус оплаты обновлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadCargos(MarkingFilterBox.Text, (PaymentStatusFilterComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Все");
                CargoComboBox.SelectedValue = null;
                PaymentStatusComboBox.SelectedItem = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления статуса оплаты: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new MainWindow(); 
            loginWindow.Show();


            this.Close();
        }
        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            if (!ReportStartDatePicker.SelectedDate.HasValue || !ReportEndDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите даты для отчета.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var startDate = DateOnly.FromDateTime(ReportStartDatePicker.SelectedDate.Value);
            var endDate = DateOnly.FromDateTime(ReportEndDatePicker.SelectedDate.Value);

            if (startDate > endDate)
            {
                MessageBox.Show("Дата начала не может быть позже даты окончания.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();
            var cargos = db.Cargos
                .Where(c => db.Waybills
                    .Where(w => w.arrivaldate >= startDate && w.arrivaldate <= endDate)
                    .Select(w => w.markingid)
                    .Contains(c.markingid))
                .AsNoTracking()
                .ToList();

            var paidCargos = cargos.Where(c => c.payment_status == "Оплачен").ToList();
            var unpaidCargos = cargos.Where(c => c.payment_status == "Не оплачен").ToList();
            double totalPaidWeight = paidCargos.Sum(c => c.weight ?? 0);
            double totalUnpaidWeight = unpaidCargos.Sum(c => c.weight ?? 0);

            string report = $"Отчет по оплатам за период {startDate} - {endDate}\n\n" +
                            $"Оплаченные грузы ({paidCargos.Count}):\n" +
                            string.Join("\n", paidCargos.Select(c => $"Маркировка: {c.markingid}, Вес: {c.weight} кг")) +
                            $"\nОбщий вес оплаченных грузов: {totalPaidWeight} кг\n\n" +
                            $"Неоплаченные грузы ({unpaidCargos.Count}):\n" +
                            string.Join("\n", unpaidCargos.Select(c => $"Маркировка: {c.markingid}, Вес: {c.weight} кг")) +
                            $"\nОбщий вес неоплаченных грузов: {totalUnpaidWeight} кг";

            MessageBox.Show(report, "Отчет по оплатам", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}