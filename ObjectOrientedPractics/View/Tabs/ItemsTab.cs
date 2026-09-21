using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Пользовательский элемент управления для работы со списком товаров.
    /// Позволяет добавлять, редактировать и удалять товары.
    /// </summary>
    public partial class ItemsTab : UserControl
    {
        /// <summary>
        /// Список товаров.
        /// </summary>
        private List<Item> _items = new List<Item>();
        /// <summary>
        /// Текущий выбранный товар (для редактирования).
        /// Если <c>null</c>, значит добавляется новый товар.
        /// </summary>
        private Item _currentItem = null;
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="ItemsTab"/>.
        /// </summary>
        public ItemsTab()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Обновляет список товаров в <see cref="ItemsListBox"/>.
        /// </summary>
        /// <param name="selectedIndex">
        /// Индекс элемента, который должен быть выбран после обновления.
        /// Значение по умолчанию -1 означает, что выделение не устанавливается.
        /// </param>
        private void UpdateListBox(int selectedIndex = -1)
        {
            ItemsListBox.Items.Clear();
            foreach (var item in _items)
            {
                ItemsListBox.Items.Add($"{item.Id}: {item.Name}");
            }
            if (selectedIndex >= 0 && selectedIndex < ItemsListBox.Items.Count)
            {
                ItemsListBox.SelectedIndex = selectedIndex;
            }
        }
        /// <summary>
        /// Обработчик нажатия кнопки добавления/сохранения товара.
        /// Если <see cref="_currentItem"/> равен <c>null</c>, добавляется новый товар,
        /// иначе обновляются данные текущего товара.
        /// Также проверяет корректность ввода стоимости.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void AddButton_Click(object sender, EventArgs e)
        {

            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            InfoTextBox.BackColor = Color.White;

            if (!double.TryParse(CostTextBox.Text, out double cost))
            {
                CostTextBox.BackColor = Color.Red;
                MessageBox.Show("Cost должен быть числом.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = NameTextBox.Text;
            string info = InfoTextBox.Text;

            try
            {
                if (_currentItem == null)
                {
                    Item newItem = new Item(name, info, cost);
                    _items.Add(newItem);
                    UpdateListBox(_items.Count - 1);
                }
                else
                {
                    _currentItem.Name = name;
                    _currentItem.Info = info;
                    _currentItem.Cost = cost;
                    UpdateListBox(ItemsListBox.SelectedIndex);
                }

                ClearInputs();
            }
            catch (ArgumentException ex)
            {
                if (ex.Message.Contains(nameof(Item.Name)))
                    NameTextBox.BackColor = Color.Red;
                if (ex.Message.Contains(nameof(Item.Info)))
                    InfoTextBox.BackColor = Color.Red;
                if (ex.Message.Contains(nameof(Item.Cost)))
                    CostTextBox.BackColor = Color.Red;

                MessageBox.Show(ex.Message, "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Обработчик нажатия кнопки удаления товара.
        /// Удаляет выбранный товар из списка.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void RemoveButton_Click(Object sender, EventArgs e)
        {
            int index = ItemsListBox.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Выберите товар для удаления.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _items.RemoveAt(index);
            UpdateListBox();
            ClearInputs();
        }
        /// <summary>
        /// Очищает поля ввода и сбрасывает состояние редактирования.
        /// </summary>
        private void ClearInputs()
        {
            IdTextBox.Clear();
            CostTextBox.Clear();
            NameTextBox.Clear();
            InfoTextBox.Clear();

            IdTextBox.BackColor = Color.White;
            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            InfoTextBox.BackColor = Color.White;

            ItemsListBox.SelectedIndex = -1;
            _currentItem = null;
        }
        /// <summary>
        /// Обработчик изменения выбранного элемента в списке товаров.
        /// Загружает данные выбранного товара в поля ввода для редактирования.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void ItemsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedIndex == -1)
            {
                return;
            }

            int index = ItemsListBox.SelectedIndex;
            _currentItem = _items[index];

            IdTextBox.Text = _currentItem.Id.ToString();
            NameTextBox.Text = _currentItem.Name;
            InfoTextBox.Text = _currentItem.Info;
            CostTextBox.Text = _currentItem.Cost.ToString();

            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            InfoTextBox.BackColor = Color.White;
        }
    }
}
