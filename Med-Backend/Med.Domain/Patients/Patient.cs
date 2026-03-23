using Med.Domain.Patients;
using System;

namespace Med.Domain.Patients
{
    internal class Patient : BaseEntity, IAggregateRoot
    {
        public InformationPersonnelles InformationsPersonnelles { get; private set; }
        public InformationsContact InformationsContact { get; private set; }
        public Guid DossierMedicalId { get; private set; }
        public Guid CompteUtilisateurId { get; private set; }
        public DateTime CreeLe { get; private set; }

        protected Patient() { } // EF Core

        private Patient(
            InformationPersonnelles informationsPersonnelles,
            InformationsContact informationsContact,
            Guid compteUtilisateurId)
        {
            Id = Guid.NewGuid();
            InformationsPersonnelles = informationsPersonnelles;
            InformationsContact = informationsContact;
            CompteUtilisateurId = compteUtilisateurId;
            DossierMedicalId = Guid.NewGuid();
            CreeLe = DateTime.UtcNow;
        }

        // ✅ Seul point d'entrée
        public static Patient Create(
            InformationPersonnelles informationsPersonnelles,
            InformationsContact informationsContact,
            Guid compteUtilisateurId)
        {
            ArgumentNullException.ThrowIfNull(informationsPersonnelles);
            ArgumentNullException.ThrowIfNull(informationsContact);

            if (compteUtilisateurId == Guid.Empty)
                throw new ArgumentException("CompteUtilisateurId invalide.");

            return new Patient(informationsPersonnelles, informationsContact, compteUtilisateurId);
        }

        // US4 — secrétaire modifie la fiche patient
        public void MettreAJourInformationsPersonnelles(
            InformationPersonnelles nouvellesInfos)
        {
            ArgumentNullException.ThrowIfNull(nouvellesInfos);
            InformationsPersonnelles = nouvellesInfos;
        }

        // US8 — patient met à jour ses coordonnées
        public void MettreAJourContact(InformationsContact nouvellesInfos)
        {
            ArgumentNullException.ThrowIfNull(nouvellesInfos);
            InformationsContact = nouvellesInfos;
        }

        // Propriétés utiles
        public string NomComplet => InformationsPersonnelles.NomComplet;
        public int Age => InformationsPersonnelles.Age;
    }
}