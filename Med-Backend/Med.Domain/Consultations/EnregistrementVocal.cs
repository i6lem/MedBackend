namespace Med.Domain.Consultations
{
    public record EnregistrementVocal : IValueObject
    {
        public string UrlFichier { get; init; }
        public TimeSpan Duree { get; init; }
        public DateTime EnregistreA { get; init; }

        protected EnregistrementVocal() { } // EF Core

        private EnregistrementVocal(string urlFichier, TimeSpan duree)
        {
            UrlFichier = urlFichier;
            Duree = duree;
            EnregistreA = DateTime.UtcNow;
        }

        // ✅ Seul point d'entrée — validation ici uniquement
        public static EnregistrementVocal Create(string urlFichier, TimeSpan duree)
        {
            if (string.IsNullOrWhiteSpace(urlFichier))
                throw new ArgumentException("L'URL de l'enregistrement est requise.");
            if (duree <= TimeSpan.Zero)
                throw new ArgumentException("La durée doit être positive.");

            return new EnregistrementVocal(urlFichier, duree);
        }
    }
}