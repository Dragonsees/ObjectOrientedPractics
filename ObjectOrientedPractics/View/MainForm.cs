using System;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.View.Tabs;

namespace ObjectOrientedPractics
{
    /// <summary>
    /// Главная форма приложения.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Хранит данные магазина: товары и покупателей.
        /// </summary>
        private Store _store = new Store();

        /// <summary>
        /// Создаёт экземпляр класса <see cref="MainForm"/>.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            // Передаем данные на вкладки
            ItemsTab.Items = _store.Items;
            CustomersTab.Customers = _store.Customers;
            CartsTab.Items = _store.Items;
            CartsTab.Customers = _store.Customers;
            OrdersTab.Customers = _store.Customers;
            PriorityOrdersTab.Items = _store.Items;

            // Подписываемся на событие изменения товаров на вкладке Items
            ItemsTab.ItemsChanged += ItemsTab_ItemsChanged;
        }

        /// <summary>
        /// Обработчик события изменения списка товаров.
        /// Обновляет другие вкладки, зависящие от товаров.
        /// </summary>
        private void ItemsTab_ItemsChanged(object sender, EventArgs e)
        {
            CartsTab.RefreshData();
            OrdersTab.RefreshData();
        }
    }
}