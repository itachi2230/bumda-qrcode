using System;
using System.IO;
using System.Linq;
using QRCoder;
using BUMDA_QR_CODE.Models;

namespace BUMDA_QR_CODE.Services
{
    public class QrBadgeService
    {
        private static readonly char[] InvalidFileNameChars = Path.GetInvalidFileNameChars();

        /// <summary>
        /// Genere un QR code PNG noir sur blanc et l'enregistre.
        /// Retourne le chemin complet du fichier cree.
        /// </summary>
        public string GenerateAndSave(EmployeeInfo employee, QrSettings settings)
        {
            var qrText = employee.ToQrText();

            // Generation QR avec QRCoder (pas de System.Drawing)
            var generator = new QRCodeGenerator();
            var qrData = generator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.Q);

            var pngEncoder = new PngByteQRCode(qrData);
            var moduleSize = Clamp(settings.ModuleSize, 1, 50);
            var quietZone = Clamp(settings.QuietZoneModules, 0, 10);

            var pngBytes = pngEncoder.GetGraphic(moduleSize, true);

            // Nom de fichier
            var baseName = BuildFileName(employee, settings);
            var folder = GetOutputFolder(settings);
            var filePath = GetUniqueFilePath(folder, baseName, settings.DuplicateHandling);

            File.WriteAllBytes(filePath, pngBytes);
            return filePath;
        }

        private string BuildFileName(EmployeeInfo employee, QrSettings settings)
        {
            string raw;
            if (settings.FileNamePattern == FileNamePattern.Nom)
                raw = employee.Nom;
            else if (settings.FileNamePattern == FileNamePattern.Prenom)
                raw = employee.Prenom;
            else if (settings.FileNamePattern == FileNamePattern.Numero)
                raw = employee.Numero;
            else
                raw = $"{employee.Nom}_{employee.Prenom}";

            if (string.IsNullOrWhiteSpace(raw))
                raw = $"Employe_{DateTime.Now:yyyyMMdd_HHmmss}";

            return SanitizeFileName(raw);
        }

        private string SanitizeFileName(string name)
        {
            foreach (var c in InvalidFileNameChars)
                name = name.Replace(c, '_');

            // Supprimer les espaces en fin et points (interdits en fin de nom Windows)
            name = name.TrimEnd(' ', '.');
            if (string.IsNullOrEmpty(name))
                name = "Employe";

            return name;
        }

        private string GetUniqueFilePath(string folder, string baseName, DuplicateHandling handling)
        {
            var fullPath = Path.Combine(folder, baseName + ".png");

            if (!File.Exists(fullPath))
                return fullPath;

            if (handling == DuplicateHandling.Overwrite)
                return fullPath;

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            return Path.Combine(folder, $"{baseName}_{timestamp}.png");
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private string GetOutputFolder(QrSettings settings)
        {
            var folder = settings.OutputFolder;
            if (string.IsNullOrWhiteSpace(folder))
                folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "BUMDA QR CODE");

            Directory.CreateDirectory(folder);
            return folder;
        }
    }
}
