using Med.Domain.Patients.Enumerations;

namespace Med.Domain.Patients
{
    public record InformationPersonnelles : IValueObject
    {
        public string Prenom { get; init; }
        public string Nom { get; init; }
        public DateTime DateNaissance { get; init; }
        public Genre Genre { get; init; }

        protected InformationPersonnelles() { } // EF Core

        private InformationPersonnelles(
            string prenom,
            string nom,
            DateTime dateNaissance,
            Genre genre)
        {
            Prenom = prenom.Trim();
            Nom = nom.Trim();
            DateNaissance = dateNaissance;
            Genre = genre;
        }

        // ✅ Seul point d'entrée — validation ici uniquement
        public static InformationPersonnelles Create(
            string prenom,
            string nom,
            DateTime dateNaissance,
            Genre genre)
        {
            if (string.IsNullOrWhiteSpace(prenom))
                throw new ArgumentException("Le prénom est requis.");
            if (string.IsNullOrWhiteSpace(nom))
                throw new ArgumentException("Le nom est requis.");
            if (dateNaissance > DateTime.UtcNow)
                throw new ArgumentException(
                    "La date de naissance ne peut pas être dans le futur.");
            if (dateNaissance < DateTime.UtcNow.AddYears(-150))
                throw new ArgumentException(
                    "La date de naissance est invalide.");

            return new InformationPersonnelles(prenom, nom, dateNaissance, genre);
        }

        // US8 — calcul automatique de l'âge
        public int Age
        {
            get
            {
                var today = DateTime.UtcNow.Date;
                var age = today.Year - DateNaissance.Year;
                if (DateNaissance.Date > today.AddYears(-age))
                    age--;
                return age;
            }
        }

        public string NomComplet => $"{Prenom} {Nom}";
    }
}