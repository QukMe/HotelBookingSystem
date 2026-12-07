using System;
using System.Globalization;

namespace HotelsManager.ViewModels
{
    public static class DisplayFormat
    {
        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("be-BY");

        public static string Money(decimal amount)
        {
            return $"{amount.ToString("N0", Culture)} Br";
        }

        public static string Date(DateTime date)
        {
            return date.ToString("dd.MM.yyyy", Culture);
        }

        public static string Moment(DateTime date)
        {
            return date.ToString("dd.MM.yyyy HH:mm", Culture);
        }
    }
}
