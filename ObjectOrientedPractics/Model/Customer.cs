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
        private string _address;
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
                ValueValidator.AssertStringOnLenght(value, 200, nameof(FullName));
                _fullname = value;
            }
        }
        /// <summary>
        /// Возвращает или задаёт адрес клиента.
        /// </summary>
        /// <value>Адрес клиента. Максимальная длина — 500 символов.</value>
        /// <exception cref="ArgumentException">
        /// Выбрасывается, если значение не удовлетворяет требованиям валидации
        /// (например, превышает 500 символов или равно null).
        /// </exception>
        public string Address
        {
            get { return _address; }
            set
            {
                ValueValidator.AssertStringOnLenght(value, 500, nameof(Address));
                _address = value;
            }
        }
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Customer"/>.
        /// </summary>
        /// <param name="fullname">Полное имя клиента. Максимальная длина — 200 символов.</param>
        /// <param name="address">Адрес клиента. Максимальная длина — 500 символов.</param>
        /// <exception cref="ArgumentException">
        /// Выбрасывается, если <paramref name="fullname"/> или <paramref name="address"/>
        /// не проходят валидацию длины или равны null.
        /// </exception>
        public Customer(string fullname, string address)
        {
            FullName = fullname;
            Address = address;
            _id = IdGenerator.GetNextCustomerId();
        }
    }
}