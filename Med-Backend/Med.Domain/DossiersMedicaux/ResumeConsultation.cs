using System;

namespace Med.Domain.DossiersMedicaux
{
    internal class ResumeConsultation : BaseEntity
    {
        public Guid ConsultationId { get; private set; }
        public string Symptomes { get; private set; }
        public string Diagnostic { get; private set; }
        public string Traitement { get; private set; }
        public string Notes { get; private set; }
        public DateTime Date { get; private set; }
        public Guid DossierMedicalId { get; private set; }

        protected ResumeConsultation() { } // EF Core

        private ResumeConsultation(
            Guid consultationId,
            string symptomes,
            string diagnostic,
            string traitement,
            string notes,
            Guid dossierMedicalId)
        {
            Id = Guid.NewGuid();
            ConsultationId = consultationId;
            Symptomes = symptomes;
            Diagnostic = diagnostic;
            Traitement = traitement;
            Notes = notes;
            Date = DateTime.UtcNow;
            DossierMedicalId = dossierMedicalId;
        }

        // ✅ Seul point d'entrée — validation ici uniquement
        public static ResumeConsultation Create(
            Guid consultationId,
            string symptomes,
            string diagnostic,
            string traitement,
            string notes,
            Guid dossierMedicalId)
        {
            if (consultationId == Guid.Empty)
                throw new ArgumentException("ConsultationId invalide.");
            if (string.IsNullOrWhiteSpace(symptomes))
                throw new ArgumentException("Les symptômes sont requis.");
            if (string.IsNullOrWhiteSpace(diagnostic))
                throw new ArgumentException("Le diagnostic est requis.");
            if (string.IsNullOrWhiteSpace(traitement))
                throw new ArgumentException("Le traitement est requis.");
            if (dossierMedicalId == Guid.Empty)
                throw new ArgumentException("DossierMedicalId invalide.");

            return new ResumeConsultation(
                consultationId, symptomes, diagnostic,
                traitement, notes, dossierMedicalId);
        }
    }
}