namespace Med.Domain.RendezVous.ObjetValeur
{
    public record CreneauHoraire : IValueObject
    {
        public DateTime Date { get; init; }
        public TimeSpan HeureDebut { get; init; }
        public TimeSpan HeureFin { get; init; }

        protected CreneauHoraire() { } // EF Core

        private CreneauHoraire(DateTime date, TimeSpan heureDebut, TimeSpan heureFin)
        {
            Date = date.Date;
            HeureDebut = heureDebut;
            HeureFin = heureFin;
        }

        // ✅ Seul point d'entrée — validation ici uniquement
        public static CreneauHoraire Create(
            DateTime date,
            TimeSpan heureDebut,
            TimeSpan heureFin)
        {
            if (date.Date < DateTime.UtcNow.Date)
                throw new ArgumentException("La date ne peut pas être dans le passé.");
            if (heureDebut >= heureFin)
                throw new ArgumentException("L'heure de début doit être avant l'heure de fin.");
            if (heureDebut < TimeSpan.Zero || heureFin > TimeSpan.FromHours(24))
                throw new ArgumentException("Les heures doivent être valides.");

            return new CreneauHoraire(date, heureDebut, heureFin);
        }

        public TimeSpan Duree => HeureFin - HeureDebut;

        public bool ChevaucheAvec(CreneauHoraire autre)
            => Date == autre.Date
            && HeureDebut < autre.HeureFin
            && HeureFin > autre.HeureDebut;
    }
}