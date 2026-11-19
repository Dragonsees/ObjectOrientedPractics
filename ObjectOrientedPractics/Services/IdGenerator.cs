using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientedPractics.Services
{
    /// <summary>
    /// Статический класс, предоставляющий генерацию уникальных идентификаторов
    /// для клиентов и товаров.
    /// </summary>
    public static class IdGenerator
    {
        /// <summary>
        /// Счётчик идентификаторов товаров.
        /// </summary>
        private static int _itemIdCounter = 0;
        /// <summary>
        /// Счётчик идентификаторов клиентов.
        /// </summary>
        private static int _customerIdCounter = 0;
        private static int _orderIdCounter = 0;
        /// <summary>
        /// Возвращает следующий уникальный идентификатор для клиента.
        /// </summary>
        /// <returns>Новый уникальный идентификатор клиента (целое число).</returns>
        public static int GetNextCustomerId()
        {
            return ++_customerIdCounter;
        }
        /// <summary>
        /// Возвращает следующий уникальный идентификатор для товара.
        /// </summary>
        /// <returns>Новый уникальный идентификатор товара (целое число).</returns>
        public static int GetNexItemtId()
        {
            return ++_itemIdCounter;
        }
        /// <summary>Возвращает следующий Id заказа.</summary>
        public static int GetNextOrderId()
        {
            return ++_orderIdCounter;
        }
    }
}
