namespace Med.Domain.Patients
{
    public record InformationsContact : IValueObject
    {
        public string Adresse { get; init; }
        public string Telephone { get; init; }
        public string Email { get; init; }

        protected InformationsContact() { } // EF Core

        private InformationsContact(string adresse, string telephone, string email)
        {
            Adresse = adresse?.Trim();
            Telephone = telephone.Trim();
            Email = email.Trim().ToLower();
        }

        // ✅ Seul point d'entrée — validation ici uniquement
        public static InformationsContact Create(
            string adresse,
            string telephone,
            string email)
        {
            if (string.IsNullOrWhiteSpace(telephone))
                throw new ArgumentException("Le téléphone est requis.");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("L'email est requis.");
            if (!email.Contains('@'))
                throw new ArgumentException("L'email est invalide.");

            return new InformationsContact(adresse, telephone, email);
        }
    }
}