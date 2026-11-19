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
        /// <summary>
        /// Проверяет наличие символов и их колличество.
        /// </summary>
        /// <param name="value">Проверяемая строка.</param>
        /// <param name="maxLength">Максимальная длина строки.</param>
        /// <param name="propertyName">Имя или свойство параметра, которое выводится в сообщении об ошибке.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void AssertStringOnLength(string value, int maxLength, string propertyName)
        {
            if (string.IsNullOrEmpty(value) || value.Length > maxLength)
            {
                throw new ArgumentNullException($"{propertyName} должно быть меньше {maxLength}!");
            }
        }

        /// <summary>
        /// Проверяет, что целое число находится в заданном диапазоне.
        /// </summary>
        /// <param name="value">Проверяемое число.</param>
        /// <param name="min">Минимальное допустимое значение.</param>
        /// <param name="max">Максимальное допустимое значение.</param>
        /// <param name="propertyName">Имя или свойство параметра, которое выводится в сообщении об ошибке.</param>
        /// <exception cref="ArgumentException">Выбрасывается, если значение выходит за пределы диапазона.</exception>
        public static void AssertIntOnRange(int value, int min, int max, string propertyName)
        {
            if (value < min || value > max)
                throw new ArgumentException($"{propertyName} должен быть в диапазоне от {min} до {max}.");
        }
    }
}
