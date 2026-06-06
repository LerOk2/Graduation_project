    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Windows;
    using System.Windows.Controls;
    using TransportApp.Models;
using TransportApp.Views;

    namespace TransportApp
    {
        public partial class AdminWindow : Window
        {
            public AdminWindow()
            {
                InitializeComponent();
                LoadAllData();
            }

            private void LoadAllData()
            {
                LoadIndividuals();
                LoadOrganizations();
                LoadMarkingsForTransport();
                LoadCounterpartiesForTransport();
                LoadTerminals();
                LoadPackagings();
                LoadInsurances();
                LoadTariffs();
                LoadPackagingsForRefs();
                LoadInsurancesForRefs();
                LoadWorkActs();
                LoadTransferActs();
                LoadContracts();
                LoadTransportsForActs();
                LoadTariffsForCalculator();
                LoadPackagingsForCalculator();
                LoadInsurancesForCalculator();
                LoadMonitoring();
                LoadAdminTerminals();
                LoadAdminCargos();

                LoadCarsForAdmin();
                LoadDriversForAdmin();
                LoadAssignments();

                LoadMarkings();
                LoadWaybills();
                LoadCarsWithDrivers();
                LoadCargos();
            }

            private void LoadAdminTerminals()
            {
                using var db = new AppDbContext();
                AdminTerminalBox.ItemsSource = db.Terminals.AsNoTracking().ToList();
            }

            private void LoadAdminCargos()
            {
                using var db = new AppDbContext();
                AdminCargoGrid.ItemsSource = db.Cargos
                    .Include(c => c.Terminal)
                    .AsNoTracking()
                    .ToList();
            }


            // Добавить пользователя
            private void AddUser_Click(object sender, RoutedEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(LoginBox.Text) || string.IsNullOrWhiteSpace(PasswordBox.Password) || RoleComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Заполните все поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                using var db = new AppDbContext();
                try
                {
                    var existingUser = db.Users.FirstOrDefault(u => u.login == LoginBox.Text.Trim());
                    if (existingUser != null)
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    var user = new User
                    {
                        login = LoginBox.Text.Trim(),
                        password = PasswordBox.Password.Trim(), // Хеширование пароля рекомендуется
                        role = ((ComboBoxItem)RoleComboBox.SelectedItem).Content.ToString()
                    };
                    db.Users.Add(user);
                    db.SaveChanges();
                    MessageBox.Show("Пользователь добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoginBox.Clear();
                    PasswordBox.Clear();
                    RoleComboBox.SelectedItem = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            // Контрагенты
            private void LoadIndividuals()
            {
                using var db = new AppDbContext();
                IndividualsGrid.ItemsSource = db.Counterparties
                    .Where(c => c.type == "Физ")
                    .Select(c => new
                    {
                        c.id,
                        c.fullname,
                        c.passportnumber,
                        c.passportissuedby,
                        c.passportissueddate,
                        c.birthdate,
                        c.phone,
                        c.email,
                        c.regestration_adress
                    })
                    .AsNoTracking()
                    .ToList();
            }

            private void LoadOrganizations()
            {
                using var db = new AppDbContext();
                OrganizationsGrid.ItemsSource = db.Counterparties
                    .Where(c => c.type == "Юр")
                    .Select(c => new
                    {
                        c.id,
                        c.organizationname,
                        c.unp,
                        c.legaladdress,
                        c.contactperson,
                        c.contractnumber,
                        c.phone,
                        c.email
                    })
                    .AsNoTracking()
                    .ToList();
            }

            private void AddIndividual_Click(object sender, RoutedEventArgs e)
            {
                if (!ValidateIndividualForm()) return;
                using var db = new AppDbContext();
                try
                {
                    var individual = new Counterparty
                    {
                        type = "Физ",
                        fullname = FullNameBox.Text.Trim(),
                        passportnumber = PassportNumberBox.Text.Trim(),
                        passportissuedby = PassportIssuedByBox.Text.Trim(),
                        passportissueddate = DateOnly.FromDateTime(PassportIssuedDateBox.SelectedDate.Value),
                        birthdate = DateOnly.FromDateTime(BirthDateBox.SelectedDate.Value),
                        phone = PhoneBox.Text.Trim(),
                        email = EmailBox.Text.Trim(),
                        regestration_adress = Regestration_adressBox.Text.Trim()
                    };
                    db.Counterparties.Add(individual);
                    db.SaveChanges();
                    LoadIndividuals();
                    LoadCounterpartiesForTransport();
                    ClearIndividualForm();
                    MessageBox.Show("Физическое лицо добавлено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            private void ClearIndividualForm()
            {
                FullNameBox.Clear();
                PassportNumberBox.Clear();
                PassportIssuedByBox.Clear();
                PassportIssuedDateBox.SelectedDate = null;
                BirthDateBox.SelectedDate = null;
                PhoneBox.Clear();
                EmailBox.Clear();
                Regestration_adressBox.Clear();
            }

            private void AddOrganization_Click(object sender, RoutedEventArgs e)
            {
                if (!ValidateOrganizationForm()) return;
                using var db = new AppDbContext();
                try
                {
                    var org = new Counterparty
                    {
                        type = "Юр",
                        organizationname = OrganizationNameBox.Text.Trim(),
                        unp = UNPBox.Text.Trim(),
                        legaladdress = LegalAddressBox.Text.Trim(),
                        contactperson = ContactPersonBox.Text.Trim(),
                        contractnumber = ContractNumberBox.Text.Trim(),
                        phone = OrgPhoneBox.Text.Trim(),
                        email = OrgEmailBox.Text.Trim()
                    };
                    db.Counterparties.Add(org);
                    db.SaveChanges();
                    LoadOrganizations();
                    LoadCounterpartiesForTransport();
                    MessageBox.Show("Юридическое лицо добавлено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            private void LogoutButton_Click(object sender, RoutedEventArgs e)
            {
                var loginWindow = new MainWindow();
                loginWindow.Show();

                this.Close();
            }
        private void EditCounterparty_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            int id = (int)button.Tag;

            using var db = new AppDbContext();
            var counterparty = db.Counterparties.Find(id);

            if (counterparty == null)
            {
                MessageBox.Show("Контрагент не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Клонируем объект, чтобы можно было отменить изменения
            var clone = counterparty.Clone(); // добавь метод Clone() в модель или используй AutoMapper/ручное копирование

            var editWindow = new CounterpartyEditWindow(clone);
            if (editWindow.ShowDialog() == true)
            {
                // Копируем изменения обратно в оригинал
                db.Entry(counterparty).CurrentValues.SetValues(clone);
                db.SaveChanges();

                // Обновляем соответствующий DataGrid
                if (counterparty.type == "Физ")
                    IndividualsGrid.ItemsSource = db.Counterparties.Where(c => c.type == "Физ").ToList();
                else
                    OrganizationsGrid.ItemsSource = db.Counterparties.Where(c => c.type == "Юр").ToList();
            }
        }

        private void FilterIndividuals_TextChanged(object sender, TextChangedEventArgs e)
            {
                string filter = FilterIndividualsBox.Text.Trim().ToLower();
                using var db = new AppDbContext();
                IndividualsGrid.ItemsSource = db.Counterparties
                    .Where(c => c.type == "Физ" && (c.fullname != null && c.fullname.ToLower().Contains(filter) || c.phone != null && c.phone.Contains(filter) || c.email != null && c.email.ToLower().Contains(filter)))
                    .Select(c => new { c.id, c.fullname, c.passportnumber, c.passportissuedby, c.passportissueddate, c.birthdate, c.phone, c.email, c.regestration_adress })
                    .AsNoTracking()
                    .ToList();
            }

            private void FilterOrganizations_TextChanged(object sender, TextChangedEventArgs e)
            {
                string filter = FilterOrganizationsBox.Text.Trim().ToLower();
                using var db = new AppDbContext();
                OrganizationsGrid.ItemsSource = db.Counterparties
                    .Where(c => c.type == "Юр" && (c.organizationname != null && c.organizationname.ToLower().Contains(filter) || c.unp != null && c.unp.Contains(filter) || c.phone != null && c.phone.Contains(filter)))
                    .Select(c => new { c.id, c.organizationname, c.unp, c.legaladdress, c.contactperson, c.contractnumber, c.phone, c.email })
                    .AsNoTracking()
                    .ToList();
            }
            private void MarkingGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                double totalWeight = 0, totalVolume = 0;
                foreach (Cargo cargo in MarkingGrid.SelectedItems)
                {
                    totalWeight += cargo.weight ?? 0;
                    totalVolume += cargo.places ?? 0;
                }
                WeightBox.Text = totalWeight.ToString("F2");
                VolumeBox.Text = totalVolume.ToString("F2");
            }
            // Оформить перевозку
            private void LoadMarkingsForTransport()
            {
                using var db = new AppDbContext();
                MarkingGrid.ItemsSource = db.Cargos
                    .Where(c => c.status == "На складе")
                    .Include(c => c.Terminal)
                    .AsNoTracking()
                    .OrderBy(c => c.markingid)
                    .ToList();
            }

            private void LoadCounterpartiesForTransport()
            {
                using var db = new AppDbContext();
                var counterparties = db.Counterparties
                    .Select(c => new
                    {
                        c.id,
                        DisplayName = c.type == "Физ" ? c.fullname : c.organizationname,
                        c.type
                    })
                    .AsNoTracking()
                    .ToList();
                SenderBox.ItemsSource = counterparties;
                SenderBox.DisplayMemberPath = "DisplayName";
                SenderBox.SelectedValuePath = "id";
                WorkActCounterpartyBox.ItemsSource = db.Counterparties
                    .Where(c => c.type == "Юр")
                    .AsNoTracking()
                    .ToList();
                WorkActCounterpartyBox.DisplayMemberPath = "organizationname";
                WorkActCounterpartyBox.SelectedValuePath = "id";
                TransferActCounterpartyBox.ItemsSource = db.Counterparties
                    .Where(c => c.type == "Физ")
                    .AsNoTracking()
                    .ToList();
                TransferActCounterpartyBox.DisplayMemberPath = "fullname";
                TransferActCounterpartyBox.SelectedValuePath = "id";
                ContractCounterpartyBox.ItemsSource = db.Counterparties
                    .Where(c => c.type == "Юр")
                    .AsNoTracking()
                    .ToList();
                ContractCounterpartyBox.DisplayMemberPath = "organizationname";
                ContractCounterpartyBox.SelectedValuePath = "id";
            }

            private void SenderBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                if (SenderBox.SelectedItem == null) return;
                var selectedSender = SenderBox.SelectedItem as dynamic;
                string senderType = selectedSender.type;
                using var db = new AppDbContext();
                var counterparties = db.Counterparties
                    .Where(c => c.type == senderType)
                    .Select(c => new
                    {
                        c.id,
                        DisplayName = c.type == "Физ" ? c.fullname : c.organizationname,
                        c.type
                    })
                    .AsNoTracking()
                    .ToList();
                ReceiverBox.ItemsSource = counterparties;
                ReceiverBox.DisplayMemberPath = "DisplayName";
                ReceiverBox.SelectedValuePath = "id";
            }

            private void LoadTerminals()
            {
                using var db = new AppDbContext();
                var terminals = db.Terminals
                    .AsNoTracking()
                    .ToList();
                DepartureTerminalBox.ItemsSource = terminals;
                DepartureTerminalBox.DisplayMemberPath = "name";
                DepartureTerminalBox.SelectedValuePath = "id";
                DestinationTerminalBox.ItemsSource = terminals;
                DestinationTerminalBox.DisplayMemberPath = "name";
                DestinationTerminalBox.SelectedValuePath = "id";
            }

            private void LoadCargos()
            {
                using var db = new AppDbContext();
                MarkingGrid.ItemsSource = db.Cargos
                .Include(c => c.Terminal)
                .AsNoTracking()
                .ToList();
            }

        // === МАШИНЫ ===
        private void LoadCarsForAdmin()
            {
                using var db = new AppDbContext();
                CarsGrid.ItemsSource = db.Cars.AsNoTracking().ToList();
                AssignCarBox.ItemsSource = db.Cars.AsNoTracking().ToList();
            }

            private void AddCar_Click(object sender, RoutedEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(CarNameBox.Text) ||
                    !double.TryParse(CarCapacityBox.Text, out double capacity) || capacity <= 0)
                {
                    MessageBox.Show("Введите корректные данные машины.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                using var db = new AppDbContext();
                db.Cars.Add(new Car { name = CarNameBox.Text.Trim(), capacity = capacity });
                db.SaveChanges();
                LoadCarsForAdmin();
                CarNameBox.Clear();
                CarCapacityBox.Clear();
            }

            // === ВОДИТЕЛИ ===
            private void LoadDriversForAdmin()
            {
                using var db = new AppDbContext();
                DriversGrid.ItemsSource = db.Drivers.AsNoTracking().ToList();
                AssignDriverBox.ItemsSource = db.Drivers.AsNoTracking().ToList();
            }

            private void AddDriver_Click(object sender, RoutedEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(DriverNameBox.Text))
                {
                    MessageBox.Show("Заполните ФИО.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                using var db = new AppDbContext();
                db.Drivers.Add(new Driver { name = DriverNameBox.Text.Trim() });
                db.SaveChanges();
                LoadDriversForAdmin();
            }

            // === НАЗНАЧЕНИЯ ===
            private void LoadAssignments()
            {
                using var db = new AppDbContext();
                AssignmentsGrid.ItemsSource = db.CarDriverAssignments
                    .Include(cda => cda.Car)
                    .Include(cda => cda.Driver)
                    .AsNoTracking()
                    .ToList();
            }

            private void AssignDriverToCar_Click(object sender, RoutedEventArgs e)
            {
                if (AssignCarBox.SelectedValue is not int carId || AssignDriverBox.SelectedValue is not int driverId)
                {
                    MessageBox.Show("Выберите машину и водителя.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                using var db = new AppDbContext();
                if (db.CarDriverAssignments.Any(cda => cda.carid == carId))
                {
                    MessageBox.Show("Эта машина уже назначена.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                db.CarDriverAssignments.Add(new CarDriverAssignment
                {
                    carid = carId,
                    driverid = driverId,
                    route = RouteBox.Text.Trim(),
                    schedule = ScheduleBox.Text.Trim()
                });
                db.SaveChanges();
                LoadAssignments();
                RouteBox.Clear();
                ScheduleBox.Clear();
            }

            private void RemoveAssignment_Click(object sender, RoutedEventArgs e)
            {
                var btn = sender as Button;
                int id = (int)btn.Tag;
                using var db = new AppDbContext();
                var assignment = db.CarDriverAssignments.Find(id);
                if (assignment != null)
                {
                    db.CarDriverAssignments.Remove(assignment);
                    db.SaveChanges();
                }
                LoadAssignments();
            }

            private void LoadPackagings()
            {
                using var db = new AppDbContext();
                PackagingBox.ItemsSource = db.Packagings
                    .AsNoTracking()
                    .ToList();
                PackagingBox.DisplayMemberPath = "name";
                PackagingBox.SelectedValuePath = "id";
            }

            private void LoadInsurances()
            {
                using var db = new AppDbContext();
                InsuranceBox.ItemsSource = db.Insurances
                    .AsNoTracking()
                    .ToList();
                InsuranceBox.DisplayMemberPath = "name";
                InsuranceBox.SelectedValuePath = "id";
            }



            private void CreateTransport_Click(object sender, RoutedEventArgs e)
            {
                if (MarkingGrid.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Выберите маркировки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Список выбранных маркировок (строки)
                var selectedMarkings = MarkingGrid.SelectedItems.Cast<Cargo>().Select(c => c.markingid).ToList();

                using var db = new AppDbContext();

                // Проверим занятость по реальному состоянию в БД:
                var cargosInDb = db.Cargos
                    .Where(c => selectedMarkings.Contains(c.markingid))
                    .ToList();

                // Если какие-то выбранные маркировки вообще не найдены в БД — предупреждаем
                var notFound = selectedMarkings.Except(cargosInDb.Select(c => c.markingid)).ToList();
                if (notFound.Any())
                {
                    MessageBox.Show($"Не найдены грузы: {string.Join(", ", notFound)}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Блокируем оформление если уже 'Оформлен' или 'В пути' в БД
                var busyCargos = cargosInDb
                    .Where(c => c.status == "Оформлен" || c.status == "В пути")
                    .Select(c => c.markingid)
                    .ToList();

                if (busyCargos.Any())
                {
                    MessageBox.Show(
                        $"Нельзя оформить перевозку. Следующие грузы уже задействованы: {string.Join(", ", busyCargos)}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error
                    );
                    return;
                }

                if (SenderBox.SelectedValue == null || ReceiverBox.SelectedValue == null ||
                    DepartureTerminalBox.SelectedValue == null || DestinationTerminalBox.SelectedValue == null ||
                    string.IsNullOrWhiteSpace(DescriptionBox.Text) ||
                    !decimal.TryParse(CostBox.Text, out decimal cost) || cost <= 0)
                {
                    MessageBox.Show("Заполните все обязательные поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double totalWeight = cargosInDb.Sum(c => c.weight ?? 0);
                double totalVolume = cargosInDb.Sum(c => c.places ?? 0);

                try
                {
                    // 1) Обновляем статусы в БД для выбранных грузов
                    foreach (var cargo in cargosInDb)
                    {
                        cargo.status = "Оформлен";
                        db.Entry(cargo).State = EntityState.Modified; // не обязательно, но явно
                    }

                    // 2) Создаём перевозку
                    var transport = new Transport
                    {
                        markingid = string.Join(",", selectedMarkings),
                        senderid = (int)SenderBox.SelectedValue,
                        receiverid = (int)ReceiverBox.SelectedValue,
                        departureterminalid = (int)DepartureTerminalBox.SelectedValue,
                        destinationterminalid = (int)DestinationTerminalBox.SelectedValue,
                        description = DescriptionBox.Text.Trim(),
                        weight = totalWeight,
                        volume = totalVolume,
                        packagingid = PackagingBox.SelectedValue != null ? (int?)PackagingBox.SelectedValue : null,
                        insuranceid = InsuranceBox.SelectedValue != null ? (int?)InsuranceBox.SelectedValue : null,
                        cost = cost,
                        // carid оставляем null — логист назначит машину позже
                    };

                    db.Transports.Add(transport);

                    // 3) Всё сохраняем одним SaveChanges (атомарно)
                    db.SaveChanges();

                    // 4) Обновляем UI
                    LoadMarkingsForTransport();
                    ClearTransportForm();

                    MessageBox.Show("Перевозка оформлена! Статусы грузов — 'Оформлен'.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    // Показываем внутреннюю ошибку если есть
                    string err = ex.InnerException?.Message ?? ex.Message;
                    MessageBox.Show("Ошибка: " + err, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            private void ClearTransportForm()
            {
                SenderBox.SelectedItem = null;
                DepartureTerminalBox.SelectedItem = null;
                DescriptionBox.Clear();
                ReceiverBox.SelectedItem = null;
                DestinationTerminalBox.SelectedItem = null;
                WeightBox.Clear();
                VolumeBox.Clear();
                PackagingBox.SelectedItem = null;
                InsuranceBox.SelectedItem = null;
                CostBox.Clear();
            }

            // Справочники
            private void LoadTariffs()
            {
                using var db = new AppDbContext();
                TariffsGrid.ItemsSource = db.TransportTariffs
                    .AsNoTracking()
                    .ToList();
            }

            private void AddTariff_Click(object sender, RoutedEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(TariffNameBox.Text))
                {
                    MessageBox.Show("Введите название тарифа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!decimal.TryParse(TariffPriceBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Введите корректную цену.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                using var db = new AppDbContext();
                try
                {
                    var tariff = new TransportTariff
                    {
                        name = TariffNameBox.Text.Trim(),
                        price = price
                    };
                    db.TransportTariffs.Add(tariff);
                    db.SaveChanges();
                    LoadTariffs();
                    LoadTariffsForCalculator();
                    TariffNameBox.Clear();
                    TariffPriceBox.Clear();
                    MessageBox.Show("Тариф добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            private void LoadPackagingsForRefs()
            {
                using var db = new AppDbContext();
                PackagingsGrid.ItemsSource = db.Packagings
                    .AsNoTracking()
                    .ToList();
            }


            private void AddPackaging_Click(object sender, RoutedEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(PackagingNameBox.Text))
                {
                    MessageBox.Show("Введите название упаковки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!decimal.TryParse(PackagingPriceBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Введите корректную цену.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                using var db = new AppDbContext();
                try
                {
                    var packaging = new Packaging
                    {
                        name = PackagingNameBox.Text.Trim(),
                        price = price
                    };
                    db.Packagings.Add(packaging);
                    db.SaveChanges();
                    LoadPackagings();
                    LoadPackagingsForCalculator();
                    PackagingNameBox.Clear();
                    PackagingPriceBox.Clear();
                    MessageBox.Show("Упаковка добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            private void LoadInsurancesForRefs()
            {
                using var db = new AppDbContext();
                InsurancesGrid.ItemsSource = db.Insurances
                    .AsNoTracking()
                    .ToList();
            }

            private void AddInsurance_Click(object sender, RoutedEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(InsuranceNameBox.Text))
                {
                    MessageBox.Show("Введите название страховки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!decimal.TryParse(InsurancePriceBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Введите корректную цену.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                using var db = new AppDbContext();
                try
                {
                    var insurance = new Insurance
                    {
                        name = InsuranceNameBox.Text.Trim(),
                        price = price
                    };
                    db.Insurances.Add(insurance);
                    db.SaveChanges();
                    LoadInsurances();
                    LoadInsurancesForCalculator();
                    InsuranceNameBox.Clear();
                    InsurancePriceBox.Clear();
                    MessageBox.Show("Страховка добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            // Калькулятор стоимости
            private void LoadTariffsForCalculator()
            {
                using var db = new AppDbContext();
                CalcTariffBox.ItemsSource = db.TransportTariffs
                    .AsNoTracking()
                    .ToList();
                CalcTariffBox.DisplayMemberPath = "name";
                CalcTariffBox.SelectedValuePath = "id";
            }

            private void LoadPackagingsForCalculator()
            {
                using var db = new AppDbContext();
                CalcPackagingBox.ItemsSource = db.Packagings
                    .AsNoTracking()
                    .ToList();
                CalcPackagingBox.DisplayMemberPath = "name";
                CalcPackagingBox.SelectedValuePath = "id";
            }

            private void LoadInsurancesForCalculator()
            {
                using var db = new AppDbContext();
                CalcInsuranceBox.ItemsSource = db.Insurances
                    .AsNoTracking()
                    .ToList();
                CalcInsuranceBox.DisplayMemberPath = "name";
                CalcInsuranceBox.SelectedValuePath = "id";
            }

            private void CalculateCost_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    if (CalcTariffBox.SelectedItem == null)
                    {
                        MessageBox.Show("Выберите тариф.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (!double.TryParse(CalcWeightBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double weight) || weight <= 0)
                    {
                        MessageBox.Show("Введите корректный вес.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (!double.TryParse(CalcVolumeBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double volume) || volume < 0)
                    {
                        MessageBox.Show("Введите корректный объем.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    var tariff = (TransportTariff)CalcTariffBox.SelectedItem;
                    decimal baseCost = tariff.price * (decimal)weight;
                    if (CalcPackagingBox.SelectedItem != null)
                    {
                        var packaging = (Packaging)CalcPackagingBox.SelectedItem;
                        baseCost += packaging.price;
                    }
                    if (CalcInsuranceBox.SelectedItem != null)
                    {
                        var insurance = (Insurance)CalcInsuranceBox.SelectedItem;
                        baseCost += insurance.price;
                    }
                    CalcCostBox.Text = baseCost.ToString("C", CultureInfo.GetCultureInfo("ru-BY"));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при расчете стоимости: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            // Акты выполненных работ
            private void LoadWorkActs()
            {
                using var db = new AppDbContext();

                var acts = db.WorkActs
                    .Include(wa => wa.Counterparty)
                    .Include(wa => wa.Transport)
                    .AsNoTracking()
                    .ToList();

                var cargos = db.Cargos.AsNoTracking().ToList();
                var waybills = db.Waybills.AsNoTracking().ToList();



                WorkActsGrid.ItemsSource = acts.Select(wa =>
                {
                    var markings = (wa.Transport?.markingid ?? "")
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                    var statuses = cargos
                        .Where(c => markings.Contains(c.markingid))
                        .Select(c => c.status)
                        .Distinct();

                    // Ищем маршрутный лист для первого груза из маркировок
                    var waybill = waybills.FirstOrDefault(w =>
                        markings.Any(m => w.markingid.Contains(m)));

                    return new
                    {
                        wa.id,
                        wa.transportid,
                        Counterparty = wa.Counterparty?.organizationname,
                        wa.actnumber,
                        wa.actdate,
                        wa.amount,
                        TransportMarking = wa.Transport?.markingid,
                        TransportCost = wa.Transport?.cost,
                        CargoStatuses = string.Join(", ", statuses),
                        ArrivalDate = waybill?.arrivaldate.ToString("dd.MM.yyyy") ?? "—"
                    };
                }).ToList();
            }

        private void AddWorkAct_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateWorkActForm()) return;
            using var db = new AppDbContext();
            try
            {
                var workAct = new WorkAct
                {
                    transportid = (int)WorkActTransportBox.SelectedValue,
                    counterpartyid = (int)WorkActCounterpartyBox.SelectedValue,
                    actnumber = WorkActNumberBox.Text.Trim(),
                    actdate = DateOnly.FromDateTime(WorkActDateBox.SelectedDate.Value),
                };
                db.WorkActs.Add(workAct);
                db.SaveChanges();

                LoadWorkActs();
                GenerateWorkAct(workAct);  // ← ГЕНЕРАЦИЯ ДОКУМЕНТА
                ClearWorkActForm();

                MessageBox.Show("Акт выполненных работ добавлен и документ создан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearWorkActForm()
            {
                WorkActTransportBox.SelectedItem = null;
                WorkActCounterpartyBox.SelectedItem = null;
                WorkActNumberBox.Clear();
                WorkActDateBox.SelectedDate = null;
            }

            // Акты приема-передачи груза
            private void LoadTransferActs()
            {
                using var db = new AppDbContext();

                var acts = db.TransferActs
                    .Include(ta => ta.Counterparty)
                    .Include(ta => ta.Transport)
                    .AsNoTracking()
                    .ToList();

                var cargos = db.Cargos.AsNoTracking().ToList();
                var waybills = db.Waybills.AsNoTracking().ToList();

                TransferActsGrid.ItemsSource = acts.Select(ta =>
                {
                    var markings = (ta.Transport?.markingid ?? "")
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                    var statuses = cargos
                        .Where(c => markings.Contains(c.markingid))
                        .Select(c => c.status)
                        .Distinct();

                    // Получаем дату прибытия (arrivaldate) из Waybill
                    var waybill = waybills.FirstOrDefault(w =>
                        markings.Any(m => w.markingid.Contains(m)));

                    return new
                    {
                        ta.id,
                        ta.transportid,
                        Counterparty = ta.Counterparty?.fullname,
                        ta.actnumber,
                        ta.actdate,
                        TransportMarking = ta.Transport?.markingid,
                        TransportCost = ta.Transport?.cost,
                        CargoStatuses = string.Join(", ", statuses),
                        ArrivalDate = waybill?.arrivaldate.ToString("dd.MM.yyyy") ?? "—"
                    };
                }).ToList();
            }

        private void AddTransferAct_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateTransferActForm()) return;
            using var db = new AppDbContext();
            try
            {
                var transferAct = new TransferAct
                {
                    transportid = (int)TransferActTransportBox.SelectedValue,
                    counterpartyid = (int)TransferActCounterpartyBox.SelectedValue,
                    actnumber = TransferActNumberBox.Text.Trim(),
                    actdate = DateOnly.FromDateTime(TransferActDateBox.SelectedDate.Value)
                };
                db.TransferActs.Add(transferAct);
                db.SaveChanges();

                LoadTransferActs();
                GenerateTransferAct(transferAct);  // ← ГЕНЕРАЦИЯ ДОКУМЕНТА
                ClearTransferActForm();

                MessageBox.Show("Акт приема-передачи добавлен и документ создан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearTransferActForm()
            {
                TransferActTransportBox.SelectedItem = null;
                TransferActCounterpartyBox.SelectedItem = null;
                TransferActNumberBox.Clear();
                TransferActDateBox.SelectedDate = null;
            }

            // Договоры
            private void LoadContracts()
            {
                using var db = new AppDbContext();
                ContractsGrid.ItemsSource = db.Contracts
                    .Include(c => c.Counterparty)
                    .AsNoTracking()
                    .ToList();
            }

            private void AddContract_Click(object sender, RoutedEventArgs e)
            {
                if (!ValidateContractForm()) return;
                using var db = new AppDbContext();
                try
                {
                    var contract = new Contract
                    {
                        counterpartyid = (int)ContractCounterpartyBox.SelectedValue,
                        contractnumber = ContractNumberBox.Text.Trim(),
                        contractdate = DateOnly.FromDateTime(ContractDateBox.SelectedDate.Value),
                        description = ContractDescriptionBox.Text.Trim()
                    };
                    db.Contracts.Add(contract);
                    db.SaveChanges();
                    LoadContracts();
                    ClearContractForm();
                    MessageBox.Show("Договор добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            private void ClearContractForm()
            {
                ContractCounterpartyBox.SelectedItem = null;
                ContractNumberBox.Clear();
                ContractDateBox.SelectedDate = null;
                ContractDescriptionBox.Clear();
            }

            // Мониторинг
            private void LoadMonitoring()
            {
                using var db = new AppDbContext();
                MonitoringGrid.ItemsSource = db.Transports
                    .Include(t => t.Sender)
                    .Include(t => t.Receiver)
                    .Include(t => t.DepartureTerminal)
                    .Include(t => t.DestinationTerminal)
                    .Select(t => new
                    {
                        t.id,
                        t.markingid,
                        SenderDisplayName = t.Sender.type == "Физ" ? t.Sender.fullname : t.Sender.organizationname,
                        ReceiverDisplayName = t.Receiver.type == "Физ" ? t.Receiver.fullname : t.Receiver.organizationname,
                        t.DepartureTerminal,
                        t.DestinationTerminal,
                        t.weight,
                        t.volume,
                        t.cost
                    })
                    .AsNoTracking()
                    .ToList();
            }

            private void ExportReport_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    string report = "Отчет по перевозкам:\n\n";
                    foreach (var transport in MonitoringGrid.ItemsSource as IEnumerable<dynamic>)
                    {
                        report += $"ID: {transport.id}, Маркировка: {transport.markingid}, Отправитель: {transport.SenderDisplayName}, Получатель: {transport.ReceiverDisplayName}, Вес: {transport.weight}, Объем: {transport.volume}, Стоимость: {transport.cost:C}\n";
                    }
                    File.WriteAllText("report.txt", report);
                    MessageBox.Show("Отчет экспортирован в report.txt!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }


            // Валидация форм
            private bool ValidateIndividualForm()
            {
                if (string.IsNullOrWhiteSpace(FullNameBox.Text) || !IsValidFullName(FullNameBox.Text))
                {
                    MessageBox.Show("Введите корректное ФИО (минимум имя и фамилия, только буквы и дефисы).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (string.IsNullOrWhiteSpace(PassportNumberBox.Text) || !IsValidPassportNumber(PassportNumberBox.Text))
                {
                    MessageBox.Show("Введите корректный номер паспорта (например, AB1234567 для Беларуси (Кириллица)).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (string.IsNullOrWhiteSpace(PassportIssuedByBox.Text))
                {
                    MessageBox.Show("Введите орган, выдавший паспорт.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (!PassportIssuedDateBox.SelectedDate.HasValue || !BirthDateBox.SelectedDate.HasValue)
                {
                    MessageBox.Show("Выберите даты выдачи паспорта и рождения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (PassportIssuedDateBox.SelectedDate.Value < BirthDateBox.SelectedDate.Value.AddYears(14))
                {
                    MessageBox.Show("Дата выдачи паспорта не может быть раньше даты рождения + 14 лет.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (PassportIssuedDateBox.SelectedDate.Value > DateTime.Now)
                {
                    MessageBox.Show("Дата выдачи паспорта не может быть в будущем.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (!IsValidPhone(PhoneBox.Text))
                {
                    MessageBox.Show("Введите корректный номер телефона (например: +375291234567).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (!IsValidEmail(EmailBox.Text))
                {
                    MessageBox.Show("Введите корректный Email.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (string.IsNullOrWhiteSpace(Regestration_adressBox.Text))
                {
                    MessageBox.Show("Введите корректный адрес прописки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                return true;
            }

            private bool ValidateOrganizationForm()
            {
                if (string.IsNullOrWhiteSpace(OrganizationNameBox.Text))
                {
                    MessageBox.Show("Введите название организации.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (string.IsNullOrWhiteSpace(UNPBox.Text) || !IsValidUNP(UNPBox.Text))
                {
                    MessageBox.Show("Введите корректный УНП (9 цифр для Беларуси).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (string.IsNullOrWhiteSpace(LegalAddressBox.Text))
                {
                    MessageBox.Show("Введите юридический адрес.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (string.IsNullOrWhiteSpace(ContactPersonBox.Text) || !IsValidFullName(ContactPersonBox.Text))
                {
                    MessageBox.Show("Введите корректное ФИО контактного лица.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (string.IsNullOrWhiteSpace(ContractNumberBox.Text))
                {
                    MessageBox.Show("Введите номер договора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (!IsValidPhone(OrgPhoneBox.Text))
                {
                    MessageBox.Show("Введите корректный номер телефона (например: +375291234567).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (!IsValidEmail(OrgEmailBox.Text))
                {
                    MessageBox.Show("Введите корректный Email.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                return true;
            }



            private bool ValidateWorkActForm()
            {
                if (WorkActTransportBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите перевозку.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (WorkActCounterpartyBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите юридическое лицо.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (string.IsNullOrWhiteSpace(WorkActNumberBox.Text))
                {
                    MessageBox.Show("Введите номер акта.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (!WorkActDateBox.SelectedDate.HasValue)
                {
                    MessageBox.Show("Выберите дату акта.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
           
                return true;
            }

            private bool ValidateTransferActForm()
            {
                if (TransferActTransportBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите перевозку.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (TransferActCounterpartyBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите физическое лицо.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (string.IsNullOrWhiteSpace(TransferActNumberBox.Text))
                {
                    MessageBox.Show("Введите номер акта.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (!TransferActDateBox.SelectedDate.HasValue)
                {
                    MessageBox.Show("Выберите дату акта.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                return true;
            }

            private void AdminAcceptCargo_Click(object sender, RoutedEventArgs e)
            {
                string markingid = AdminMarkingBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(markingid))
                {
                    MessageBox.Show("Введите номер маркировки!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!double.TryParse(AdminWeightBox.Text, out var weight) || weight <= 0)
                {
                    MessageBox.Show("Введите корректную массу груза!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!double.TryParse(AdminPlacesBox.Text, out var places) || places <= 0)
                {
                    MessageBox.Show("Введите корректное количество мест!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (AdminTerminalBox.SelectedValue == null)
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
                        notes = AdminNotesBox.Text.Trim(),
                        status = "На складе",
                        payment_status = "Не оплачен",
                        terminalid = (int)AdminTerminalBox.SelectedValue
                    };

                    db.Cargos.Add(cargo);
                    db.SaveChanges();
                    MessageBox.Show("Груз принят на склад!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadAdminCargos();
                    LoadMarkingsForTransport();
                    ClearAdminAcceptForm();

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            private void ClearAdminAcceptForm()
            {
                AdminMarkingBox.Clear();
                AdminWeightBox.Clear();
                AdminPlacesBox.Clear();
                AdminNotesBox.Clear();
                AdminTerminalBox.SelectedItem = null;
            }

          
            private void AdminMarkAsPaid_Click(object sender, RoutedEventArgs e)
            {
                string marking = AdminSearchMarkingBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(marking))
                {
                    MessageBox.Show("Введите маркировку!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                using var db = new AppDbContext();
                var cargo = db.Cargos.FirstOrDefault(c => c.markingid == marking);
                if (cargo == null)
                {
                    MessageBox.Show("Груз не найден!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (cargo.payment_status == "Оплачен")
                {
                    MessageBox.Show("Груз уже оплачен!", "Инфо", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                cargo.payment_status = "Оплачен";
                db.SaveChanges();
                MessageBox.Show("Груз отмечен как оплачен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadAdminCargos();
                LoadMarkingsForTransport();
            }


            private void AdminReleaseCargo_Click(object sender, RoutedEventArgs e)
            {
                string marking = AdminSearchMarkingBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(marking))
                {
                    MessageBox.Show("Введите маркировку!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                using var db = new AppDbContext();
                var cargo = db.Cargos.Include(c => c.Terminal).FirstOrDefault(c => c.markingid == marking);
                if (cargo == null)
                {
                    MessageBox.Show("Груз не найден!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (cargo.status != "Доставлен")
                {
                    MessageBox.Show($"Нельзя выдать. Статус: {cargo.status}. Требуется: Доставлен.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (cargo.payment_status != "Оплачен")
                {
                    MessageBox.Show($"Нельзя выдать. Оплата: {cargo.payment_status}. Требуется: Оплачен.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                LoadAdminCargos();
                LoadMarkingsForTransport();
                AdminSearchMarkingBox.Clear();

            }


            private bool ValidateContractForm()
            {
                if (ContractCounterpartyBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите юридическое лицо.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (string.IsNullOrWhiteSpace(ContractNumberBox.Text))
                {
                    MessageBox.Show("Введите номер договора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (!ContractDateBox.SelectedDate.HasValue)
                {
                    MessageBox.Show("Выберите дату договора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (string.IsNullOrWhiteSpace(ContractDescriptionBox.Text))
                {
                    MessageBox.Show("Введите описание договора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                return true;
            }

            private bool IsValidEmail(string email)
            {
                if (string.IsNullOrWhiteSpace(email)) return false;
                return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            }

            private bool IsValidPhone(string phone)
            {
                if (string.IsNullOrWhiteSpace(phone)) return false;
                return Regex.IsMatch(phone, @"^\+?\d{7,15}$");
            }

            private bool IsValidFullName(string fullName)
            {
                if (string.IsNullOrWhiteSpace(fullName)) return false;
                var parts = fullName.Trim().Split(' ');
                return parts.Length >= 2 && parts.All(p => Regex.IsMatch(p, @"^[А-Яа-яЁёA-Za-z-]+$"));
            }

            private bool IsValidPassportNumber(string passport)
            {
                if (string.IsNullOrWhiteSpace(passport)) return false;
                return Regex.IsMatch(passport, @"^[А-Я]{2}\d{7}$");
            }

            private bool IsValidUNP(string unp)
            {
                if (string.IsNullOrWhiteSpace(unp)) return false;
                return Regex.IsMatch(unp, @"^\d{9}$");
            }

            private void LoadTransportsForActs()
            {
                using var db = new AppDbContext();
                var transports = db.Transports
                    .Include(t => t.Cargos)
                    .Select(t => new
                    {
                        t.id,
                        t.markingid,
                        t.cost,
                        CargoStatuses = string.Join(", ", t.Cargos.Select(c => c.status))
                    })
                    .AsNoTracking()
                    .ToList();

                WorkActTransportBox.ItemsSource = transports;
                WorkActTransportBox.DisplayMemberPath = "markingid";
                WorkActTransportBox.SelectedValuePath = "id";

                TransferActTransportBox.ItemsSource = transports;
                TransferActTransportBox.DisplayMemberPath = "markingid";
                TransferActTransportBox.SelectedValuePath = "id";
            }
            // ==================== ЛОГИСТИЧЕСКИЙ ФУНКЦИОНАЛ (из LogistWindow) ====================

            private string _lastSelectedMarkingId;
            private bool _markingsLoaded = false;

            // Загрузка данных для вкладок логиста (вызывать в LoadAllData)
            private void LoadLogistData()
            {
                LoadTransports();           // Список оформленных грузов
                LoadMarkings();             // Для создания м/л
                LoadCarsWithDrivers();      // Машины с водителями
                LoadWaybills();             // Список маршрутных листов
                LoadAssignments();          // Назначения уже есть в админке
            }

            // 1. Список оформленных грузов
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
                    CargoStatus = string.Join(", ", (t.markingid ?? "")
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(m => m.Trim())
                        .Select(m => cargoStatusDict[m].FirstOrDefault() ?? "Неизвестно"))
                }).ToList();
            }

            // 2. Загрузка маркировок для создания маршрутного листа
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
            }

            // 3. Машины с водителями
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

            // 4. Список маршрутных листов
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

            // Кнопка "Создать м/л" в таблице TransportsGrid
            private void CreateWaybill_Click(object sender, RoutedEventArgs e)
            {
                if (sender is Button button && button.Tag is int transportId)
                {
                    HandleTransportSelection(transportId);
                    return;
                }

                // Основная кнопка "Создать маршрутный лист"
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
                        MessageBox.Show($"Машина не может вместить вес груза ({cargo.weight} кг) и общем ({cargo.places}).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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

                    RefreshLogistData();
                    ClearWaybillForm();
                    MessageBox.Show("Маршрутный лист создан! Груз в пути.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            // Переход по кнопке "Создать м/л" из списка перевозок
            private void HandleTransportSelection(int transportId)
            {
                using var db = new AppDbContext();
                var transport = db.Transports.FirstOrDefault(t => t.id == transportId);
                if (transport == null)
                {
                    MessageBox.Show("Перевозка не найдена.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var markingIds = (transport.markingid ?? "")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList();

                var availableCargos = db.Cargos
                    .Where(c => markingIds.Contains(c.markingid) && c.status == "Оформлен")
                    .ToList();

                if (!availableCargos.Any())
                {
                    MessageBox.Show("Нет доступных грузов со статусом 'Оформлен'.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _lastSelectedMarkingId = availableCargos.First().markingid;

                // Переключаемся на вкладку "Создать маршрутный лист"
                var targetTab = MainTabControl.Items.Cast<TabItem>()
                    .FirstOrDefault(t => t.Header?.ToString() == "Создать маршрутный лист");

                if (targetTab != null)
                {
                    MainTabControl.SelectedItem = targetTab;
                }

                // Принудительно обновляем список маркировок
                _markingsLoaded = false;
                LoadMarkings();

                // Устанавливаем выбранную маркировку
                MarkingComboBox.SelectedValue = _lastSelectedMarkingId;
            }

            // Завершение рейса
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

                MessageBox.Show("Рейс завершён! Грузы доставлены.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }


            // Автозаполнение водителя, маршрута и расписания
            private void CarComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                if (CarComboBox.SelectedValue is not int carId) return;

                using var db = new AppDbContext();
                var assignment = db.CarDriverAssignments
                    .Include(cda => cda.Driver)
                    .FirstOrDefault(cda => cda.carid == carId);

                if (assignment != null)
                {
                    DriverInfoTextBlock.Text = $"Водитель: {assignment.Driver.name}";
                    RouteInfoTextBlock.Text = $"Маршрут: {assignment.route}";
                    ScheduleInfoTextBlock.Text = $"Расписание: {assignment.schedule}";
                }
                else
                {
                    DriverInfoTextBlock.Text = "Водитель: не назначен";
                    RouteInfoTextBlock.Text = "Маршрут: не назначен";
                    ScheduleInfoTextBlock.Text = "Расписание: не назначено";
                }
            }

            // Валидация формы маршрутного листа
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

            // Обновление всех данных логиста
            private void RefreshLogistData()
            {
                _markingsLoaded = false;
                LoadTransports();
                LoadMarkings();
                LoadWaybills();
                LoadAdminCargos(); // чтобы обновился статус грузов
                LoadMarkingsForTransport(); // обновить доступные грузы для оформления
            }

            private void ClearWaybillForm()
            {
                MarkingComboBox.SelectedValue = null;
                WaybillNumberBox.Clear();
                CarComboBox.SelectedItem = null;
                DriverInfoTextBlock.Text = "";
                RouteInfoTextBlock.Text = "";
                ScheduleInfoTextBlock.Text = "";
                DepartureDatePicker.SelectedDate = null;
                ArrivalDatePicker.SelectedDate = null;
                NotesBox.Clear();
                _lastSelectedMarkingId = null;
            }

            // При переключении на вкладку "Создать маршрутный лист" — обновить маркировки
            private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                if (e.Source is TabControl && MainTabControl.SelectedItem is TabItem selectedTab)
                {
                    if (selectedTab.Header?.ToString() == "Создать маршрутный лист")
                    {
                        LoadMarkings();
                    }
                    else if (selectedTab.Header?.ToString() == "Список оформленных грузов")
                    {
                        LoadTransports();
                    }
                    else if (selectedTab.Header?.ToString() == "Грузы")
                    {
                        LoadAdminCargos();
                    }
                    // Можно добавить и другие вкладки по необходимости
                }
            }

            private void MarkingComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                _lastSelectedMarkingId = MarkingComboBox.SelectedValue?.ToString();
            }

        // Генерация акта приёма-передачи груза

        private void GenerateTransferAct(TransferAct transferAct)
        {
            using var db = new AppDbContext();
            var transport = db.Transports
                .Include(t => t.Sender).Include(t => t.Receiver)
                .Include(t => t.DepartureTerminal).Include(t => t.DestinationTerminal)
                .FirstOrDefault(t => t.id == transferAct.transportid);

            var counterparty = db.Counterparties.FirstOrDefault(c => c.id == transferAct.counterpartyid);
            if (transport == null || counterparty == null) return;

            var markingIds = transport.markingid.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var cargos = db.Cargos.Where(c => markingIds.Contains(c.markingid)).ToList();

            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Акт_приема-передачи_{transferAct.actnumber}.docx");

            using var doc = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Create(filePath, DocumentFormat.OpenXml.WordprocessingDocumentType.Document);
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();
            var body = mainPart.Document.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Body());

            // Заголовок
            body.AppendChild(Paragraph($"АКТ ПРИЕМА-ПЕРЕДАЧИ ГРУЗА № {transferAct.actnumber}", bold: true, size: 28, center: true));
            body.AppendChild(Paragraph($"от {transferAct.actdate:dd.MM.yyyy} г.", bold: true, size: 28, center: true));
            body.AppendChild(Paragraph(""));

            body.AppendChild(Paragraph("Перевозчик: ООО \"ТранспортПро\", 220005, г. Минск, ул. Платонова, д.27, тел. +375 44 595 25 55"));
            body.AppendChild(Paragraph($"Получатель: {counterparty.fullname}"));
            body.AppendChild(Paragraph(""));

            // Таблица
            var table = CreateTable();
            table.AppendChild(HeaderRow("№", "Маркировка", "Мест", "Вес, кг", "Адрес доставки", "Статус"));

            for (int i = 0; i < cargos.Count; i++)
            {
                var c = cargos[i];
                table.AppendChild(DataRow(
                    (i + 1).ToString(),
                    c.markingid,
                    c.places?.ToString() ?? "0",
                    c.weight?.ToString("F2") ?? "0",
                    transport.DestinationTerminal.name,
                    c.status
                ));
            }

            table.AppendChild(DataRowBold("ИТОГО:", "", transport.volume.ToString(), transport.weight.ToString("F2"), "", ""));
            body.AppendChild(table);

            body.AppendChild(Paragraph(""));
            body.AppendChild(Paragraph("Груз принят в полном объеме, претензий нет."));
            body.AppendChild(Paragraph(""));
            body.AppendChild(Paragraph($"Получатель: _____________________ ({counterparty.fullname})"));
            body.AppendChild(Paragraph("Перевозчик: _____________________ (В.А. Окорокова)"));

            mainPart.Document.Save();
            MessageBox.Show($"Акт приема-передачи сохранён:\n{filePath}", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // АКТ ВЫПОЛНЕННЫХ РАБОТ
        private void GenerateWorkAct(WorkAct workAct)
        {
            using var db = new AppDbContext();
            var transport = db.Transports
                .Include(t => t.Sender).Include(t => t.Receiver)
                .Include(t => t.DepartureTerminal).Include(t => t.DestinationTerminal)
                .FirstOrDefault(t => t.id == workAct.transportid);

            var counterparty = db.Counterparties.FirstOrDefault(c => c.id == workAct.counterpartyid);
            if (transport == null || counterparty == null) return;

            var markingIds = transport.markingid.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var cargos = db.Cargos.Where(c => markingIds.Contains(c.markingid)).ToList();

            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Акт_выполненных_работ_{workAct.actnumber}.docx");

            using var doc = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Create(filePath, DocumentFormat.OpenXml.WordprocessingDocumentType.Document);
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();
            var body = mainPart.Document.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Body());

            body.AppendChild(Paragraph("АКТ ВЫПОЛНЕННЫХ РАБОТ", bold: true, size: 28, center: true));
            body.AppendChild(Paragraph($"№ {workAct.actnumber} от {workAct.actdate:dd.MM.yyyy} г.", bold: true, size: 28, center: true));
            body.AppendChild(Paragraph("г. Минск", center: true));
            body.AppendChild(Paragraph(""));

            body.AppendChild(Paragraph($"Заказчик: {counterparty.organizationname}"));
            body.AppendChild(Paragraph($"УНП: {counterparty.unp}, адрес: {counterparty.legaladdress}"));
            body.AppendChild(Paragraph(""));

            var table = CreateTable();
            table.AppendChild(HeaderRow("№", "№ накладной", "Дата", "Откуда", "Куда", "Вес, кг", "Стоимость, руб.", "Статус"));

            decimal costPerCargo = workAct.amount / Math.Max(1, cargos.Count);

            for (int i = 0; i < cargos.Count; i++)
            {
                var c = cargos[i];
                table.AppendChild(DataRow(
                    (i + 1).ToString(),
                    c.markingid,
                    workAct.actdate.ToString("dd.MM.yyyy"),
                    transport.DepartureTerminal.name,
                    transport.DestinationTerminal.name,
                    c.weight?.ToString("F2") ?? "0",
                    costPerCargo.ToString("F2"),
                    c.status
                ));
            }

            table.AppendChild(DataRowBold("ИТОГО:", "", "", "", "", transport.weight.ToString("F2"), workAct.amount.ToString("F2") ?? "0", ""));
            body.AppendChild(table);

            body.AppendChild(Paragraph(""));
            body.AppendChild(Paragraph($"Всего на сумму: {workAct.amount:F2} руб. (Без НДС)"));
            body.AppendChild(Paragraph(""));
            body.AppendChild(Paragraph("Заказчик: _____________________       Исполнитель: _____________________"));
            body.AppendChild(Paragraph($"           ({counterparty.contactperson})                        (В.А. Окорокова)"));

            mainPart.Document.Save();
            MessageBox.Show($"Акт выполненных работ сохранён:\n{filePath}", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ДЛЯ WORD 

        private DocumentFormat.OpenXml.Wordprocessing.Paragraph Paragraph(string text, bool bold = false, int size = 24, bool center = false)
        {
            var run = new DocumentFormat.OpenXml.Wordprocessing.Run(
                new DocumentFormat.OpenXml.Wordprocessing.Text(text));

            var runProps = new DocumentFormat.OpenXml.Wordprocessing.RunProperties(
                new DocumentFormat.OpenXml.Wordprocessing.RunFonts { Ascii = "Times New Roman" },
                new DocumentFormat.OpenXml.Wordprocessing.FontSize { Val = (size * 2).ToString() } // в half-points
            );

            if (bold)
                runProps.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Bold());

            run.PrependChild(runProps);

            var paragraph = new DocumentFormat.OpenXml.Wordprocessing.Paragraph(run);

            if (center)
            {
                paragraph.ParagraphProperties = new DocumentFormat.OpenXml.Wordprocessing.ParagraphProperties(
                    new DocumentFormat.OpenXml.Wordprocessing.Justification { Val = DocumentFormat.OpenXml.Wordprocessing.JustificationValues.Center });
            }

            return paragraph;
        }

        private DocumentFormat.OpenXml.Wordprocessing.TableCell Cell(string text, bool bold = false)
        {
            var run = new DocumentFormat.OpenXml.Wordprocessing.Run(
                new DocumentFormat.OpenXml.Wordprocessing.Text(text));

            var runProps = new DocumentFormat.OpenXml.Wordprocessing.RunProperties(
                new DocumentFormat.OpenXml.Wordprocessing.RunFonts { Ascii = "Times New Roman" },
                new DocumentFormat.OpenXml.Wordprocessing.FontSize { Val = "24" }
            );

            if (bold)
                runProps.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Bold());

            run.PrependChild(runProps);

            return new DocumentFormat.OpenXml.Wordprocessing.TableCell(
                new DocumentFormat.OpenXml.Wordprocessing.Paragraph(run));
        }

        private DocumentFormat.OpenXml.Wordprocessing.Table CreateTable()
        {
            var table = new DocumentFormat.OpenXml.Wordprocessing.Table();

            var tableProps = new DocumentFormat.OpenXml.Wordprocessing.TableProperties(
                new DocumentFormat.OpenXml.Wordprocessing.TableBorders(
                    new DocumentFormat.OpenXml.Wordprocessing.TopBorder { Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single, Size = 6 },
                    new DocumentFormat.OpenXml.Wordprocessing.BottomBorder { Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single, Size = 6 },
                    new DocumentFormat.OpenXml.Wordprocessing.LeftBorder { Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single, Size = 6 },
                    new DocumentFormat.OpenXml.Wordprocessing.RightBorder { Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single, Size = 6 },
                    new DocumentFormat.OpenXml.Wordprocessing.InsideHorizontalBorder { Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single, Size = 6 },
                    new DocumentFormat.OpenXml.Wordprocessing.InsideVerticalBorder { Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single, Size = 6 }
                )
            );
            table.AppendChild(tableProps);
            return table;
        }

        private DocumentFormat.OpenXml.Wordprocessing.TableRow HeaderRow(params string[] headers)
        {
            var row = new DocumentFormat.OpenXml.Wordprocessing.TableRow();
            foreach (var h in headers)
                row.AppendChild(Cell(h, bold: true));
            return row;
        }

        private DocumentFormat.OpenXml.Wordprocessing.TableRow DataRow(params string[] cells)
        {
            var row = new DocumentFormat.OpenXml.Wordprocessing.TableRow();
            foreach (var cell in cells)
                row.AppendChild(Cell(cell));
            return row;
        }

        private DocumentFormat.OpenXml.Wordprocessing.TableRow DataRowBold(params string[] cells)
        {
            var row = new DocumentFormat.OpenXml.Wordprocessing.TableRow();
            foreach (var cell in cells)
                row.AppendChild(Cell(cell, bold: true));
            return row;
        }
    }
    }