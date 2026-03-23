using Med.Domain.Personnel.Enumerations;
using Med.Domain.Personnel.ObjetValeur;

namespace Med.Domain.Personnel
{
    public class Medecin : BaseEntity, IAggregateRoot
    {
        public Guid CompteUtilisateurId { get; private set; }
        public Guid SecretaireId { get; private set; }
        public InformationsProfessionnelles Informations { get; private set; }
        public Specialite Specialite { get; private set; }
        public string NumeroINPE { get; private set; }
        public DateTime CreeLe { get; private set; }

        private readonly List<CreneauTravail> _horaires = new();
        private readonly List<TarifConsultation> _tarifs = new();

        public IReadOnlyCollection<CreneauTravail> Horaires
            => _horaires.AsReadOnly();
        public IReadOnlyCollection<TarifConsultation> Tarifs
            => _tarifs.AsReadOnly();

        protected Medecin() { } // EF Core

        private Medecin(
            Guid compteUtilisateurId,
            InformationsProfessionnelles informations,
            Specialite specialite,
            string numeroINPE)
        {
            Id = Guid.NewGuid();
            CompteUtilisateurId = compteUtilisateurId;
            Informations = informations;
            Specialite = specialite;
            NumeroINPE = numeroINPE.Trim();
            CreeLe = DateTime.UtcNow;
        }

        public static Medecin Create(
            Guid compteUtilisateurId,
            InformationsProfessionnelles informations,
            Specialite specialite,
            string numeroINPE)
        {
            if (compteUtilisateurId == Guid.Empty)
                throw new ArgumentException("CompteUtilisateurId invalide.");
            ArgumentNullException.ThrowIfNull(informations);
            if (string.IsNullOrWhiteSpace(numeroINPE))
                throw new ArgumentException("Le numéro INPE est requis.");

            return new Medecin(compteUtilisateurId, informations, specialite, numeroINPE);
        }

        // US2 — assigner une secrétaire
        public void AssignerSecretaire(Guid secretaireId)
        {
            if (secretaireId == Guid.Empty)
                throw new ArgumentException("SecretaireId invalide.");

            SecretaireId = secretaireId;
        }

        // US10 — médecin définit ses jours et horaires
        public void AjouterHoraire(CreneauTravail creneau)
        {
            ArgumentNullException.ThrowIfNull(creneau);

            var chevauchement = _horaires.Any(h =>
                h.Jour == creneau.Jour &&
                h.HeureDebut < creneau.HeureFin &&
                h.HeureFin > creneau.HeureDebut);

            if (chevauchement)
                throw new InvalidOperationException(
                    $"Un créneau existe déjà ce jour ({creneau.Jour}).");

            _horaires.Add(creneau);
        }

        public void SupprimerHoraire(JourSemaine jour)
        {
            var creneau = _horaires.FirstOrDefault(h => h.Jour == jour);
            if (creneau is null)
                throw new InvalidOperationException(
                    $"Aucun horaire trouvé pour {jour}.");

            _horaires.Remove(creneau);
        }

        // Médecin définit ses tarifs
        public void AjouterTarif(TarifConsultation tarif)
        {
            ArgumentNullException.ThrowIfNull(tarif);

            var existe = _tarifs.Any(t =>
                t.TypeConsultation.Equals(
                    tarif.TypeConsultation,
                    StringComparison.OrdinalIgnoreCase));

            if (existe)
                throw new InvalidOperationException(
                    $"Un tarif existe déjà pour '{tarif.TypeConsultation}'.");

            _tarifs.Add(tarif);
        }

        public void ModifierTarif(string typeConsultation, decimal nouveauMontant)
        {
            var ancien = _tarifs.FirstOrDefault(t =>
                t.TypeConsultation.Equals(
                    typeConsultation,
                    StringComparison.OrdinalIgnoreCase));

            if (ancien is null)
                throw new InvalidOperationException(
                    $"Aucun tarif trouvé pour '{typeConsultation}'.");

            _tarifs.Remove(ancien);
            _tarifs.Add(TarifConsultation.Create(
                typeConsultation, nouveauMontant, ancien.Devise));
        }

        public void MettreAJourInformations(InformationsProfessionnelles nouvellesInfos)
        {
            ArgumentNullException.ThrowIfNull(nouvellesInfos);
            Informations = nouvellesInfos;
        }

        public void ChangerSpecialite(Specialite specialite)
        {
            if (Specialite == specialite)
                throw new InvalidOperationException(
                    "Le médecin a déjà cette spécialité.");
            Specialite = specialite;
        }

        // US13 — vérifier disponibilité
        public bool EstDisponibleLe(JourSemaine jour)
            => _horaires.Any(h => h.Jour == jour);

        // US15 — tarif pour facturation automatique
        public decimal? ObtenirTarif(string typeConsultation)
            => _tarifs.FirstOrDefault(t =>
                t.TypeConsultation.Equals(
                    typeConsultation,
                    StringComparison.OrdinalIgnoreCase))?.Montant;

        public string NomComplet => $"Dr. {Informations.NomComplet}";
    }
} 