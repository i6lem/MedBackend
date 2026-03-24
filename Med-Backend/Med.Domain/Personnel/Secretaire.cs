using Med.Domain.Personnel.ObjetValeur;

namespace Med.Domain.Personnel
{
    public class Secretaire : BaseEntity, IAggregateRoot
    {
        public Guid CompteUtilisateurId { get; private set; }
        public Guid MedecinId { get; private set; }
        public InformationsProfessionnelles? Informations { get; private set; }
        public DateTime CreeLe { get; private set; }

        protected Secretaire() { }

        private Secretaire(
            Guid compteUtilisateurId,
            Guid medecinId,
            InformationsProfessionnelles informations)
        {
            Id = Guid.NewGuid();
            CompteUtilisateurId = compteUtilisateurId;
            MedecinId = medecinId;
            Informations = informations;
            CreeLe = DateTime.UtcNow;
        }

        public static Secretaire Create(
            Guid compteUtilisateurId,
            Guid medecinId,
            InformationsProfessionnelles informations)
        {
            if (compteUtilisateurId == Guid.Empty)
                throw new ArgumentException("CompteUtilisateurId invalide.");
            if (medecinId == Guid.Empty)
                throw new ArgumentException("MedecinId invalide.");
            ArgumentNullException.ThrowIfNull(informations);

            return new Secretaire(compteUtilisateurId, medecinId, informations);
        }

        public void MettreAJourInformations(InformationsProfessionnelles nouvellesInfos)
        {
            ArgumentNullException.ThrowIfNull(nouvellesInfos);
            Informations = nouvellesInfos;
        }

        public string NomComplet => Informations?.NomComplet ?? string.Empty;
    }
}