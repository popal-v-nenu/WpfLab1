using System;
using System.Windows;
using System.Windows.Controls;
using WpfLab1.ViewModels;

namespace WpfLab1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var viewModel = new MainViewModel(() => ColorTable.CommitEdit(DataGridEditingUnit.Row, true));
            viewModel.EditRequested += BeginColorEdit;
            viewModel.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName == nameof(MainViewModel.SelectedTheme))
                    SetResources(1, viewModel.SelectedTheme == "Dark" ? "Dark" : "Light");
                else if (args.PropertyName == nameof(MainViewModel.SelectedLanguage))
                    SetResources(2, viewModel.SelectedLanguage == "en" ? "Strings.en" : "Strings.ru");
            };

            DataContext = viewModel;
        }

        private void BeginColorEdit()
        {
            if (ColorTable.SelectedItem is not { } entry)
                return;

            Tabs.SelectedItem = controls;
            ColorTable.ScrollIntoView(entry);
            if (ColorTable.CurrentCell.Item != entry || ColorTable.CurrentCell.Column is null)
                ColorTable.CurrentCell = new DataGridCellInfo(entry, ColorTable.Columns[0]);

            ColorTable.Focus();
            ColorTable.BeginEdit();
        }

        private static void SetResources(int dictionaryIndex, string fileName)
        {
            Application.Current.Resources.MergedDictionaries[dictionaryIndex] = new ResourceDictionary
            {
                Source = new Uri($"pack://application:,,,/AppResources;component/Themes/{fileName}.xaml")
            };
        }
    }
}
