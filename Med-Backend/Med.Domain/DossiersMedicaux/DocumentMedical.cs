using Med.Domain.DossiersMedicaux.Enumerations;
using System;

namespace Med.Domain.DossiersMedicaux
{
    internal class DocumentMedical : BaseEntity
    {
        public string Nom { get; private set; }
        public TypeDocument Type { get; private set; }
        public DateTime TelechargeA { get; private set; }
        public Guid DossierMedicalId { get; private set; }

        protected DocumentMedical() { } // EF Core

        private DocumentMedical(
            string nom,
            TypeDocument type,
            Guid dossierMedicalId)
        {
            Id = Guid.NewGuid();
            Nom = nom;
            Type = type;
            TelechargeA = DateTime.UtcNow;
            DossierMedicalId = dossierMedicalId;
        }

        // ✅ Seul point d'entrée
        public static DocumentMedical Create(
            string nom,
            TypeDocument type,
            Guid dossierMedicalId)
        {
            if (string.IsNullOrWhiteSpace(nom))
                throw new ArgumentException("Le nom du document est requis.");
            if (dossierMedicalId == Guid.Empty)
                throw new ArgumentException("DossierMedicalId invalide.");

            return new DocumentMedical(nom, type, dossierMedicalId);
        }
    }
}