using Med.Domain.RendezVous.Enumerations;
using Med.Domain.RendezVous.ObjetValeur;
using System;

namespace Med.Domain.RendezVous
{
    public class RendezVous : BaseEntity, IAggregateRoot
    {
        public Guid PatientId { get; private set; }
        public Guid MedecinId { get; private set; }
        public CreneauHoraire Creneau { get; private set; }
        public StatutRendezVous Statut { get; private set; }
        public string Motif { get; private set; }
        public bool RappelEnvoye { get; private set; }
        public DateTime CreeLe { get; private set; }

        protected RendezVous() { } // EF Core

        private RendezVous(
            Guid patientId,
            Guid medecinId,
            CreneauHoraire creneau,
            string motif)
        {
            Id = Guid.NewGuid();
            PatientId = patientId;
            MedecinId = medecinId;
            Creneau = creneau;
            Motif = motif;
            Statut = StatutRendezVous.Planifie;
            RappelEnvoye = false;
            CreeLe = DateTime.UtcNow;
        }

        // ✅ Seul point d'entrée
        public static RendezVous Create(
            Guid patientId,
            Guid medecinId,
            CreneauHoraire creneau,
            string motif)
        {
            if (patientId == Guid.Empty)
                throw new ArgumentException("PatientId invalide.");
            if (medecinId == Guid.Empty)
                throw new ArgumentException("MedecinId invalide.");
            ArgumentNullException.ThrowIfNull(creneau);
            if (string.IsNullOrWhiteSpace(motif))
                throw new ArgumentException("Le motif est requis.");

            return new RendezVous(patientId, medecinId, creneau, motif);
        }

        // US12 — patient confirme son rendez-vous
        public void Confirmer()
        {
            if (Statut != StatutRendezVous.Planifie)
                throw new InvalidOperationException(
                    "Seul un rendez-vous planifié peut être confirmé.");

            Statut = StatutRendezVous.Confirme;
        }

        // US11 — secrétaire ou patient annule
        public void Annuler()
        {
            if (Statut == StatutRendezVous.Termine)
                throw new InvalidOperationException(
                    "Impossible d'annuler un rendez-vous terminé.");
            if (Statut == StatutRendezVous.Annule)
                throw new InvalidOperationException(
                    "Le rendez-vous est déjà annulé.");

            Statut = StatutRendezVous.Annule;
        }

        // US11 — secrétaire modifie le créneau
        public void ModifierCreneau(CreneauHoraire nouveauCreneau)
        {
            ArgumentNullException.ThrowIfNull(nouveauCreneau);

            if (Statut == StatutRendezVous.Termine || Statut == StatutRendezVous.Annule)
                throw new InvalidOperationException(
                    "Impossible de modifier ce rendez-vous.");

            Creneau = nouveauCreneau;
        }

        // US15 — déclenche la facturation automatique
        public void Terminer()
        {
            if (Statut != StatutRendezVous.Confirme && Statut != StatutRendezVous.Planifie)
                throw new InvalidOperationException(
                    "Le rendez-vous doit être planifié ou confirmé pour être terminé.");

            Statut = StatutRendezVous.Termine;
        }

        // US14 — patient absent
        public void MarquerAbsent()
        {
            if (Statut != StatutRendezVous.Planifie && Statut != StatutRendezVous.Confirme)
                throw new InvalidOperationException(
                    "Le rendez-vous doit être planifié ou confirmé.");

            Statut = StatutRendezVous.Absent;
        }

        // US14 — rappel envoyé avant rendez-vous
        public void MarquerRappelEnvoye()
        {
            if (RappelEnvoye)
                throw new InvalidOperationException("Le rappel a déjà été envoyé.");

            RappelEnvoye = true;
        }
    }
}