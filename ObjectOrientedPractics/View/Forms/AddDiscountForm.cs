using System;
using System.Windows.Forms;
using ObjectOrientedPractics.Model.Enums;

// ВАЖНО: Namespace должен быть View.Forms (как и в вашем обозревателе решений)
namespace ObjectOrientedPractics.View.Forms
{
    /// <summary>
    /// Форма для добавления новой процентной скидки.
    /// </summary>
    public partial class AddDiscountForm : Form // <-- ОБЯЗАТЕЛЬНО ": Form"
    {
        /// <summary>
        /// Возвращает выбранную пользователем категорию.
        /// </summary>
        public Category SelectedCategory
        {
            get
            {
                if (CategoryComboBox.SelectedItem == null)
                    return Category.Electronics;
                return (Category)CategoryComboBox.SelectedItem;
            }
        }

        public AddDiscountForm()
        {
            InitializeComponent();

            // Заполняем ComboBox значениями перечисления Category
            CategoryComboBox.DataSource = Enum.GetValues(typeof(Category));
        }
    }
}