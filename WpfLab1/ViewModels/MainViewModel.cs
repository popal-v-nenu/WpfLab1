using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using WpfLab1.Infrastructure;
using WpfLab1.Models;

namespace WpfLab1.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public ObservableCollection<ColorEntry> Table1 { get; } = new ObservableCollection<ColorEntry>();
        public ObservableCollection<ColorEntry> Table2 { get; } = new ObservableCollection<ColorEntry>();

        private ColorEntry _selectedEntry1;
        public ColorEntry SelectedEntry1
        {
            get => _selectedEntry1;
            set => Set(ref _selectedEntry1, value);
        }

        private ColorEntry _selectedEntry2;
        public ColorEntry SelectedEntry2
        {
            get => _selectedEntry2;
            set => Set(ref _selectedEntry2, value);
        }

        private ColorEntry _clipboardEntry; // буфер для копирования между таблицами

        // ---- Команды CRUD для таблицы 1 (п.5) ----
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand UpdateCommand { get; }

        // ---- Команды копирования/вставки (п.6) ----
        public ICommand CopyCommand { get; }
        public ICommand PasteCommand { get; }

        public MainViewModel()
        {
            Table1.Add(new ColorEntry { Role = "Основной", Hex = "#0078D4", Rgb = "0, 120, 212" });
            Table1.Add(new ColorEntry { Role = "Акцентный", Hex = "#FF8C00", Rgb = "255, 140, 0" });
            Table2.Add(new ColorEntry { Role = "Успех", Hex = "#107C10", Rgb = "16, 124, 16" });

            // Добавление: открывает диалог ввода — для отчёта можно упростить,
            // добавляя фиксированную строку или через отдельную форму
            AddCommand = new RelayCommand(_ =>
                Table1.Add(new ColorEntry { Role = "Новая роль", Hex = "#FFFFFF", Rgb = "255, 255, 255" }));

            DeleteCommand = new RelayCommand(
                _ => Table1.Remove(SelectedEntry1),
                _ => SelectedEntry1 != null);

            UpdateCommand = new RelayCommand(
                _ => SelectedEntry1.Rgb = "0, 0, 0", // пример изменения
                _ => SelectedEntry1 != null);

            // Копирование/вставка между таблицами (п.6)
            CopyCommand = new RelayCommand(
                _ => _clipboardEntry = SelectedEntry1?.Clone(),
                _ => SelectedEntry1 != null);

            PasteCommand = new RelayCommand(
                _ => { if (_clipboardEntry != null) Table2.Add(_clipboardEntry.Clone()); },
                _ => _clipboardEntry != null);
        }
    }
}
