using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientedPractics.Services
{
    /// <summary>
    /// Предоставляет методы для валидации значений.
    /// </summary>
    public static class ValueValidator
    {
        /// <summary>
        /// Проверяет, что строка не является пустой или <c>null</c>,
        /// и что её длина не превышает заданное максимальное значение.
        /// </summary>
        /// <param name="value">Проверяемая строка.</param>
        /// <param name="maxLenght">Максимально допустимая длина строки.</param>
        /// <param name="propertyName">
        /// Имя свойства, для которого выполняется проверка
        /// (используется в сообщении об ошибке).
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Выбрасывается, если <paramref name="value"/> равно <c>null</c>,
        /// является пустой строкой или его длина превышает <paramref name="maxLenght"/>.
        /// </exception>
        public static void AssertStringOnLenght(string value, int maxLenght, string propertyName)
        {
            if (string.IsNullOrEmpty(value) || value.Length > maxLenght)
            {
                throw new ArgumentNullException($"{propertyName} должно быть меньше {maxLenght}");
            }
        }
    }
}
