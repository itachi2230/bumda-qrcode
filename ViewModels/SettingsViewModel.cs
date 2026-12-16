using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Input;
using BUMDA_QR_CODE.Models;
using BUMDA_QR_CODE.Services;

namespace BUMDA_QR_CODE.ViewModels
{
    public class SettingsViewModel : ViewModelBase
    {
        private readonly SettingsService _settingsService;
        private QrSettings _settings;

        private string _outputFolder;
        private int _selectedPatternIndex;
        private int _selectedDuplicateIndex;
        private int _moduleSize;
        private int _quietZone;
        private string _statusMessage;
        private bool _statusSuccess;

        public List<string> FileNamePatterns { get; } = new List<string>
        {
            "Matricule",
            "Nom complet",
            "{Matricule}_{Nom}"
        };

        public List<string> DuplicateOptions { get; } = new List<string>
        {
            "Renommer avec horodatage si le fichier existe",
            "Ecraser le fichier existant"
        };

        public SettingsViewModel(SettingsService settingsService, QrSettings settings)
        {
            _settingsService = settingsService;
            _settings = settings ?? new QrSettings();

            _outputFolder = _settings.OutputFolder;
            _selectedPatternIndex = (int)_settings.FileNamePattern;
            _selectedDuplicateIndex = (int)_settings.DuplicateHandling;
            _moduleSize = _settings.ModuleSize;
            _quietZone = _settings.QuietZoneModules;

            BrowseCommand = new RelayCommand(_ => BrowseFolder());
            ResetCommand = new RelayCommand(_ => ResetDefaults());
            SaveCommand = new RelayCommand(_ => Save());
        }

        public string OutputFolder
        {
            get => _outputFolder;
            set => SetProperty(ref _outputFolder, value);
        }

        public int SelectedPatternIndex
        {
            get => _selectedPatternIndex;
            set
            {
                if (SetProperty(ref _selectedPatternIndex, value))
                    _settings.FileNamePattern = (FileNamePattern)value;
            }
        }

        public int SelectedDuplicateIndex
        {
            get => _selectedDuplicateIndex;
            set
            {
                if (SetProperty(ref _selectedDuplicateIndex, value))
                    _settings.DuplicateHandling = (DuplicateHandling)value;
            }
        }

        public int ModuleSize
        {
            get => _moduleSize;
            set
            {
                if (SetProperty(ref _moduleSize, value))
                    _settings.ModuleSize = value < 1 ? 1 : (value > 50 ? 50 : value);
            }
        }

        public int QuietZone
        {
            get => _quietZone;
            set
            {
                if (SetProperty(ref _quietZone, value))
                    _settings.QuietZoneModules = value < 0 ? 0 : (value > 10 ? 10 : value);
            }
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

        public QrSettings ResultSettings => _settings;

        public ICommand BrowseCommand { get; }
        public ICommand ResetCommand { get; }
        public ICommand SaveCommand { get; }

        private void BrowseFolder()
        {
            // Le Browse est gere cote View (code-behind) via une demande d'evenement
            OnBrowseRequested?.Invoke();
        }

        public event Action OnBrowseRequested;
        public event Action SaveCompleted;

        private void ResetDefaults()
        {
            _settings = new QrSettings();
            OutputFolder = _settings.OutputFolder;
            SelectedPatternIndex = (int)_settings.FileNamePattern;
            SelectedDuplicateIndex = (int)_settings.DuplicateHandling;
            ModuleSize = _settings.ModuleSize;
            QuietZone = _settings.QuietZoneModules;
            ShowStatus("Reinitialisation effectuee.", success: true);
        }

        private void Save()
        {
            _settings.OutputFolder = OutputFolder;
            _settings.ModuleSize = ModuleSize;
            _settings.QuietZoneModules = QuietZone;

            try
            {
                var folder = _settingsService.GetOutputFolder(_settings);
                _settingsService.Save(_settings);
                ShowStatus("Parametres enregistres.", success: true);
            }
            catch (Exception ex)
            {
                ShowStatus("Erreur : " + ex.Message, success: false);
            }
            finally
            {
                SaveCompleted?.Invoke();
            }
        }

        private void ShowStatus(string message, bool success)
        {
            StatusMessage = message;
            StatusSuccess = success;
        }
    }
}
