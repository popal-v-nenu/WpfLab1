using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfLab1.ViewModels;

namespace WpfLab1.Models
{
    public class ColorEntry : ViewModelBase
    {
        private string _role;
        private string _hex;
        private string _rgb;

        public string Role { get => _role; set => Set(ref _role, value); }
        public string Hex { get => _hex; set => Set(ref _hex, value); }
        public string Rgb { get => _rgb; set => Set(ref _rgb, value); }

        public ColorEntry Clone() => new ColorEntry { Role = Role, Hex = Hex, Rgb = Rgb };
    }
}