namespace Med.Domain.Consultations
{
    public record ResumeClinique : IValueObject
    {
        public string Symptomes { get; init; }
        public string Diagnostic { get; init; }
        public string Traitement { get; init; }
        public string Recommandations { get; init; }

        protected ResumeClinique() { } // EF Core

        private ResumeClinique(
            string symptomes,
            string diagnostic,
            string traitement,
            string recommandations)
        {
            Symptomes = symptomes;
            Diagnostic = diagnostic;
            Traitement = traitement;
            Recommandations = recommandations;
        }

        // ✅ Seul point d'entrée — validation ici uniquement
        public static ResumeClinique Create(
            string symptomes,
            string diagnostic,
            string traitement,
            string recommandations)
        {
            if (string.IsNullOrWhiteSpace(symptomes))
                throw new ArgumentException("Les symptômes sont requis.");
            if (string.IsNullOrWhiteSpace(diagnostic))
                throw new ArgumentException("Le diagnostic est requis.");
            if (string.IsNullOrWhiteSpace(traitement))
                throw new ArgumentException("Le traitement est requis.");

            return new ResumeClinique(symptomes, diagnostic, traitement, recommandations);
        }

        // Médecin corrige le résumé généré
        public ResumeClinique Corriger(
            string symptomes,
            string diagnostic,
            string traitement,
            string recommandations)
            => Create(symptomes, diagnostic, traitement, recommandations);
    }
}