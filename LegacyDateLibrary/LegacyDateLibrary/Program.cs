using System;

namespace LegacyDateLibrary
{
    public class DateCalculator
    {
        private const int FORMAT_DDMMYYYY = 0;
        private const int FORMAT_MMDDYYYY = 1;
        public int CalculateDifference(string date1, string date2)
        {
            var parts1 = date1.Split('/');
            var parts2 = date2.Split('/');

            DateTime dt1 = new DateTime(
                int.Parse(parts1[2]),
                int.Parse(parts1[1]),
                int.Parse(parts1[0])
            );

            DateTime dt2 = new DateTime(
                int.Parse(parts2[2]),
                int.Parse(parts2[1]),
                int.Parse(parts2[0])
            );

            return (dt2 - dt1).Days;
        }

        public string AddDaysToDate(string date, int days)
        {
            var parts = date.Split('/');
            DateTime dt = new DateTime(
                int.Parse(parts[2]),
                int.Parse(parts[1]),
                int.Parse(parts[0])
            );

            DateTime result = dt.AddDays(days);
            return $"{result.Day:D2}/{result.Month:D2}/{result.Year}";
        }

        // Смешение ответственности - метод делает слишком много
        public string ConvertDate(string date, int fromFormat, int toFormat)
        {
            if (!IsValidDate(date))
            {
                return "Invalid Date";
            }

            var parts = date.Split('/');
            int day = int.Parse(parts[0]);
            int month = int.Parse(parts[1]);
            int year = int.Parse(parts[2]);

            // Магические числа в логике
            if (fromFormat == FORMAT_DDMMYYYY && toFormat == FORMAT_MMDDYYYY)
            {
                return $"{month:D2}/{day:D2}/{year}";
            }
            else if (fromFormat == FORMAT_MMDDYYYY && toFormat == FORMAT_DDMMYYYY)
            {
                return $"{day:D2}/{month:D2}/{year}";
            }

            return date;
        }

        // Длинный метод с плохой читаемостью
        public bool IsValidDate(string date)
        {
            var parts = date.Split('/');
            if (parts.Length != 3) return false;

            try
            {
                int day = int.Parse(parts[0]);
                int month = int.Parse(parts[1]);
                int year = int.Parse(parts[2]);

                // Магические числа в валидации
                if (year < 1 || year > 9999) return false;
                if (month < 1 || month > 12) return false;
                if (day < 1 || day > 31) return false;

                // Сложная логика без пояснений
                if (month == 2)
                {
                    bool isLeap = (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
                    return day <= (isLeap ? 29 : 28);
                }

                int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
                return day <= daysInMonth[month - 1];
            }
            catch
            {
                return false;
            }
        }

        // Нарушение OCP - если добавить новый формат, нужно менять метод
        public string GetDayOfWeek(string date)
        {
            var parts = date.Split('/');
            DateTime dt = new DateTime(
                int.Parse(parts[2]),
                int.Parse(parts[1]),
                int.Parse(parts[0])
            );

            return dt.DayOfWeek.ToString();
        }
    }
}