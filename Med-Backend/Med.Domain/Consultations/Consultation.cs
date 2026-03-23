using Med.Domain.Consultations.Enumerations;
using Med.Domain.DossiersMedicaux; // ✅ déjà présent
using System;

namespace Med.Domain.Consultations
{
    internal class Consultation : BaseEntity, IAggregateRoot
    {
        public Guid RendezVousId { get; private set; }
        public Guid MedecinId { get; private set; }
        public Guid PatientId { get; private set; }
        public EnregistrementVocal EnregistrementVocal { get; private set; }
        public string Transcription { get; private set; }
        public ResumeClinique ResumeClinique { get; private set; }
        public StatutValidation Statut { get; private set; }
        public DateTime CreeLe { get; private set; }
        public DateTime? ValideLe { get; private set; }

        protected Consultation() { } // EF Core

        private Consultation(Guid rendezVousId, Guid medecinId, Guid patientId)
        {
            Id = Guid.NewGuid();
            RendezVousId = rendezVousId;
            MedecinId = medecinId;
            PatientId = patientId;
            Statut = StatutValidation.Brouillon;
            CreeLe = DateTime.UtcNow;
        }

        public static Consultation Create(
            Guid rendezVousId,
            Guid medecinId,
            Guid patientId)
        {
            if (rendezVousId == Guid.Empty)
                throw new ArgumentException("RendezVousId invalide.");
            if (medecinId == Guid.Empty)
                throw new ArgumentException("MedecinId invalide.");
            if (patientId == Guid.Empty)
                throw new ArgumentException("PatientId invalide.");

            return new Consultation(rendezVousId, medecinId, patientId);
        }

        public void AjouterEnregistrement(EnregistrementVocal enregistrement)
        {
            ArgumentNullException.ThrowIfNull(enregistrement);
            if (Statut == StatutValidation.Valide)
                throw new InvalidOperationException(
                    "Impossible de modifier une consultation validée.");
            EnregistrementVocal = enregistrement;
        }

        public void AjouterTranscription(string transcription)
        {
            if (string.IsNullOrWhiteSpace(transcription))
                throw new ArgumentException("La transcription est requise.");
            if (Statut == StatutValidation.Valide)
                throw new InvalidOperationException(
                    "Impossible de modifier une consultation validée.");
            Transcription = transcription;
        }

        public void AjouterResumeClinique(ResumeClinique resume)
        {
            ArgumentNullException.ThrowIfNull(resume);
            if (Statut == StatutValidation.Valide)
                throw new InvalidOperationException(
                    "Impossible de modifier une consultation validée.");
            ResumeClinique = resume;
        }

        public void CorrigerResume(
            string symptomes,
            string diagnostic,
            string traitement,
            string recommandations)
        {
            if (Statut == StatutValidation.Valide)
                throw new InvalidOperationException(
                    "Impossible de corriger une consultation déjà validée.");
            if (ResumeClinique is null)
                throw new InvalidOperationException("Aucun résumé à corriger.");

            ResumeClinique = ResumeClinique.Corriger(
                symptomes, diagnostic, traitement, recommandations);
        }

        // ✅ ResumeConsultation (avec e) — corrigé
        public ResumeConsultation Valider()
        {
            if (Statut == StatutValidation.Valide)
                throw new InvalidOperationException("Consultation déjà validée.");
            if (EnregistrementVocal is null)
                throw new InvalidOperationException(
                    "Impossible de valider sans enregistrement vocal.");
            if (string.IsNullOrWhiteSpace(Transcription))
                throw new InvalidOperationException(
                    "Impossible de valider sans transcription.");
            if (ResumeClinique is null)
                throw new InvalidOperationException(
                    "Impossible de valider sans résumé clinique.");

            Statut = StatutValidation.Valide;
            ValideLe = DateTime.UtcNow;

            // ✅ ResumeConsultation.Create() — corrigé
            return ResumeConsultation.Create(
                Id,
                ResumeClinique.Symptomes,
                ResumeClinique.Diagnostic,
                ResumeClinique.Traitement,
                ResumeClinique.Recommandations,
                PatientId);
        }
    }
}