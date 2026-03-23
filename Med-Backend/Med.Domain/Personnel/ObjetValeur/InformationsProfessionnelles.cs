namespace Med.Domain.Personnel.ObjetValeur
{
    public record InformationsProfessionnelles : IValueObject
    {
        public string Prenom { get; init; }
        public string Nom { get; init; }
        public string Telephone { get; init; }
        public string Email { get; init; }

        protected InformationsProfessionnelles() { } // EF Core

        private InformationsProfessionnelles(
            string prenom,
            string nom,
            string telephone,
            string email)
        {
            Prenom = prenom.Trim();
            Nom = nom.Trim();
            Telephone = telephone.Trim();
            Email = email.Trim().ToLower();
        }

        // ✅ Seul point d'entrée — validation ici uniquement
        public static InformationsProfessionnelles Create(
            string prenom,
            string nom,
            string telephone,
            string email)
        {
            if (string.IsNullOrWhiteSpace(prenom))
                throw new ArgumentException("Le prénom est requis.");
            if (string.IsNullOrWhiteSpace(nom))
                throw new ArgumentException("Le nom est requis.");
            if (string.IsNullOrWhiteSpace(telephone))
                throw new ArgumentException("Le téléphone est requis.");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("L'email est requis.");
            if (!email.Contains('@'))
                throw new ArgumentException("L'email est invalide.");

            return new InformationsProfessionnelles(prenom, nom, telephone, email);
        }

        public string NomComplet => $"{Prenom} {Nom}";
    }
}