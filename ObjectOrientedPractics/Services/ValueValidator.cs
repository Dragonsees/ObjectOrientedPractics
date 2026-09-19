using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientedPractics.Services
{
    public static class ValueValidator
    {
        public static void AssertStringOnLenght(string value, int maxLenght, string propertyName)
        {
            if (string.IsNullOrEmpty(value) || value.Length < maxLenght)
            {
                throw new ArgumentNullException($"{propertyName} должно быть меньше {maxLenght}");
            }
        }
    }
}
