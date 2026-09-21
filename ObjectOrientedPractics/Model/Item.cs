using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Представляет товар с уникальным идентификатором, названием, описанием и стоимостью.
    /// </summary>
    public class Item
    {
        /// <summary>
        /// Уникальный идентификатор товара.
        /// </summary>
        private readonly int _id;
        /// <summary>
        /// Название товара
        /// </summary>
        private string _name;
        /// <summary>
        /// описание товара
        /// </summary>
        private string _info;
        /// <summary>
        /// Цена товара
        /// </summary>
        private double _cost;
        /// <summary>
        /// Возвращает уникальный идентификатор товара.
        /// </summary>
        /// <value>Уникальный идентификатор, присвоенный при создании экземпляра.</value>
        public int Id { get { return _id; } }
        /// <summary>
        /// Возвращает или задаёт название товара.
        /// </summary>
        /// <value>Название товара. Максимальная длина — 200 символов.</value>
        /// <exception cref="ArgumentException">
        /// Выбрасывается, если значение не удовлетворяет требованиям валидации
        /// (например, превышает 200 символов или равно null).
        /// </exception>
        public string Name 
        { 
            get { return _name; } 
            set 
            {
                ValueValidator.AssertStringOnLenght(value, 200, nameof(Name));
                _name = value;
            }
        }
        /// <summary>
        /// Возвращает или задаёт описание товара.
        /// </summary>
        /// <value>Описание товара. Максимальная длина — 1000 символов.</value>
        /// <exception cref="ArgumentException">
        /// Выбрасывается, если значение не удовлетворяет требованиям валидации
        /// (например, превышает 1000 символов или равно null).
        /// </exception>
        public string Info
        {
            get { return _info; }
            set
            {
                ValueValidator.AssertStringOnLenght(value, 1000, nameof(Info));
                _info = value;
            }
        }
        /// <summary>
        /// Возвращает или задаёт стоимость товара.
        /// </summary>
        /// <value>Стоимость товара. Допустимый диапазон: от 0 до 100000.</value>
        /// <exception cref="ArgumentException">
        /// Выбрасывается, если значение меньше 0 или больше 100000.
        /// </exception>
        public double Cost
        {
            get { return _cost; }
            set
            {
                if (value < 0 || value > 100000)
                {
                    throw new ArgumentException("Стоимость должна быть от 0 до 100000");
                }
                _cost = value;
            }
        }
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Item"/>.
        /// </summary>
        /// <param name="name">Название товара. Максимальная длина — 200 символов.</param>
        /// <param name="info">Описание товара. Максимальная длина — 1000 символов.</param>
        /// <param name="cost">Стоимость товара. Допустимый диапазон: от 0 до 100000.</param>
        /// <exception cref="ArgumentException">
        /// Выбрасывается, если <paramref name="name"/> или <paramref name="info"/>
        /// не проходят валидацию длины, либо <paramref name="cost"/> выходит за допустимый диапазон.
        /// </exception>
        public Item(string name, string info, double cost)
        {
            Name = name;
            Info = info;
            Cost = cost;
            _id = IdGenerator.GetNexItemtId();
        }
    }
}