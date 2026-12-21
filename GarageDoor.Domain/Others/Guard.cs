using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Others
{
    public class Guard
    {
        public static string NotEmpty(String? value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{name} is required.", name);
            return value.Trim();
        }

        public static decimal NotNegative(decimal value, string name)
        {
            if (value < 0) throw new ArgumentException($"{name} cannot be negative.", name);
            return value;
        }

        public static T NotNull<T>(T? value, string name) where T : class
        {
            if (value is null) throw new ArgumentNullException(name);
            return value;
        }
    }
}
