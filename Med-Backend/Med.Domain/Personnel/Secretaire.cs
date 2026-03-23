using Med.Domain.Personnel.ObjetValeur;
using System;

namespace Med.Domain.Personnel
{
    internal class Secretaire : BaseEntity, IAggregateRoot
    {
        public Guid CompteUtilisateurId { get; private set; }
        public InformationsProfessionnelles Informations { get; private set; }
        public Guid CabinetId { get; private set; }
        public DateTime CreeLe { get; private set; }

        protected Secretaire() { } // EF Core

        private Secretaire(
            Guid compteUtilisateurId,
            InformationsProfessionnelles informations,
            Guid cabinetId)
        {
            Id = Guid.NewGuid();
            CompteUtilisateurId = compteUtilisateurId;
            Informations = informations;
            CabinetId = cabinetId;
            CreeLe = DateTime.UtcNow;
        }

        // ✅ Seul point d'entrée
        public static Secretaire Create(
            Guid compteUtilisateurId,
            InformationsProfessionnelles informations,
            Guid cabinetId)
        {
            if (compteUtilisateurId == Guid.Empty)
                throw new ArgumentException("CompteUtilisateurId invalide.");
            ArgumentNullException.ThrowIfNull(informations);
            if (cabinetId == Guid.Empty)
                throw new ArgumentException("CabinetId invalide.");

            return new Secretaire(compteUtilisateurId, informations, cabinetId);
        }

        // US2 — mettre à jour les informations
        public void MettreAJourInformations(InformationsProfessionnelles nouvellesInfos)
        {
            ArgumentNullException.ThrowIfNull(nouvellesInfos);
            Informations = nouvellesInfos;
        }

        public string NomComplet => Informations.NomComplet;
    }
}