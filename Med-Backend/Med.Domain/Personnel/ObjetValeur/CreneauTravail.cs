using Med.Domain.Personnel.Enumerations;
using Med.Domain.RendezVous.ObjetValeur;

namespace Med.Domain.Personnel.ObjetValeur
{
    public record CreneauTravail : IValueObject
    {
        public JourSemaine Jour { get; init; }
        public TimeSpan HeureDebut { get; init; }
        public TimeSpan HeureFin { get; init; }

        protected CreneauTravail() { } // EF Core

        private CreneauTravail(
            JourSemaine jour,
            TimeSpan heureDebut,
            TimeSpan heureFin)
        {
            if (heureDebut >= heureFin)
                throw new ArgumentException("L'heure de début doit être avant l'heure de fin.");
            if (heureDebut < TimeSpan.Zero || heureFin > TimeSpan.FromHours(24))
                throw new ArgumentException("Les heures doivent être valides.");

            Jour = jour;
            HeureDebut = heureDebut;
            HeureFin = heureFin;
        }
        public static CreneauTravail Create(
        JourSemaine jour,
        TimeSpan heureDebut,
        TimeSpan heureFin)
        {
            if (heureDebut >= heureFin)
                throw new ArgumentException("L'heure de début doit être avant l'heure de fin.");
            if (heureDebut < TimeSpan.Zero || heureFin > TimeSpan.FromHours(24))
                throw new ArgumentException("Les heures doivent être valides.");

            return new CreneauTravail(jour, heureDebut, heureFin);
        }
        public static CreneauHoraire Create(
        DateTime date,
        TimeSpan heureDebut,
        TimeSpan heureFin)
        {
            if (date.Date < DateTime.UtcNow.Date)
                throw new ArgumentException("La date ne peut pas être dans le passé.");
            if (heureDebut >= heureFin)
                throw new ArgumentException("L'heure de début doit être avant l'heure de fin.");

            return CreneauHoraire.Create(date, heureDebut, heureFin);
        }

        public TimeSpan Duree => HeureFin - HeureDebut;

        public bool EstOuvertA(TimeSpan heure)
            => heure >= HeureDebut && heure < HeureFin;
    }
}