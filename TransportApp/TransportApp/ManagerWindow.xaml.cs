using Microsoft.EntityFrameworkCore;
using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using TransportApp.Models;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace TransportApp
{
    public partial class ManagerWindow : Window
    {
        public ManagerWindow()
        {
            InitializeComponent();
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
            LoadTariffsForCalculator();
            LoadPackagingsForCalculator();
            LoadInsurancesForCalculator();
            LoadWorkActs();
            LoadTransferActs();
            LoadContracts();
            LoadTransportsForActs();
            //LoadCargos();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }

        // ====================== КОНТРАГЕНТЫ ======================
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
            if (string.IsNullOrWhiteSpace(FullNameBox.Text) || !IsValidFullName(FullNameBox.Text))
            {
                MessageBox.Show("Введите корректное ФИО (минимум имя и фамилия, только буквы и дефисы).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(PassportNumberBox.Text) || !IsValidPassportNumber(PassportNumberBox.Text))
            {
                MessageBox.Show("Введите корректный номер паспорта (например, AB1234567 для Беларуси).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(PassportIssuedByBox.Text))
            {
                MessageBox.Show("Введите орган, выдавший паспорт.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!PassportIssuedDateBox.SelectedDate.HasValue || !BirthDateBox.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите даты выдачи паспорта и рождения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (PassportIssuedDateBox.SelectedDate.Value < BirthDateBox.SelectedDate.Value.AddYears(14))
            {
                MessageBox.Show("Дата выдачи паспорта не может быть раньше даты рождения + 14 лет.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (PassportIssuedDateBox.SelectedDate.Value > DateTime.Now)
            {
                MessageBox.Show("Дата выдачи паспорта не может быть в будущем.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!IsValidPhone(PhoneBox.Text))
            {
                MessageBox.Show("Введите корректный номер телефона (например: +375291234567).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!IsValidEmail(EmailBox.Text))
            {
                MessageBox.Show("Введите корректный Email.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(regestration_adress.Text))
            {
                MessageBox.Show("Введите корректный адрес прописки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();
            db.Counterparties.Add(new Counterparty
            {
                type = "Физ",
                fullname = FullNameBox.Text.Trim(),
                passportnumber = PassportNumberBox.Text.Trim(),
                passportissuedby = PassportIssuedByBox.Text.Trim(),
                passportissueddate = DateOnly.FromDateTime(PassportIssuedDateBox.SelectedDate.Value),
                birthdate = DateOnly.FromDateTime(BirthDateBox.SelectedDate.Value),
                phone = PhoneBox.Text.Trim(),
                email = EmailBox.Text.Trim(),
                regestration_adress = regestration_adress.Text.Trim()
            });
            db.SaveChanges();
            LoadIndividuals();
            ClearIndividualForm();
            MessageBox.Show("Физ. лицо добавлено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AddOrganization_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(OrganizationNameBox.Text) ||
                string.IsNullOrWhiteSpace(UNPBox.Text) || !IsValidUNP(UNPBox.Text) ||
                !IsValidPhone(OrgPhoneBox.Text) || !IsValidEmail(OrgEmailBox.Text))
            {
                MessageBox.Show("Проверьте поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();
            db.Counterparties.Add(new Counterparty
            {
                type = "Юр",
                organizationname = OrganizationNameBox.Text.Trim(),
                unp = UNPBox.Text.Trim(),
                legaladdress = LegalAddressBox.Text.Trim(),
                contactperson = ContactPersonBox.Text.Trim(),
                contractnumber = ContractNumberBox.Text.Trim(),
                phone = OrgPhoneBox.Text.Trim(),
                email = OrgEmailBox.Text.Trim()
            });
            db.SaveChanges();
            LoadOrganizations();
            ClearOrganizationForm();
            MessageBox.Show("Юр. лицо добавлено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ClearIndividualForm()
        {
            FullNameBox.Text = string.Empty;
            PassportNumberBox.Text = string.Empty;
            PassportIssuedByBox.Text = string.Empty;
            PassportIssuedDateBox.SelectedDate = null;
            BirthDateBox.SelectedDate = null;
            PhoneBox.Text = string.Empty;
            EmailBox.Text = string.Empty;
            regestration_adress.Text = string.Empty;

            // Опционально: снять фокус и подсветку ошибок
            FullNameBox.Focus();
        }
        private void ClearOrganizationForm()
        {
            OrganizationNameBox.Text = string.Empty;
            UNPBox.Text = string.Empty;
            LegalAddressBox.Text = string.Empty;
            ContactPersonBox.Text = string.Empty;
            ContractNumberBox.Text = string.Empty;
            OrgPhoneBox.Text = string.Empty;
            OrgEmailBox.Text = string.Empty;

            // Опционально: вернуть фокус на первое поле
            OrganizationNameBox.Focus();
        }

        private void FilterIndividuals_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = FilterIndividualsBox.Text.Trim().ToLower();
            using var db = new AppDbContext();
            IndividualsGrid.ItemsSource = db.Counterparties
                .Where(c => c.type == "Физ" && EF.Functions.Like(c.fullname ?? "", $"%{filter}%"))
                .Select(c => new { c.id, c.fullname, c.passportnumber, c.passportissuedby, c.passportissueddate, c.birthdate, c.phone, c.email })
                .AsNoTracking()
                .ToList();
        }

        private void FilterOrganizations_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = FilterOrganizationsBox.Text.Trim().ToLower();
            using var db = new AppDbContext();
            OrganizationsGrid.ItemsSource = db.Counterparties
                .Where(c => c.type == "Юр" && EF.Functions.Like(c.organizationname ?? "", $"%{filter}%"))
                .Select(c => new { c.id, c.organizationname, c.unp, c.legaladdress, c.contactperson, c.contractnumber, c.phone, c.email })
                .AsNoTracking()
                .ToList();
        }

        // ====================== ОФОРМИТЬ ПЕРЕВОЗКУ ======================
        private void LoadMarkingsForTransport()
        {
            using var db = new AppDbContext();

            var transports = db.Transports
                .Include(t => t.Sender)
                .Include(t => t.Receiver)
                .AsNoTracking()
                .ToDictionary(t => t.id, t => t);

            var cargos = db.Cargos
                .Include(c => c.Terminal)
                .AsNoTracking()
                .ToList();

            var result = cargos.Select(c =>
            {
                transports.TryGetValue(c.transportid ?? -1, out var t);

                return new
                {
                    c.markingid,
                    c.status,
                    c.weight,
                    c.places,
                    c.notes,
                    TerminalName = c.Terminal?.name ?? "—",

                    SenderName = t?.Sender != null
                        ? (t.Sender.type == "Физ" ? t.Sender.fullname : t.Sender.organizationname)
                        : "—",

                    ReceiverName = t?.Receiver != null
                        ? (t.Receiver.type == "Физ" ? t.Receiver.fullname : t.Receiver.organizationname)
                        : "—"
                };
            })
            .OrderBy(x => x.markingid)
            .ToList();

            MarkingGrid.ItemsSource = result;
        }


        private void MarkingGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            double totalWeight = 0, totalVolume = 0;
            foreach (var item in MarkingGrid.SelectedItems)  // ← var вместо Cargo
            {
                // Доступ через рефлексию или кастинг к анонимному типу
                var cargoItem = item as dynamic;
                totalWeight += cargoItem?.weight ?? 0;
                totalVolume += cargoItem?.places ?? 0;
            }
            WeightBox.Text = totalWeight.ToString("F2");
            VolumeBox.Text = totalVolume.ToString("F2");
        }

        private void SenderBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SenderBox.SelectedItem is not { } selectedItem) return;

            var selectedType = selectedItem.GetType();
            var typeProperty = selectedType.GetProperty("type");
            if (typeProperty == null) return;

            string type = typeProperty.GetValue(selectedItem) as string;
            if (string.IsNullOrEmpty(type)) return;

            using var db = new AppDbContext();
            var list = db.Counterparties
                .Where(c => c.type == type)
                .Select(c => new
                {
                    c.id,
                    DisplayName = c.type == "Физ" ? c.fullname : c.organizationname,
                    c.type
                })
                .AsNoTracking()
                .ToList();

            ReceiverBox.ItemsSource = list;
            ReceiverBox.DisplayMemberPath = "DisplayName";
            ReceiverBox.SelectedValuePath = "id";
        }

        private void LoadCounterpartiesForTransport()
        {
            using var db = new AppDbContext();
            var counterparties = db.Counterparties
                .Select(c => new { c.id, DisplayName = c.type == "Физ" ? c.fullname : c.organizationname, c.type })
                .AsNoTracking()
                .ToList();

            SenderBox.ItemsSource = counterparties;
            SenderBox.DisplayMemberPath = "DisplayName";
            SenderBox.SelectedValuePath = "id";

            // Для актов
            WorkActCounterpartyBox.ItemsSource = db.Counterparties.Where(c => c.type == "Юр").AsNoTracking().ToList();
            WorkActCounterpartyBox.DisplayMemberPath = "organizationname";
            WorkActCounterpartyBox.SelectedValuePath = "id";

            TransferActCounterpartyBox.ItemsSource = db.Counterparties.Where(c => c.type == "Физ").AsNoTracking().ToList();
            TransferActCounterpartyBox.DisplayMemberPath = "fullname";
            TransferActCounterpartyBox.SelectedValuePath = "id";

            ContractCounterpartyBox.ItemsSource = db.Counterparties.Where(c => c.type == "Юр").AsNoTracking().ToList();
            ContractCounterpartyBox.DisplayMemberPath = "organizationname";
            ContractCounterpartyBox.SelectedValuePath = "id";
        }

        private void LoadTerminals()
        {
            using var db = new AppDbContext();
            var terminals = db.Terminals.AsNoTracking().ToList();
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

        private void LoadPackagings()
        {
            using var db = new AppDbContext();
            PackagingBox.ItemsSource = db.Packagings.AsNoTracking().ToList();
            PackagingBox.DisplayMemberPath = "name";
            PackagingBox.SelectedValuePath = "id";
        }

        private void LoadInsurances()
        {
            using var db = new AppDbContext();
            InsuranceBox.ItemsSource = db.Insurances.AsNoTracking().ToList();
            InsuranceBox.DisplayMemberPath = "name";
            InsuranceBox.SelectedValuePath = "id";
        }

        private int GetDriverIdFromCar(int carId)
        {
            using var db = new AppDbContext();
            var assignment = db.CarDriverAssignments.FirstOrDefault(cda => cda.carid == carId);
            if (assignment == null)
                throw new InvalidOperationException("У машины нет назначенного водителя.");
            return assignment.driverid;
        }

        private void CreateTransport_Click(object sender, RoutedEventArgs e)
        {
            if (MarkingGrid.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите маркировки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Список выбранных маркировок (строки)
            var selectedMarkings = MarkingGrid.SelectedItems.Cast<dynamic>().Select(c => (string)c.markingid).ToList();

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
                    db.Entry(cargo).State = EntityState.Modified;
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
                };

                db.Transports.Add(transport);

                // 3) Всё сохраняем одним SaveChanges (атомарно)
                db.SaveChanges();

                foreach (var cargo in cargosInDb)
                {
                    cargo.transportid = transport.id;
                    db.Entry(cargo).State = EntityState.Modified;
                }
                db.SaveChanges();

                // 4) Обновляем UI
                LoadMarkingsForTransport();
                ClearTransportForm();
                LoadTransportsForActs();

                MessageBox.Show("Перевозка оформлена! Статусы грузов — 'Оформлен'.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                string err = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Ошибка: " + err, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private void ClearTransportForm()
        {
            MarkingGrid.SelectedItems.Clear();
            SenderBox.SelectedItem = null;
            ReceiverBox.SelectedItem = null;
            DepartureTerminalBox.SelectedItem = null;
            DestinationTerminalBox.SelectedItem = null;
            DescriptionBox.Clear();
            WeightBox.Clear();
            VolumeBox.Clear();
            PackagingBox.SelectedItem = null;
            InsuranceBox.SelectedItem = null;
            CostBox.Clear();
        }

        // ====================== ВАЛИДАЦИЯ ======================
        private bool IsValidEmail(string email) => !string.IsNullOrWhiteSpace(email) && Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private bool IsValidPhone(string phone) => !string.IsNullOrWhiteSpace(phone) && Regex.IsMatch(phone, @"^\+?\d{7,15}$");
        private bool IsValidFullName(string name) => !string.IsNullOrWhiteSpace(name) && name.Trim().Split(' ').Length >= 2 && name.All(c => char.IsLetter(c) || c == ' ' || c == '-');
        private bool IsValidPassportNumber(string p) => Regex.IsMatch(p, @"^[A-Z]{2}\d{7}$");
        private bool IsValidUNP(string unp) => Regex.IsMatch(unp, @"^\d{9}$");

        // ======= Справочники =======
        private void LoadTariffs()
        {
            using var db = new AppDbContext();
            TariffsGrid.ItemsSource = db.TransportTariffs
                .AsNoTracking()
                .ToList();
        }

        

        private void LoadPackagingsForRefs()
        {
            using var db = new AppDbContext();
            PackagingsGrid.ItemsSource = db.Packagings
                .AsNoTracking()
                .ToList();
        }

        

        private void LoadInsurancesForRefs()
        {
            using var db = new AppDbContext();
            InsurancesGrid.ItemsSource = db.Insurances
                .AsNoTracking()
                .ToList();
        }



        // ======= Калькулятор стоимости =======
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
                var culture = CultureInfo.GetCultureInfo("ru-BY");
                string weightText = CalcWeightBox.Text.Trim().Replace(".", ",");
                string volumeText = CalcVolumeBox.Text.Trim().Replace(".", ",");
                if (!double.TryParse(weightText, NumberStyles.Any, culture, out double weight) || weight <= 0)
                {
                    MessageBox.Show("Введите корректный вес (используйте запятую для десятичной части, например, 100,5).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!double.TryParse(volumeText, NumberStyles.Any, culture, out double volume) || volume < 0)
                {
                    MessageBox.Show("Введите корректный объем (используйте запятую для десятичной части, например, 1,2).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                CalcCostBox.Text = baseCost.ToString("C", culture);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расчете стоимости: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ======= Акты выполненных работ =======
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
            if (WorkActTransportBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите перевозку.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (WorkActCounterpartyBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите юридическое лицо.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(WorkActNumberBox.Text))
            {
                MessageBox.Show("Введите номер акта.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!WorkActDateBox.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату акта.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
           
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
                GenerateWorkAct(workAct); // Вызов метода генерации документа
                ClearWorkActForm();
                MessageBox.Show("Акт выполненных работ добавлен и документ создан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearWorkActForm()
        {
            WorkActTransportBox.SelectedItem = null;
            WorkActCounterpartyBox.SelectedItem = null;
            WorkActNumberBox.Clear();
            WorkActDateBox.SelectedDate = null;
        }

        // ======= Акты приема-передачи груза =======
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
            if (TransferActTransportBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите перевозку.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (TransferActCounterpartyBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите физическое лицо.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(TransferActNumberBox.Text))
            {
                MessageBox.Show("Введите номер акта.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!TransferActDateBox.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату акта.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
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
                GenerateTransferAct(transferAct); // Вызов метода генерации документа
                ClearTransferActForm();
                MessageBox.Show("Акт приема-передачи добавлен и документ создан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearTransferActForm()
        {
            TransferActTransportBox.SelectedItem = null;
            TransferActCounterpartyBox.SelectedItem = null;
            TransferActNumberBox.Clear();
            TransferActDateBox.SelectedDate = null;
        }

        // ======= Договоры с юр. лицами =======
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
            if (ContractCounterpartyBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите юридическое лицо.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(ContractNumberBox_1.Text))
            {
                MessageBox.Show("Введите номер договора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!ContractDateBox.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату договора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(ContractDescriptionBox.Text))
            {
                MessageBox.Show("Введите описание договора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            using var db = new AppDbContext();
            try
            {
                var contract = new Contract
                {
                    counterpartyid = (int)ContractCounterpartyBox.SelectedValue,
                    contractnumber = ContractNumberBox_1.Text.Trim(),
                    contractdate = DateOnly.FromDateTime(ContractDateBox.SelectedDate.Value),
                    description = ContractDescriptionBox.Text.Trim()
                };
                db.Contracts.Add(contract);
                db.SaveChanges();
                LoadContracts();
                GenerateContract(contract); // Генерация документа
                ClearContractForm();
                MessageBox.Show("Договор добавлен и документ создан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearContractForm()
        {
            ContractCounterpartyBox.SelectedItem = null;
            ContractNumberBox.Clear();
            ContractDateBox.SelectedDate = null;
            ContractDescriptionBox.Clear();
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

        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedTab = (sender as TabControl)?.SelectedItem as TabItem;
            if (selectedTab != null)
            {
                Console.WriteLine($"Переключено на вкладку: {selectedTab.Header}");
            }
        }
        private void GenerateTransferAct(TransferAct transferAct)
        {
            using var db = new AppDbContext();
            var transport = db.Transports
                .Include(t => t.Sender)
                .Include(t => t.Receiver)
                .Include(t => t.DepartureTerminal)
                .Include(t => t.DestinationTerminal)
                .FirstOrDefault(t => t.id == transferAct.transportid);
            var counterparty = db.Counterparties.FirstOrDefault(c => c.id == transferAct.counterpartyid);
            if (transport == null || counterparty == null)
            {
                MessageBox.Show("Не удалось найти данные для акта.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var markingIds = transport.markingid.Split(',').Select(id => id.Trim()).ToList();
            var cargos = db.Cargos
                .AsNoTracking()
                .ToList()
                .Where(c => markingIds.Contains(c.markingid))
                .ToList();
            try
            {
                string filePath = $"Акт_приема_передачи_{transferAct.actnumber}.docx";
                using (WordprocessingDocument doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document))
                {
                    MainDocumentPart mainPart = doc.AddMainDocumentPart();
                    mainPart.Document = new Document();
                    Body body = new Body();
                    // Заголовок
                    Paragraph header = new Paragraph(
                        new Run(
                            new Text($"Акт приема-передачи № {transferAct.actnumber} от {transferAct.actdate.ToString("dd.MM.yyyy")} г.")
                        )
                        {
                            RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "28" }, new RunFonts() { Ascii = "Times New Roman" })
                        }
                    )
                    { ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center }) };
                    body.Append(header);
                    body.Append(new Paragraph()); // Пустая строка
                                                  // Отправитель
                    body.Append(new Paragraph(
                        new Run(
                            new Text($"Отправитель: {(transport.Sender.type == "Физ" ? transport.Sender.fullname : transport.Sender.organizationname)}, " +
                                     $"{transport.Sender.legaladdress}, {transport.Sender.phone}, {transport.Sender.email}")
                        )
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    // Перевозчик
                    body.Append(new Paragraph(
                        new Run(
                            new Text("Перевозчик: ООО \"ТранспортПро\", 220005, г. Минск, ул. Платонова, д.27, +375445952555, lera.okorokova@gmail.com")
                        )
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph());
                    // Таблица
                    Table table = new Table();
                    TableProperties tableProps = new TableProperties(
                        new TableBorders(
                            new TopBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                            new BottomBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                            new LeftBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                            new RightBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                            new InsideHorizontalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                            new InsideVerticalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 }
                        ),
                        new TableJustification() { Val = TableRowAlignmentValues.Center }
                    );
                    table.Append(tableProps);
                    // Заголовки таблицы (добавлен "Статус")
                    string[] headers = { "№ п.п.", "№ маркировки", "Получатель", "Адрес разгрузки груза", "Кол-во мест", "Вес Брутто, кг",
                                "Вес Нетто, кг", "Объем Брутто, куб.м.", "Объем Нетто, куб.м.", "Характер груза", "Стоимость", "Статус" };
                    TableRow headerRow = new TableRow();
                    foreach (var headerText in headers)
                    {
                        headerRow.Append(new TableCell(
                            new Paragraph(
                                new Run(new Text(headerText))
                                {
                                    RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" })
                                }
                            )
                            { ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center }) }
                        ));
                    }
                    table.Append(headerRow);
                    // Заполнение таблицы (стоимость разделена по грузам, добавлен статус)
                    decimal costPerCargo = transport.cost / cargos.Count;
                    for (int i = 0; i < cargos.Count; i++)
                    {
                        var cargo = cargos[i];
                        TableRow row = new TableRow();
                        row.Append(
                            new TableCell(new Paragraph(new Run(new Text((i + 1).ToString())) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(cargo.markingid)) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(transport.Receiver.type == "Физ" ? transport.Receiver.fullname : transport.Receiver.organizationname)) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(transport.DestinationTerminal.name)) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(cargo.places.ToString())) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(cargo.weight.ToString())) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(cargo.weight.ToString())) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(cargo.places.ToString())) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(cargo.places.ToString())) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(transport.description)) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(costPerCargo.ToString("F2"))) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(cargo.status)) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })) // Добавлен статус
                        );
                        table.Append(row);
                    }
                    // Итог (добавлена пустая ячейка для статуса)
                    TableRow totalRow = new TableRow();
                    totalRow.Append(
                        new TableCell(new Paragraph(new Run(new Text("Итого")) { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                        new TableCell(), new TableCell(), new TableCell(),
                        new TableCell(),
                        new TableCell(new Paragraph(new Run(new Text(transport.weight.ToString())) { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                        new TableCell(),
                        new TableCell(new Paragraph(new Run(new Text(transport.volume.ToString())) { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                        new TableCell(),
                        new TableCell(),
                        new TableCell(new Paragraph(new Run(new Text(transport.cost.ToString("F2"))) { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                        new TableCell() // Пустая для статуса
                    );
                    table.Append(totalRow);
                    body.Append(table);
                    body.Append(new Paragraph());
                    // Получатель
                    body.Append(new Paragraph(
                        new Run(new Text($"Получатель: {counterparty.fullname}, _________________________ (ФИО, подпись)"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    mainPart.Document.Append(body);
                    doc.Save();
                }
                MessageBox.Show($"Акт приема-передачи №{transferAct.actnumber} создан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании документа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void GenerateWorkAct(WorkAct workAct)
        {
            using var db = new AppDbContext();
            var transport = db.Transports
                .Include(t => t.Sender)
                .Include(t => t.Receiver)
                .Include(t => t.DepartureTerminal)
                .Include(t => t.DestinationTerminal)
                .FirstOrDefault(t => t.id == workAct.transportid);
            var counterparty = db.Counterparties.FirstOrDefault(c => c.id == workAct.counterpartyid);
            if (transport == null || counterparty == null)
            {
                MessageBox.Show("Не удалось найти данные для акта.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var markingIds = transport.markingid.Split(',').Select(id => id.Trim()).ToList();
            var cargos = db.Cargos
                .AsNoTracking()
                .ToList()
                .Where(c => markingIds.Contains(c.markingid))
                .ToList();
            try
            {
                string filePath = $"Акт_выполненных_работ_{workAct.actnumber}.docx";
                using (WordprocessingDocument doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document))
                {
                    MainDocumentPart mainPart = doc.AddMainDocumentPart();
                    mainPart.Document = new Document();
                    Body body = new Body();
                    // Исполнитель
                    body.Append(new Paragraph(
                        new Run(new Text("ИСПОЛНИТЕЛЬ: Общество с ограниченной ответственностью \"ТранспортПро\""))
                        { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("220005, г. Минск, ул. Платонова, д.27"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("УНП 111111111"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("ЗАО \"МТБАНК\", 220007, г. Минск, ул. Толстого, 10"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("р/с BY00MTBK00000000000000000000"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("Код Банка: MTBKBY22"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("Тел.: +375 44 595 25 55"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph());
                    // Клиент
                    body.Append(new Paragraph(
                        new Run(new Text($"КЛИЕНТ: {counterparty.organizationname}, {counterparty.legaladdress}, {counterparty.unp}, {counterparty.phone}, {counterparty.email}"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph());
                    // Заголовок
                    body.Append(new Paragraph(
                        new Run(new Text($"Акт выполненных работ №{workAct.actnumber} от {workAct.actdate.ToString("dd.MM.yyyy")} г."))
                        { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "28" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    )
                    { ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center }) });
                    body.Append(new Paragraph(
                        new Run(new Text("г. Минск"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    )
                    { ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center }) });
                    // Основание
                    body.Append(new Paragraph(
                        new Run(new Text($"Основание для составления: договор №{counterparty.contractnumber} от {DateOnly.FromDateTime(DateTime.Now).ToString("dd.MM.yyyy")} г."))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text($"Исполнитель и Клиент составили настоящий акт о том, что за период с {DateOnly.FromDateTime(DateTime.Now).ToString("dd.MM.yyyy")} г. по {workAct.actdate.ToString("dd.MM.yyyy")} г., были оказаны услуги по доставке отправлений согласно накладным (маркировкам) \"ТранспортПро\":"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    // Таблица (добавлен "Статус")
                    Table table = new Table();
                    TableProperties tableProps = new TableProperties(
                        new TableBorders(
                            new TopBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                            new BottomBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                            new LeftBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                            new RightBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                            new InsideHorizontalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                            new InsideVerticalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 }
                        ),
                        new TableJustification() { Val = TableRowAlignmentValues.Center }
                    );
                    table.Append(tableProps);
                    // Заголовки таблицы
                    string[] headers = { "№", "Дата", "№ накл. (маркировки)", "Город отправления", "Город доставки",
                                "Вес, кг.", "Сумма, руб.коп.", "Ставка НДС, %", "Сумма НДС, руб.коп.", "Стоимость с НДС, руб.коп.", "Статус" };
                    TableRow headerRow = new TableRow();
                    foreach (var headerText in headers)
                    {
                        headerRow.Append(new TableCell(
                            new Paragraph(
                                new Run(new Text(headerText))
                                { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                            )
                            { ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center }) }
                        ));
                    }
                    table.Append(headerRow);
                    // Заполнение таблицы (добавлен статус)
                    for (int i = 0; i < cargos.Count; i++)
                    {
                        var cargo = cargos[i];
                        decimal amountPerCargo = workAct.amount / cargos.Count;
                        TableRow row = new TableRow();
                        row.Append(
                            new TableCell(new Paragraph(new Run(new Text((i + 1).ToString())) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(workAct.actdate.ToString("dd.MM.yyyy"))) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(cargo.markingid)) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(transport.DepartureTerminal.name)) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(transport.DestinationTerminal.name)) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(cargo.weight.ToString())) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(amountPerCargo.ToString("F2"))) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text("Без НДС")) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text("-")) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(amountPerCargo.ToString("F2"))) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                            new TableCell(new Paragraph(new Run(new Text(cargo.status)) { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })) // Добавлен статус
                        );
                        table.Append(row);
                    }
                    // Итог (добавлена пустая ячейка для статуса)
                    TableRow totalRow = new TableRow();
                    totalRow.Append(
                        new TableCell(new Paragraph(new Run(new Text("Итого")) { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                        new TableCell(), new TableCell(), new TableCell(), new TableCell(),
                        new TableCell(new Paragraph(new Run(new Text(transport.weight.ToString())) { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                        new TableCell(new Paragraph(new Run(new Text(workAct.amount.ToString("F2"))) { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                        new TableCell(new Paragraph(new Run(new Text("Без НДС")) { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                        new TableCell(),
                        new TableCell(new Paragraph(new Run(new Text(workAct.amount.ToString("F2"))) { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) })),
                        new TableCell() // Пустая для статуса
                    );
                    table.Append(totalRow);
                    body.Append(table);
                    body.Append(new Paragraph());
                    // Итоговая сумма
                    body.Append(new Paragraph(
                        new Run(new Text($"ИТОГО к оплате: {workAct.amount:F2} рубль {((int)(workAct.amount % 1 * 100)):D2} копеек."))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("НДС: Без НДС (УСН ст. 329 НК РБ)"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("Настоящий Акт сдачи-приемки услуг по доставке отправлений составлен в 2 (двух) экземплярах, по одному для каждой из Сторон, и вступает в силу с даты его подписания Сторонами."))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    // Подписи
                    body.Append(new Paragraph());
                    body.Append(new Paragraph(
                        new Run(new Text($"КЛИЕНТ: _________________________ ({counterparty.contactperson})"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("ИСПОЛНИТЕЛЬ: ООО \"ТранспортПро\""))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("_________________________ (В.А. Окорокова)"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    mainPart.Document.Append(body);
                    doc.Save();
                }
                MessageBox.Show($"Акт выполненных работ №{workAct.actnumber} создан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании документа: {ex.Message}\nStackTrace: {ex.StackTrace}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GenerateContract(Contract contract)
        {
            using var db = new AppDbContext();
            var counterparty = db.Counterparties.FirstOrDefault(c => c.id == contract.counterpartyid);
            if (counterparty == null)
            {
                MessageBox.Show("Не удалось найти данные для договора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                string filePath = $"Договор_{contract.contractnumber}.docx";
                using (WordprocessingDocument doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document))
                {
                    MainDocumentPart mainPart = doc.AddMainDocumentPart();
                    mainPart.Document = new Document();
                    Body body = new Body();

                    // Заголовок
                    body.Append(new Paragraph(
                        new Run(new Text($"ДОГОВОР № {contract.contractnumber}"))
                        { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "28" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    )
                    { ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center }) });
                    body.Append(new Paragraph(
                        new Run(new Text("О ПРЕДОСТАВЛЕНИИ УСЛУГ ПО ДОСТАВКЕ"))
                        { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "28" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    )
                    { ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center }) });
                    body.Append(new Paragraph());

                    // Место и дата
                    body.Append(new Paragraph(
                        new Run(new Text("г. Минск"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    )
                    { ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Right }) });
                    body.Append(new Paragraph(
                        new Run(new Text($"«{contract.contractdate.ToString("dd")}» {contract.contractdate.ToString("MMMM yyyy")} г."))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    )
                    { ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Right }) });

                    // Стороны
                    body.Append(new Paragraph(
                        new Run(new Text($"ООО «ТранспортПро», именуемое в дальнейшем “Исполнитель”, в лице Окороковой В.А., действующего на основании Устава, с одной стороны, и {counterparty.organizationname}, именуемое в дальнейшем “Клиент”, в лице {counterparty.contactperson}, действующего на основании Устава, с другой стороны, а вместе именуемые Стороны, заключили настоящий договор о нижеследующем:"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));

                    // Предмет договора
                    body.Append(new Paragraph(
                        new Run(new Text("1. ПРЕДМЕТ ДОГОВОРА"))
                        { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("1.1. Исполнитель предоставляет Клиенту, в период действия настоящего Договора, комплекс услуг по доставке грузов по принципу «от терминала до терминала» в зоне обслуживания Исполнителя, как в прямом, так и в обратном направлении (в дальнейшем в целом – услуги)."))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("1.2. Исполнитель вправе привлечь к исполнению своих обязанностей по настоящему договору третьих лиц, за действия которых он отвечает, как за собственные. Все выплаты, производимые третьим лицам во исполнения настоящего Договора, являются собственными издержками Исполнителя и включены в стоимость его услуг."))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));

                    // Общие положения
                    body.Append(new Paragraph(
                        new Run(new Text("2. ОБЩИЕ ПОЛОЖЕНИЯ"))
                        { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("2.1. Исполнитель принимает к доставке грузы документарного и не документарного характера."))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));

                    // Юридические адреса и реквизиты
                    body.Append(new Paragraph(
                        new Run(new Text("12. ЮРИДИЧЕСКИЕ АДРЕСА И БАНКОВСКИЕ РЕКВИЗИТЫ СТОРОН"))
                        { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text($"Клиент: {counterparty.organizationname}, {counterparty.legaladdress}, УНП {counterparty.unp}, тел. {counterparty.phone}, email: {counterparty.email}"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("Исполнитель: ООО «ТранспортПро», 220005, г. Минск, ул. Платонова, 27, р/с BY00MTBK00000000000000000000 в ЗАО «МТБанк», г. Минск, ул. Толстого, 10, BIC MTBKBY22, УНП 111111111, Тел. +375(44)5952555, Email: lera.okorokova@gmail.com"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));

                    // Подписи
                    body.Append(new Paragraph());
                    body.Append(new Paragraph(
                        new Run(new Text($"Клиент: _________________________ ({counterparty.contactperson})"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("Исполнитель: _________________________ (В.А. Окорокова)"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));

                    // Приложение
                    body.Append(new Paragraph(
                        new Run(new Text("Приложение №1"))
                        { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text($"К ДОГОВОРУ № {contract.contractnumber}"))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("Предметы, запрещенные к пересылке"))
                        { RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));
                    body.Append(new Paragraph(
                        new Run(new Text("1. Запрещено пересылать письма с вложением предметов, подлежащих обложению таможенными пошлинами."))
                        { RunProperties = new RunProperties(new FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman" }) }
                    ));

                    mainPart.Document.Append(body);
                    doc.Save();
                }

                MessageBox.Show($"Договор №{contract.contractnumber} создан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании документа: {ex.Message}\nStackTrace: {ex.StackTrace}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}