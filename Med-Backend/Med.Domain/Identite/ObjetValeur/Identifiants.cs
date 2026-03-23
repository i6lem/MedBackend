namespace Med.Domain.Identite.ObjetValeur
{
    public record Identifiants : IValueObject
    {
        public string Email { get; init; }
        public string MotDePasseHash { get; init; }  // ✅ renommé Password → MotDePasseHash

        protected Identifiants() { } // EF Core

        private Identifiants(string email, string motDePasseHash)
        {
            Email = email.Trim().ToLower();
            MotDePasseHash = motDePasseHash;
        }

        // ✅ Seul point d'entrée — validation ici uniquement
        public static Identifiants Create(string email, string motDePasseHash)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("L'email est requis.");
            if (!email.Contains('@'))
                throw new ArgumentException("L'email est invalide.");
            if (string.IsNullOrWhiteSpace(motDePasseHash))
                throw new ArgumentException("Le mot de passe est requis.");

            return new Identifiants(email, motDePasseHash);
        }
    }
}