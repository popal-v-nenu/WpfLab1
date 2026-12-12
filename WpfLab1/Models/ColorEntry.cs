using System;
using System.Globalization;
using System.Windows.Media;
using WpfLab1.ViewModels;

namespace WpfLab1.Models
{
    public class ColorEntry : ViewModelBase
    {
        private string _role = "";
        private Color _color = Colors.White;

        public string Role { get => _role; set => Set(ref _role, value); }

        public string Hex
        {
            get => $"#{_color.R:X2}{_color.G:X2}{_color.B:X2}";
            set
            {
                if (!TryParseHex(value, out Color color))
                    throw new FormatException("Invalid HEX color.");

                SetColor(color);
            }
        }

        public string Rgb
        {
            get => $"{_color.R}, {_color.G}, {_color.B}";
            set
            {
                if (!TryParseRgb(value, out Color color))
                    throw new FormatException("Invalid RGB color.");

                SetColor(color);
            }
        }

        public ColorEntry Clone() => new ColorEntry { Role = Role, _color = _color };

        internal static bool TryParseHex(string? value, out Color color)
        {
            color = default;
            string text = value?.Trim() ?? "";
            if (text.Length != 7 || text[0] != '#' ||
                !uint.TryParse(text.AsSpan(1), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out uint hex))
                return false;

            color = Color.FromRgb((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex);
            return true;
        }

        internal static bool TryParseRgb(string? value, out Color color)
        {
            color = default;
            string[]? parts = value?.Split(',', StringSplitOptions.TrimEntries);
            if (parts?.Length != 3 ||
                !byte.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out byte red) ||
                !byte.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out byte green) ||
                !byte.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out byte blue))
                return false;

            color = Color.FromRgb(red, green, blue);
            return true;
        }

        private void SetColor(Color color)
        {
            _color = color;
            OnPropertyChanged(nameof(Hex));
            OnPropertyChanged(nameof(Rgb));
        }

    }
}
