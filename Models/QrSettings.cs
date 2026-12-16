using System;

namespace BUMDA_QR_CODE.Models
{
    public enum DuplicateHandling
    {
        Timestamp,   // renomme avec horodatage si le fichier existe deja
        Overwrite    // ecrase le fichier existant
    }

    public enum FileNamePattern
    {
        Nom,
        Prenom,
        Numero,
        Nom_Prenom
    }

    public class QrSettings
    {
        public string OutputFolder { get; set; } = string.Empty;
        public FileNamePattern FileNamePattern { get; set; } = FileNamePattern.Nom_Prenom;
        public DuplicateHandling DuplicateHandling { get; set; } = DuplicateHandling.Timestamp;
        public int ModuleSize { get; set; } = 20; // taille d'un module QR en pixels
        public int QuietZoneModules { get; set; } = 4; // marge blanche autour du QR

        public QrSettings() { }
    }
}