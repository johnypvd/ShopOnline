using System;
using System.Globalization;
using System.Text;

namespace ShopOnline.Helpers
{
    public static class Commons
    {
        public static string RemoveVietnameseAccents(this string input)
        {
            //Loại bỏ khoảng trắng trong chuỗi
            input = input.Replace(" ", "-");

            //Chuyển về chữ thường
            input = input.ToLower();

            // Normalize the input string to decomposed Unicode (Normalization Form D)
            string normalized = input.Normalize(NormalizationForm.FormD);

            StringBuilder result = new StringBuilder();

            foreach (char c in normalized)
            {
                UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category != UnicodeCategory.NonSpacingMark)
                {
                    result.Append(c);
                }
            }

            // Re-combine the characters into one string
            return result.ToString().Normalize(NormalizationForm.FormC);
        }

        public static string[] GetListImgages(this string value)
        {
            string[] result = value.Split('\n');
            return result;
        }

        public static string GetCurrencyFormat(this double? value)
        {
            if (value == null)
                return string.Empty;

            return value.Value.ToString("0,0 đ");
        }

        public static string ToSafetyString(this object value)
        {
            return value?.ToString() ?? "";
        }

        public static int ToInt(this object value)
        {
            if (int.TryParse(value.ToSafetyString(), out int result))
            {
                return result;
            }
            return 0;
        }
    }
}
