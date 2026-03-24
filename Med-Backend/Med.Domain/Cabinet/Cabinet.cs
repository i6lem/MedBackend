namespace Med.Domain.Cabinet
{
    public class Cabinet : BaseEntity, IAggregateRoot
    {
        public string? Nom { get; private set; }
        public string? Adresse { get; private set; }
        public string? Telephone { get; private set; }
        public string? Email { get; private set; }
        public string? UrlLogo { get; private set; }
        public DateTime CreeLe { get; private set; }
        public DateTime? MisAJourLe { get; private set; }

        private readonly List<Guid> _medecinIds = [];
        private readonly List<Guid> _secretaireIds = [];

        public IReadOnlyCollection<Guid> MedecinIds => _medecinIds.AsReadOnly();
        public IReadOnlyCollection<Guid> SecretaireIds => _secretaireIds.AsReadOnly();

        protected Cabinet() { }

        private Cabinet(
            string nom,
            string adresse,
            string telephone,
            string email,
            string? urlLogo)
        {
            Id = Guid.NewGuid();
            Nom = nom;
            Adresse = adresse;
            Telephone = telephone;
            Email = email;
            UrlLogo = urlLogo;
            CreeLe = DateTime.UtcNow;
        }

        public static Cabinet Create(
            string nom,
            string adresse,
            string telephone,
            string email,
            string? urlLogo = null)
        {
            if (string.IsNullOrWhiteSpace(nom))
                throw new ArgumentException("Le nom est requis.");
            if (string.IsNullOrWhiteSpace(adresse))
                throw new ArgumentException("L'adresse est requise.");
            if (string.IsNullOrWhiteSpace(telephone))
                throw new ArgumentException("Le téléphone est requis.");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("L'email est requis.");
            if (!email.Contains('@'))
                throw new ArgumentException("L'email est invalide.");

            return new Cabinet(nom, adresse, telephone, email, urlLogo);
        }

        public void MettreAJourInformations(
            string nom,
            string adresse,
            string telephone,
            string email,
            string? urlLogo = null)
        {
            if (string.IsNullOrWhiteSpace(nom))
                throw new ArgumentException("Le nom est requis.");
            if (string.IsNullOrWhiteSpace(adresse))
                throw new ArgumentException("L'adresse est requise.");
            if (string.IsNullOrWhiteSpace(telephone))
                throw new ArgumentException("Le téléphone est requis.");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("L'email est requis.");

            Nom = nom;
            Adresse = adresse;
            Telephone = telephone;
            Email = email;
            UrlLogo = urlLogo;
            MisAJourLe = DateTime.UtcNow;
        }

        public void AjouterMedecin(Guid medecinId)
        {
            if (medecinId == Guid.Empty)
                throw new ArgumentException("MedecinId invalide.");
            if (_medecinIds.Contains(medecinId))
                throw new InvalidOperationException(
                    "Ce médecin est déjà dans le cabinet.");
            _medecinIds.Add(medecinId);
            MisAJourLe = DateTime.UtcNow;
        }

        public void RetirerMedecin(Guid medecinId)
        {
            if (!_medecinIds.Contains(medecinId))
                throw new InvalidOperationException(
                    "Ce médecin n'est pas dans le cabinet.");
            _medecinIds.Remove(medecinId);
            MisAJourLe = DateTime.UtcNow;
        }

        public void AjouterSecretaire(Guid secretaireId)
        {
            if (secretaireId == Guid.Empty)
                throw new ArgumentException("SecretaireId invalide.");
            if (_secretaireIds.Contains(secretaireId))
                throw new InvalidOperationException(
                    "Cette secrétaire est déjà dans le cabinet.");
            _secretaireIds.Add(secretaireId);
            MisAJourLe = DateTime.UtcNow;
        }

        public void RetirerSecretaire(Guid secretaireId)
        {
            if (!_secretaireIds.Contains(secretaireId))
                throw new InvalidOperationException(
                    "Cette secrétaire n'est pas dans le cabinet.");
            _secretaireIds.Remove(secretaireId);
            MisAJourLe = DateTime.UtcNow;
        }

        public bool ContientMedecin(Guid medecinId)
            => _medecinIds.Contains(medecinId);
        public bool ContientSecretaire(Guid secretaireId)
            => _secretaireIds.Contains(secretaireId);
    }
}