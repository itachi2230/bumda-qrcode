# BUMDA QR CODE

Application WPF (.NET Framework 4.7.2) permettant de générer des badges avec QR code pour les employés.

## Fonctionnalités

- Saisie des informations employé : Nom, Prénom, Pseudonyme, Qualité, Numéro
- Génération en temps réel du QR code (aperçu immédiat)
- Encodage structuré des données dans le QR (lisible à l'œil humain)
- Enregistrement du QR code au format PNG avec nom de fichier personnalisable
- Réglages : taille de module, zone de silence, dossier de sortie, pattern de nom de fichier, gestion des doublons
- Ouverture du dossier d'enregistrement depuis l'application

## Technologies

- WPF / .NET Framework 4.7.2
- [QRCoder](https://github.com/codebude/QRCoder) (génération QR code)
- System.Text.Json
- Architecture MVVM (ViewModels, Models, Services)

## Structure du projet

```
BUMDA QR CODE/
├── Models/            # Données (EmployeeInfo, QrSettings)
├── Services/          # Logique métier (QrBadgeService, SettingsService)
├── ViewModels/        # Logique de présentation (MVVM)
├── Views/             # Fenêtres XAML (MainWindow, SettingsWindow)
├── Properties/        # Ressources et paramètres de l'application
├── bin/               # Build output (ignoré par Git)
├── obj/               # Build output (ignoré par Git)
├── App.config
├── App.xaml / App.xaml.cs
├── MainWindow.xaml / MainWindow.xaml.cs
├── BUMDA QR CODE.csproj
├── .gitignore
└── README.md
```

## Installation et exécution

1. Ouvrir le fichier `BUMDA QR CODE.csproj` dans Visual Studio 2019/2022 (ou plus récent).
2. S'assurer que le framework cible est **.NET Framework 4.7.2**.
3. Restaurer les packages NuGet (QRCoder, System.Text.Json).
4. Compiler et lancer l'application (F5).

## Licence

Projet interne BUMDA.