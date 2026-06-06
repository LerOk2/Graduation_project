using Microsoft.EntityFrameworkCore;
using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using TransportApp.Models;

namespace TransportApp
{
    public partial class OperatorWindow : Window
    {
        public OperatorWindow()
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
            LoadPackagingsForCalculator();
            LoadInsurancesForCalculator();
            LoadTariffsForCalculator();
            LoadCargos();
        }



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
                MessageBox.Show("Введите корректный номер паспорта (например, 1234567AB для Беларуси (Кириллица)).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                    regestration_adress= regestration_adress.Text.Trim()
                };
                db.Counterparties.Add(individual);
                db.SaveChanges();
                LoadIndividuals();
                ClearIndividualForm();
                MessageBox.Show("Физическое лицо добавлено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void AddOrganization_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(OrganizationNameBox.Text))
            {
                MessageBox.Show("Введите название организации.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(UNPBox.Text) || !IsValidUNP(UNPBox.Text))
            {
                MessageBox.Show("Введите корректный УНП (9 цифр для Беларуси).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(LegalAddressBox.Text))
            {
                MessageBox.Show("Введите юридический адрес.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(ContactPersonBox.Text) || !IsValidFullName(ContactPersonBox.Text))
            {
                MessageBox.Show("Введите корректное ФИО контактного лица.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(ContractNumberBox.Text))
            {
                MessageBox.Show("Введите номер договора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!IsValidPhone(OrgPhoneBox.Text))
            {
                MessageBox.Show("Введите корректный номер телефона (например: +375291234567).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!IsValidEmail(OrgEmailBox.Text))
            {
                MessageBox.Show("Введите корректный Email.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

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
                ClearOrganizationForm();
                MessageBox.Show("Юридическое лицо добавлено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
            regestration_adress.Clear();
        }
        
        private void ClearOrganizationForm()
        {
            OrganizationNameBox.Clear();
            UNPBox.Clear();
            LegalAddressBox.Clear();
            ContactPersonBox.Clear();
            ContractNumberBox.Clear();
            OrgPhoneBox.Clear();
            OrgEmailBox.Clear();
        }
        
        private void FilterIndividuals_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = FilterIndividualsBox.Text.Trim().ToLower();
            using var db = new AppDbContext();
            IndividualsGrid.ItemsSource = db.Counterparties 
                .Where(c => c.type == "Физ" && (c.fullname != null && c.fullname.ToLower().Contains(filter) || c.phone.Contains(filter) || c.email.ToLower().Contains(filter)))
                .Select(c => new { c.id, c.fullname, c.passportnumber, c.passportissuedby, c.passportissueddate, c.birthdate, c.phone, c.email })
                .AsNoTracking()
                .ToList();
        }
        
        private void FilterOrganizations_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = FilterOrganizationsBox.Text.Trim().ToLower();
            using var db = new AppDbContext();
            OrganizationsGrid.ItemsSource = db.Counterparties
                .Where(c => c.type == "Юр" && (c.organizationname != null && c.organizationname.ToLower().Contains(filter) || c.unp != null && c.unp.Contains(filter) || c.phone.Contains(filter)))
                .Select(c => new { c.id, c.organizationname, c.unp, c.legaladdress, c.contactperson, c.contractnumber, c.phone, c.email })
                .AsNoTracking()
                .ToList();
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




        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
            var selectedTab = (sender as TabControl)?.SelectedItem as TabItem;
            if (selectedTab != null)
            {
                Console.WriteLine($"Переключено на вкладку: {selectedTab.Header}");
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
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new MainWindow();
            loginWindow.Show();

            this.Close();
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
    }
}