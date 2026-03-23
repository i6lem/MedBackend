using Med.Domain.Facturation.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Med.Domain.Facturation
{
    internal class Facture : BaseEntity, IAggregateRoot
    {
        public Guid ConsultationId { get; private set; }
        public Guid PatientId { get; private set; }
        public decimal MontantTotal { get; private set; }
        public StatutFacture Statut { get; private set; }
        public DateTime CreeLe { get; private set; }
        public DateTime? PayeeLe { get; private set; }

        private readonly List<Paiement> _paiements = new();
        public IReadOnlyCollection<Paiement> Paiements => _paiements.AsReadOnly();

        // Montant déjà payé
        public decimal MontantPaye => _paiements.Sum(p => p.Montant);

        // Montant restant
        public decimal MontantRestant => MontantTotal - MontantPaye;

        protected Facture() { } // EF Core

        private Facture(Guid consultationId, Guid patientId, decimal montantTotal)
        {
            Id = Guid.NewGuid();
            ConsultationId = consultationId;
            PatientId = patientId;
            MontantTotal = montantTotal;
            Statut = StatutFacture.EnAttente;
            CreeLe = DateTime.UtcNow;
        }

        // ✅ Seul point d'entrée — US15
        public static Facture Create(
            Guid consultationId,
            Guid patientId,
            decimal montantTotal)
        {
            if (consultationId == Guid.Empty)
                throw new ArgumentException("ConsultationId invalide.");
            if (patientId == Guid.Empty)
                throw new ArgumentException("PatientId invalide.");
            if (montantTotal <= 0)
                throw new ArgumentException("Le montant total doit être positif.");

            return new Facture(consultationId, patientId, montantTotal);
        }

        // US16 — secrétaire enregistre un paiement
        public void EnregistrerPaiement(decimal montant, ModePaiement mode)
        {
            if (Statut == StatutFacture.Payee)
                throw new InvalidOperationException("La facture est déjà payée.");
            if (Statut == StatutFacture.Annulee)
                throw new InvalidOperationException("Impossible de payer une facture annulée.");
            if (montant <= 0)
                throw new ArgumentException("Le montant doit être positif.");
            if (montant > MontantRestant)
                throw new ArgumentException(
                    $"Le montant dépasse le restant dû ({MontantRestant} DT).");

            // ✅ Paiement.Create() au lieu de new()
            var paiement = Paiement.Create(montant, mode, Id);
            _paiements.Add(paiement);

            // Mise à jour automatique du statut
            if (MontantRestant == 0)
            {
                Statut = StatutFacture.Payee;
                PayeeLe = DateTime.UtcNow;
            }
            else
            {
                Statut = StatutFacture.PartiellemntPayee;
            }
        }

        // Annulation de la facture
        public void Annuler()
        {
            if (Statut == StatutFacture.Payee)
                throw new InvalidOperationException(
                    "Impossible d'annuler une facture déjà payée.");
            if (Statut == StatutFacture.Annulee)
                throw new InvalidOperationException(
                    "La facture est déjà annulée.");

            Statut = StatutFacture.Annulee;
        }

        // US17, US18
        public bool EstPayee => Statut == StatutFacture.Payee;
        public bool EstEnAttente => Statut == StatutFacture.EnAttente;
    }
}