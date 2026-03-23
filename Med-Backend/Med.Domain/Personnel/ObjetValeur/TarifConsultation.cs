namespace Med.Domain.Personnel.ObjetValeur
{
    public record TarifConsultation : IValueObject
    {
        public string TypeConsultation { get; init; }
        public decimal Montant { get; init; }
        public string Devise { get; init; }

        protected TarifConsultation() { } // EF Core

        private TarifConsultation(
            string typeConsultation,
            decimal montant,
            string devise = "DT")
        {
            if (string.IsNullOrWhiteSpace(typeConsultation))
                throw new ArgumentException("Le type de consultation est requis.");
            if (montant <= 0)
                throw new ArgumentException("Le tarif doit être positif.");
            if (string.IsNullOrWhiteSpace(devise))
                throw new ArgumentException("La devise est requise.");

            TypeConsultation = typeConsultation.Trim();
            Montant = montant;
            Devise = devise.Trim().ToUpper();
        }

        public static TarifConsultation Create(
        string typeConsultation,
        decimal montant,
        string devise = "DT")
        {
            if (string.IsNullOrWhiteSpace(typeConsultation))
                throw new ArgumentException("Le type de consultation est requis.");
            if (montant <= 0)
                throw new ArgumentException("Le tarif doit être positif.");
            if (string.IsNullOrWhiteSpace(devise))
                throw new ArgumentException("La devise est requise.");

            return new TarifConsultation(typeConsultation, montant, devise);
        }
        public override string ToString() => $"{Montant} {Devise}";
    }
}