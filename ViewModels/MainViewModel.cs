using System;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using BUMDA_QR_CODE.Models;
using BUMDA_QR_CODE.Services;

namespace BUMDA_QR_CODE.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly SettingsService _settingsService;
        private readonly QrBadgeService _qrBadgeService;
        private QrSettings _settings;

        private string _nom;
        private string _prenom;
        private string _pseudonyme;
        private string _qualite;
        private string _numero;
        private bool _isBusy;
        private string _statusMessage;
        private bool _statusSuccess;
        private string _savedFilePath;
        private bool _showSavedBar;
        private ImageSource _previewSource;

        public MainViewModel()
        {
            _settingsService = new SettingsService();
            _qrBadgeService = new QrBadgeService();
            _settings = _settingsService.Load();

            GenerateCommand = new RelayCommand(_ => GeneratePreview());
            SaveCommand = new RelayCommand(_ => SaveQr(), _ => CanSave());
            ClearCommand = new RelayCommand(_ => Clear());
            OpenFolderCommand = new RelayCommand(_ => OpenSavedFolder(), _ => !string.IsNullOrWhiteSpace(_savedFilePath));
            OpenSettingsCommand = new RelayCommand(_ => OpenSettings());
            CopierCommand = new RelayCommand(_ => CopyQrToClipboard(), _ => QrPreviewSource != null);

            Nom = string.Empty;
            Prenom = string.Empty;
            Pseudonyme = string.Empty;
            Qualite = string.Empty;
            Numero = string.Empty;

            GeneratePreview();
        }

        public string Nom
        {
            get => _nom;
            set { if (SetProperty(ref _nom, value)) GeneratePreview(); }
        }
        public string Prenom
        {
            get => _prenom;
            set { if (SetProperty(ref _prenom, value)) GeneratePreview(); }
        }
        public string Pseudonyme
        {
            get => _pseudonyme;
            set { if (SetProperty(ref _pseudonyme, value)) GeneratePreview(); }
        }
        public string Qualite
        {
            get => _qualite;
            set { if (SetProperty(ref _qualite, value)) GeneratePreview(); }
        }
        public string Numero
        {
            get => _numero;
            set { if (SetProperty(ref _numero, value)) GeneratePreview(); }
        }

        public ImageSource QrPreviewSource
        {
            get => _previewSource;
            private set => SetProperty(ref _previewSource, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            private set => SetProperty(ref _isBusy, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            private set => SetProperty(ref _statusMessage, value);
        }
        public bool StatusSuccess
        {
            get => _statusSuccess;
            private set => SetProperty(ref _statusSuccess, value);
        }
        public string SavedFilePath
        {
            get => _savedFilePath;
            private set => SetProperty(ref _savedFilePath, value);
        }
        public bool ShowSavedBar
        {
            get => _showSavedBar;
            private set => SetProperty(ref _showSavedBar, value);
        }

        public ICommand GenerateCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand OpenFolderCommand { get; }
        public ICommand OpenSettingsCommand { get; }
        public ICommand CopierCommand { get; }

        private void CopyQrToClipboard()
        {
            if (QrPreviewSource is System.Windows.Media.Imaging.BitmapSource bitmapSource)
            {
                try
                {
                    System.Windows.Clipboard.SetImage(bitmapSource);
                    ShowStatus("QR code copié dans le presse-papiers (Ctrl+V dans Photoshop)", success: true);
                }
                catch (Exception ex)
                {
                    ShowStatus("Erreur copie presse-papiers : " + ex.Message, success: false);
                }
            }
        }
        private void GeneratePreview()
        {
            try
            {
                var employee = new EmployeeInfo
                {
                    Nom = Nom,
                    Prenom = Prenom,
                    Pseudonyme = Pseudonyme,
                    Qualite = Qualite,
                    Numero = Numero
                };

                var qrText = employee.ToQrText();
                var generator = new QRCoder.QRCodeGenerator();
                var qrData = generator.CreateQrCode(qrText, QRCoder.QRCodeGenerator.ECCLevel.Q);

                var pngEncoder = new QRCoder.PngByteQRCode(qrData);
                var moduleSize = _settings.ModuleSize < 1 ? 1 : (_settings.ModuleSize > 50 ? 50 : _settings.ModuleSize);
                var quietZone = _settings.QuietZoneModules < 0 ? 0 : (_settings.QuietZoneModules > 10 ? 10 : _settings.QuietZoneModules);

                var pngBytes = pngEncoder.GetGraphic(moduleSize, true);

                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.StreamSource = new MemoryStream(pngBytes);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();

                QrPreviewSource = bitmap;
            }
            catch (Exception ex)
            {
                ShowStatus("Erreur generation QR : " + ex.Message, success: false);
            }
        }

        private bool CanSave()
        {
            return !IsBusy && (!string.IsNullOrWhiteSpace(Nom) || !string.IsNullOrWhiteSpace(Prenom));
        }

        private void SaveQr()
        {
            try
            {
                IsBusy = true;

                var employee = new EmployeeInfo
                {
                    Nom = Nom,
                    Prenom = Prenom,
                    Pseudonyme = Pseudonyme,
                    Qualite = Qualite,
                    Numero = Numero
                };

                var filePath = _qrBadgeService.GenerateAndSave(employee, _settings);

                SavedFilePath = filePath;
                StatusMessage = "QR code enregistre avec succes :";
                StatusSuccess = true;
                ShowSavedBar = true;

                ShowStatus("Fichier enregistre : " + filePath, success: true);
            }
            catch (Exception ex)
            {
                ShowStatus("Erreur enregistrement : " + ex.Message, success: false);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void Clear()
        {
            Nom = string.Empty;
            Prenom = string.Empty;
            Pseudonyme = string.Empty;
            Qualite = string.Empty;
            Numero = string.Empty;
            ShowSavedBar = false;
            StatusMessage = string.Empty;
            GeneratePreview();
        }

        private void ShowStatus(string message, bool success)
        {
            StatusMessage = message;
            StatusSuccess = success;
        }

        private void OpenSavedFolder()
        {
            if (string.IsNullOrWhiteSpace(SavedFilePath)) return;
            try
            {
                var folder = Path.GetDirectoryName(SavedFilePath);
                if (Directory.Exists(folder))
                    System.Diagnostics.Process.Start("explorer.exe", folder);
            }
            catch { }
        }

        private void OpenSettings()
        {
            var win = new Views.SettingsWindow(_settingsService, _settings);
            if (win.ShowDialog() == true)
            {
                _settings = win.ResultSettings;
                _settingsService.Save(_settings);
                GeneratePreview();
            }
        }
    }
}