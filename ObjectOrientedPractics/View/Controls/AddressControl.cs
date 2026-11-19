using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;

namespace ObjectOrientedPractics.View.Controls
{
    public partial class AddressControl : UserControl
    {
        private Address _address = new Address();

        // Событие, которое сообщит главной форме, что данные изменились
        public event EventHandler AddressChanged;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Address Address
        {
            get { return _address; } // Просто отдаем то, что уже сохранено
            set
            {
                _address = value ?? new Address();
                UpdateFields();
                ResetValidation();
            }
        }

        public AddressControl()
        {
            InitializeComponent();
            UpdateFields();
            ResetValidation();
        }

        private void UpdateFields()
        {
            IndexTextBox.Text = _address.Index == 0 ? "" : _address.Index.ToString();
            CountryTextBox.Text = _address.Country ?? "";
            CityTextBox.Text = _address.City ?? "";
            StreetTextBox.Text = _address.Street ?? "";
            BuildingTextBox.Text = _address.Building ?? "";
            ApartmentTextBox.Text = _address.Apartment ?? "";
        }

        public void ResetValidation()
        {
            IndexTextBox.BackColor = Color.White;
            CountryTextBox.BackColor = Color.White;
            CityTextBox.BackColor = Color.White;
            StreetTextBox.BackColor = Color.White;
            BuildingTextBox.BackColor = Color.White;
            ApartmentTextBox.BackColor = Color.White;

            AddressErrorProvider.SetError(IndexTextBox, "");
            AddressErrorProvider.SetError(CountryTextBox, "");
            AddressErrorProvider.SetError(CityTextBox, "");
            AddressErrorProvider.SetError(StreetTextBox, "");
            AddressErrorProvider.SetError(BuildingTextBox, "");
            AddressErrorProvider.SetError(ApartmentTextBox, "");
        }

        // Вызываем событие для главной формы
        private void OnAddressChanged()
        {
            AddressChanged?.Invoke(this, EventArgs.Empty);
        }

        // --- ОБРАБОТЧИКИ С МГНОВЕННЫМ СОХРАНЕНИЕМ ---

        private void IndexTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(IndexTextBox.Text, out int index) || index < 100000 || index > 999999)
            {
                AddressErrorProvider.SetError(IndexTextBox, "Индекс должен быть от 100000 до 999999.");
                IndexTextBox.BackColor = Color.Red;
            }
            else
            {
                AddressErrorProvider.SetError(IndexTextBox, "");
                IndexTextBox.BackColor = Color.White;
                _address.Index = index; // СРАЗУ СОХРАНЯЕМ
            }
            OnAddressChanged();
        }

        private void CountryTextBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CountryTextBox.Text) || CountryTextBox.Text.Length > 50)
            {
                AddressErrorProvider.SetError(CountryTextBox, "Country не должен быть пустым и не длиннее 50 символов.");
                CountryTextBox.BackColor = Color.Red;
            }
            else
            {
                AddressErrorProvider.SetError(CountryTextBox, "");
                CountryTextBox.BackColor = Color.White;
                _address.Country = CountryTextBox.Text; // СРАЗУ СОХРАНЯЕМ
            }
            OnAddressChanged();
        }

        private void CityTextBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CityTextBox.Text) || CityTextBox.Text.Length > 50)
            {
                AddressErrorProvider.SetError(CityTextBox, "City не должен быть пустым и не длиннее 50 символов.");
                CityTextBox.BackColor = Color.Red;
            }
            else
            {
                AddressErrorProvider.SetError(CityTextBox, "");
                CityTextBox.BackColor = Color.White;
                _address.City = CityTextBox.Text; // СРАЗУ СОХРАНЯЕМ
            }
            OnAddressChanged();
        }

        private void StreetTextBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(StreetTextBox.Text) || StreetTextBox.Text.Length > 100)
            {
                AddressErrorProvider.SetError(StreetTextBox, "Street не должен быть пустым и не длиннее 100 символов.");
                StreetTextBox.BackColor = Color.Red;
            }
            else
            {
                AddressErrorProvider.SetError(StreetTextBox, "");
                StreetTextBox.BackColor = Color.White;
                _address.Street = StreetTextBox.Text; // СРАЗУ СОХРАНЯЕМ
            }
            OnAddressChanged();
        }

        private void BuildingTextBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(BuildingTextBox.Text) || BuildingTextBox.Text.Length > 10)
            {
                AddressErrorProvider.SetError(BuildingTextBox, "Building не должен быть пустым и не длиннее 10 символов.");
                BuildingTextBox.BackColor = Color.Red;
            }
            else
            {
                AddressErrorProvider.SetError(BuildingTextBox, "");
                BuildingTextBox.BackColor = Color.White;
                _address.Building = BuildingTextBox.Text; // СРАЗУ СОХРАНЯЕМ
            }
            OnAddressChanged();
        }

        private void ApartmentTextBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ApartmentTextBox.Text) || ApartmentTextBox.Text.Length > 10)
            {
                AddressErrorProvider.SetError(ApartmentTextBox, "Apartment не должен быть пустым и не длиннее 10 символов.");
                ApartmentTextBox.BackColor = Color.Red;
            }
            else
            {
                AddressErrorProvider.SetError(ApartmentTextBox, "");
                ApartmentTextBox.BackColor = Color.White;
                _address.Apartment = ApartmentTextBox.Text; // СРАЗУ СОХРАНЯЕМ
            }
            OnAddressChanged();
        }
    }
}