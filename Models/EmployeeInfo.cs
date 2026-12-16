using System;

namespace BUMDA_QR_CODE.Models
{
    public class EmployeeInfo
    {
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Pseudonyme { get; set; } = string.Empty;
        public string Qualite { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;

        /// <summary>
        /// Texte structuré encodé dans le QR code (lisible à l'oeil humain aussi).
        /// </summary>
        public string ToQrText()
        {
            return $"Nom : {Nom}" + Environment.NewLine +
                   $"Prenom : {Prenom}" + Environment.NewLine +
                   $"Pseudonyme : {Pseudonyme}" + Environment.NewLine +
                   $"Qualite : {Qualite}" + Environment.NewLine +
                   $"Numero : {Numero}";
        }
    }
}