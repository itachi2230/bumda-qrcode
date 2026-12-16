using System;
using System.Windows;
using BUMDA_QR_CODE.Models;
using BUMDA_QR_CODE.Services;
using BUMDA_QR_CODE.ViewModels;

namespace BUMDA_QR_CODE.Views
{
    public partial class SettingsWindow : Window
    {
        public QrSettings ResultSettings => ViewModel.ResultSettings;
        private SettingsViewModel ViewModel => (SettingsViewModel)DataContext;

        public SettingsWindow(SettingsService settingsService, QrSettings currentSettings)
        {
            InitializeComponent();
            var vm = new SettingsViewModel(settingsService, currentSettings);
            DataContext = vm;
            vm.OnBrowseRequested += OnBrowseRequested;
            vm.SaveCompleted += () =>
            {
                DialogResult = true;
                Close();
            };
        }

        private void OnBrowseRequested()
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = "Choisir le dossier de destination des images QR",
                SelectedPath = ViewModel.OutputFolder
            };

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ViewModel.OutputFolder = dialog.SelectedPath;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            if (DataContext is SettingsViewModel vm)
                vm.OnBrowseRequested -= OnBrowseRequested;
        }
    }
}