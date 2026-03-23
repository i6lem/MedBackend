using Med.Domain.Facturation.Enumerations;
using System;

namespace Med.Domain.Facturation
{
    internal class Paiement : BaseEntity
    {
        public decimal Montant { get; private set; }
        public ModePaiement Mode { get; private set; }
        public DateTime Date { get; private set; }
        public Guid FactureId { get; private set; }

        protected Paiement() { } // EF Core

        private Paiement(decimal montant, ModePaiement mode, Guid factureId)
        {
            Id = Guid.NewGuid();
            Montant = montant;
            Mode = mode;
            Date = DateTime.UtcNow;
            FactureId = factureId;
        }

        // ✅ Seul point d'entrée
        public static Paiement Create(decimal montant, ModePaiement mode, Guid factureId)
        {
            if (montant <= 0)
                throw new ArgumentException("Le montant doit être positif.");
            if (factureId == Guid.Empty)
                throw new ArgumentException("FactureId invalide.");

            return new Paiement(montant, mode, factureId);
        }
    }
}