using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using WpfLab1.Models;

namespace WpfLab1.Infrastructure
{
    public sealed class ColorValidationRule : ValidationRule
    {
        public bool IsHex { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string? text = value as string;
            bool isValid = IsHex ? ColorEntry.TryParseHex(text, out _) : ColorEntry.TryParseRgb(text, out _);
            return isValid
                ? ValidationResult.ValidResult
                : new ValidationResult(false, Application.Current.FindResource(IsHex ? "InvalidHex" : "InvalidRgb"));
        }
    }
}
