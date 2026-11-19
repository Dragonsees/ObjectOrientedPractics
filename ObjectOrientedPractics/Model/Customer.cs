using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Представляет клиента с уникальным идентификатором, полным именем и адресом.
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Уникальный идентификатор клиента.
        /// </summary>
        private readonly int _id;
        /// <summary>
        /// Полное имя клиента.
        /// </summary>
        private string _fullname;
        /// <summary>
        /// Адрес клиента.
        /// </summary>
        private Address _address;
        private Cart _cart;
        private List<Order> _orders;

        public List<IDiscount> Discounts { get; set; }
        /// <summary>
        /// Возвращает и задаёт значение, является ли покупатель приоритетным.
        /// </summary>
        public bool IsPriority { get; set; }

        public Cart Cart
        {
            get { return _cart; }
            set { _cart = value; }
        }

        public List<Order> Orders
        {
            get { return _orders; }
            set { _orders = value; }
        }
        
        /// <summary>
        /// Возвращает и задаёт адрес покупателя.
        /// </summary>
        public Address Address
        {
            get { return _address; }
            set { _address = value; }
        }

        /// <summary>
        /// Возвращает уникальный идентификатор клиента.
        /// </summary>
        /// <value>Уникальный идентификатор, присвоенный при создании экземпляра.</value>
        public int Id { get { return _id; } }
        /// <summary>
        /// Возвращает или задаёт полное имя клиента.
        /// </summary>
        /// <value>Полное имя клиента. Максимальная длина — 200 символов.</value>
        /// <exception cref="ArgumentException">
        /// Выбрасывается, если значение не удовлетворяет требованиям валидации
        /// (например, превышает 200 символов или равно null).
        /// </exception>
        public string FullName
        {
            get { return _fullname; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 200, nameof(FullName));
                _fullname = value;
            }
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Customer"/>.
        /// </summary>
        /// <param name="fullname">Полное имя клиента. Максимальная длина — 200 символов.</param>
        /// <param name="address">Адрес клиента.</param>
        /// <exception cref="ArgumentException">
        /// Выбрасывается, если <paramref name="fullname"/> или <paramref name="address"/>
        /// не проходят валидацию.
        /// </exception>
        public Customer(string fullname, Address address)
        {
            FullName = fullname;
            Cart = new Cart();
            Orders = new List<Order>();
            Address = address;
            Discounts = new List<IDiscount>();
            Discounts.Add(new PointsDiscount());
            _id = IdGenerator.GetNextCustomerId();
        }
    }
}