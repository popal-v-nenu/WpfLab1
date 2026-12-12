using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using WpfLab1.Infrastructure;
using WpfLab1.Models;

namespace WpfLab1.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public ObservableCollection<ColorEntry> Table1 { get; } = new ObservableCollection<ColorEntry>();
        public ObservableCollection<ColorEntry> Table2 { get; } = new ObservableCollection<ColorEntry>();

        private ColorEntry? _selectedEntry1;
        public ColorEntry? SelectedEntry1
        {
            get => _selectedEntry1;
            set => Set(ref _selectedEntry1, value);
        }

        private ColorEntry? _selectedEntry2;
        public ColorEntry? SelectedEntry2
        {
            get => _selectedEntry2;
            set => Set(ref _selectedEntry2, value);
        }

        private ColorEntry? _clipboardEntry; // буфер для копирования между таблицами

        // ---- Команды CRUD для таблицы 1 (п.5) ----
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand UpdateCommand { get; }
        public event Action? EditRequested;

        // ---- Команды копирования/вставки (п.6) ----
        public ICommand CopyCommand { get; }
        public ICommand PasteCommand { get; }

        public MainViewModel() : this(() => true) { }

        public MainViewModel(Func<bool> commitTableEdit)
        {
            Table1.Add(new ColorEntry { Role = "Основной", Hex = "#0078D4" });
            Table1.Add(new ColorEntry { Role = "Акцентный", Hex = "#FF8C00" });
            Table2.Add(new ColorEntry { Role = "Успех", Hex = "#107C10" });

            AddCommand = new RelayCommand(_ =>
                Table1.Add(new ColorEntry { Role = "Новая роль", Hex = "#FFFFFF" }));

            DeleteCommand = new RelayCommand(
                _ => { if (SelectedEntry1 is { } entry) Table1.Remove(entry); },
                _ => SelectedEntry1 != null);

            UpdateCommand = new RelayCommand(
                _ => EditRequested?.Invoke(),
                _ => SelectedEntry1 != null);

            // Копирование/вставка между таблицами (п.6)
            CopyCommand = new RelayCommand(
                _ =>
                {
                    if (commitTableEdit() && SelectedEntry1 is { } entry)
                        _clipboardEntry = entry.Clone();
                },
                _ => SelectedEntry1 != null);

            PasteCommand = new RelayCommand(
                _ => { if (_clipboardEntry != null) Table2.Add(_clipboardEntry.Clone()); },
                _ => _clipboardEntry != null);
        }

        // Свойства для персонализации
        private string _selectedTheme = "Light";
        public string SelectedTheme { get => _selectedTheme; set => Set(ref _selectedTheme, value); }

        private string _selectedLanguage = "ru";
        public string SelectedLanguage { get => _selectedLanguage; set => Set(ref _selectedLanguage, value); }

        private string _selectedFont = "Segoe UI";
        public string SelectedFont { get => _selectedFont; set => Set(ref _selectedFont, value); }

        private double _fontSize = 14;
        public double FontSize { get => _fontSize; set => Set(ref _fontSize, value); }

    }
}
