using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TransportApp.Models;

namespace TransportApp
{
    public partial class LogistWindow : Window
    {
        private string _lastSelectedMarkingId;
        private bool _markingsLoaded = false;

        public LogistWindow()
        {
            InitializeComponent();
            LoadTransports();
            LoadMarkings();
            LoadCarsWithDrivers();
            LoadWaybills();
            LoadAssignments();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }

        // === ЗАГРУЗКА ДАННЫХ ===

        private void LoadTransports()
        {
            using var db = new AppDbContext();
            var transports = db.Transports
                .Include(t => t.Sender)
                .Include(t => t.Receiver)
                .Include(t => t.DepartureTerminal)
                .Include(t => t.DestinationTerminal)
                .AsNoTracking()
                .ToList();

            var cargoStatusDict = db.Cargos
                .AsNoTracking()
                .ToLookup(c => c.markingid, c => c.status);

            TransportsGrid.ItemsSource = transports.Select(t => new
            {
                t.id,
                t.markingid,
                SenderDisplayName = t.Sender?.type == "Физ" ? t.Sender.fullname : t.Sender?.organizationname ?? "Не указан",
                ReceiverDisplayName = t.Receiver?.type == "Физ" ? t.Receiver.fullname : t.Receiver?.organizationname ?? "Не указан",
                DepartureTerminalName = t.DepartureTerminal?.name ?? "Не указан",
                DestinationTerminalName = t.DestinationTerminal?.name ?? "Не указан",
                t.weight,
                t.volume,
                t.cost,
                CargoStatus = string.Join(", ", t.markingid
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(m => m.Trim())
                    .Select(m => cargoStatusDict[m].FirstOrDefault() ?? "Неизвестно"))
            }).ToList();
        }

        private void LoadMarkings()
        {
            if (_markingsLoaded && MarkingComboBox.ItemsSource != null) return;

            using var db = new AppDbContext();
            var cargos = db.Cargos
                .Where(c => c.status == "Оформлен")
                .AsNoTracking()
                .OrderBy(c => c.markingid)
                .ToList();

            var currentSelection = MarkingComboBox.SelectedValue?.ToString();

            MarkingComboBox.ItemsSource = cargos;
            MarkingComboBox.DisplayMemberPath = "markingid";
            MarkingComboBox.SelectedValuePath = "markingid";

            _markingsLoaded = true;

            if (!string.IsNullOrEmpty(currentSelection) && cargos.Any(c => c.markingid == currentSelection))
                MarkingComboBox.SelectedValue = currentSelection;
            else if (!string.IsNullOrEmpty(_lastSelectedMarkingId) && cargos.Any(c => c.markingid == _lastSelectedMarkingId))
                MarkingComboBox.SelectedValue = _lastSelectedMarkingId;

            if (cargos.Count == 0)
                MessageBox.Show("Нет грузов со статусом 'На складе'.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void LoadCarsWithDrivers()
        {
            using var db = new AppDbContext();
            var cars = db.Cars
                .Include(c => c.CarDriverAssignments)
                .ThenInclude(cda => cda.Driver)
                .AsNoTracking()
                .Select(c => new
                {
                    c.id,
                    DisplayName = c.CarDriverAssignments.Any()
                        ? $"{c.name} — {c.CarDriverAssignments.First().Driver.name}"
                        : $"{c.name} (водитель не назначен)"
                })
                .ToList();

            CarComboBox.ItemsSource = cars;
            CarComboBox.DisplayMemberPath = "DisplayName";
            CarComboBox.SelectedValuePath = "id";
        }

        private void LoadWaybills()
        {
            using var db = new AppDbContext();
            WaybillsGrid.ItemsSource = db.Waybills
                .Include(w => w.Car)
                .Include(w => w.Driver)
                .AsNoTracking()
                .OrderByDescending(w => w.id)
                .ToList();
        }

        // === СОЗДАНИЕ МАРШРУТНОГО ЛИСТА ===

        private void CreateWaybill_Click(object sender, RoutedEventArgs e)
        {
            // Кнопка из таблицы TransportsGrid
            if (sender is Button button && button.Tag is int transportId)
            {
                HandleTransportSelection(transportId);
                return;
            }

            // Основная кнопка "Создать"
            if (!ValidateWaybillForm()) return;

            using var db = new AppDbContext();
            try
            {
                var markingId = MarkingComboBox.SelectedValue.ToString();
                var cargo = db.Cargos.FirstOrDefault(c => c.markingid == markingId);
                if (cargo == null)
                {
                    MessageBox.Show("Груз не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var car = db.Cars.Find((int)CarComboBox.SelectedValue);
                if (cargo.weight > car.capacity || cargo.places>car.value)
                {
                    MessageBox.Show($"Машина не вмещает в себя вес груза ({cargo.weight} кг) и объем ({cargo.places}).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var assignment = db.CarDriverAssignments
                    .Include(cda => cda.Driver)
                    .FirstOrDefault(cda => cda.carid == car.id);

                if (assignment == null)
                {
                    MessageBox.Show("Для выбранной машины не назначен водитель.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var waybill = new Waybill
                {
                    markingid = markingId,
                    waybillnumber = WaybillNumberBox.Text.Trim(),
                    carid = car.id,
                    driverid = assignment.driverid,
                    departuredate = DateOnly.FromDateTime(DepartureDatePicker.SelectedDate.Value),
                    arrivaldate = DateOnly.FromDateTime(ArrivalDatePicker.SelectedDate.Value),
                    notes = NotesBox.Text.Trim()
                };

                cargo.status = "В пути";
                db.Waybills.Add(waybill);
                db.SaveChanges();

                RefreshAll();
                ClearWaybillForm();
                MessageBox.Show("Маршрутный лист создан! Груз в пути.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void HandleTransportSelection(int transportId)
        {
            using var db = new AppDbContext();
            var transport = db.Transports.FirstOrDefault(t => t.id == transportId);

            if (transport == null)
            {
                MessageBox.Show("Перевозка не найдена.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Разбиваем строку маркировок в перевозке
            var markingIds = (transport.markingid ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            // Находим грузы по этим маркировкам
            var availableCargos = db.Cargos
                .Where(c => markingIds.Contains(c.markingid) && c.status == "Оформлен")
                .ToList();

            if (!availableCargos.Any())
            {
                MessageBox.Show("Нет доступных грузов на складе для этой перевозки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _lastSelectedMarkingId = availableCargos.First().markingid;
            MainTabControl.SelectedIndex = 1;
            _markingsLoaded = false;
            LoadMarkings();
            MarkingComboBox.SelectedValue = _lastSelectedMarkingId;
        }
        private void LoadAssignments()
        {
            using var db = new AppDbContext();
            AssignmentsGrid.ItemsSource = db.CarDriverAssignments
                .Include(cda => cda.Car)
                .Include(cda => cda.Driver)
                .AsNoTracking()
                .ToList();
        }

        private bool ValidateWaybillForm()
        {
            if (MarkingComboBox.SelectedValue == null) { MessageBox.Show("Выберите маркировку.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }
            if (string.IsNullOrWhiteSpace(WaybillNumberBox.Text)) { MessageBox.Show("Введите номер маршрутного листа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }
            if (CarComboBox.SelectedValue == null) { MessageBox.Show("Выберите машину.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }
            if (!DepartureDatePicker.SelectedDate.HasValue) { MessageBox.Show("Выберите дату отправки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }
            if (!ArrivalDatePicker.SelectedDate.HasValue) { MessageBox.Show("Выберите дату прибытия.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }
            if (DepartureDatePicker.SelectedDate > ArrivalDatePicker.SelectedDate) { MessageBox.Show("Дата отправки позже даты прибытия.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }
            return true;
        }

        // === ЗАВЕРШЕНИЕ РЕЙСА ===

        private void CompleteWaybill_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag is not int waybillId) return;

            using var db = new AppDbContext();

            var waybill = db.Waybills.FirstOrDefault(w => w.id == waybillId);

            if (waybill == null)
            {
                MessageBox.Show("Маршрутный лист не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Разбиваем список маркировок
            var markingIds = waybill.markingid
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            // Находим грузы из базы
            var cargos = db.Cargos
                .Where(c => markingIds.Contains(c.markingid))
                .ToList();

            if (cargos.Any(c => c.status == "Доставлен"))
            {
                MessageBox.Show("Нельзя завершить: один из грузов уже доставлен.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            foreach (var cargo in cargos)
                cargo.status = "Доставлен";

            db.SaveChanges();
            RefreshAll();

            MessageBox.Show("Рейс завершён! Грузы доставлены.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }


        // === АВТОПОДСТАНОВКА ВОДИТЕЛЯ ===

        private void CarComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CarComboBox.SelectedValue is not int carId) return;

            using var db = new AppDbContext();
            var assignment = db.CarDriverAssignments
                .Include(cda => cda.Driver)
                .FirstOrDefault(cda => cda.carid == carId);

            if (assignment != null)
            {
                DriverInfoTextBlock.Text = assignment != null
                    ? $"Водитель: {assignment.Driver.name}"
                    : "Водитель: не назначен";
                RouteInfoTextBlock.Text = $"Маршрут: {assignment.route}";
                ScheduleInfoTextBlock.Text = $"Расписание: {assignment.schedule}";
            }
            else
            {
                DriverInfoTextBlock.Text = assignment != null
                    ? $"Водитель: {assignment.Driver.name}"
                    : "Водитель: не назначен";
                RouteInfoTextBlock.Text = "Маршрут: не назначен";
                ScheduleInfoTextBlock.Text = "Расписание: не назначено";
            }
        }

        // === ОБНОВЛЕНИЕ ===

        private void RefreshAll()
        {
            _markingsLoaded = false;
            LoadTransports();
            LoadMarkings();
            LoadWaybills();
        }

        private void ClearWaybillForm()
        {
            MarkingComboBox.SelectedValue = null;
            WaybillNumberBox.Clear();
            CarComboBox.SelectedItem = null;
            DriverInfoTextBlock.Text = "";
            DepartureDatePicker.SelectedDate = null;
            ArrivalDatePicker.SelectedDate = null;
            NotesBox.Clear();
            RouteInfoTextBlock.Text = "";
            ScheduleInfoTextBlock.Text = "";
            _lastSelectedMarkingId = null;
            _markingsLoaded = false;
        }

        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MainTabControl.SelectedIndex == 1) // Создать маршрутный лист
                LoadMarkings();
        }

        private void MarkingComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _lastSelectedMarkingId = MarkingComboBox.SelectedValue?.ToString();
        }
    }
}