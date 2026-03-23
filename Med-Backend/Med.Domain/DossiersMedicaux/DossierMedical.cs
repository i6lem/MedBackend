using Med.Domain.DossiersMedicaux.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Med.Domain.DossiersMedicaux
{
    internal class DossierMedical : BaseEntity, IAggregateRoot
    {
        public Guid PatientId { get; private set; }

        private readonly List<ResumeConsultation> _resumesConsultations = new();
        private readonly List<DocumentMedical> _documentsMedicaux = new();

        public IReadOnlyCollection<ResumeConsultation> ResumesConsultations
            => _resumesConsultations.AsReadOnly();
        public IReadOnlyCollection<DocumentMedical> DocumentsMedicaux
            => _documentsMedicaux.AsReadOnly();

        protected DossierMedical() { } // EF Core

        private DossierMedical(Guid patientId)
        {
            Id = Guid.NewGuid();
            PatientId = patientId;
        }

        // ✅ Seul point d'entrée
        public static DossierMedical Create(Guid patientId)
        {
            if (patientId == Guid.Empty)
                throw new ArgumentException("PatientId invalide.");

            return new DossierMedical(patientId);
        }

        // US22, US24 — ajouter résumé de consultation
        public void AjouterResumeConsultation(ResumeConsultation resume)
        {
            ArgumentNullException.ThrowIfNull(resume);
            _resumesConsultations.Add(resume);
        }

        // US6 — ajouter document médical
        public void AjouterDocument(DocumentMedical document)
        {
            ArgumentNullException.ThrowIfNull(document);
            _documentsMedicaux.Add(document);
        }

        // US5 — consulter historique
        public IEnumerable<ResumeConsultation> ObtenirHistorique()
            => _resumesConsultations
                .OrderByDescending(r => r.Date)
                .ToList();

        // US6 — consulter documents par type
        public IEnumerable<DocumentMedical> ObtenirDocumentsParType(TypeDocument type)
            => _documentsMedicaux
                .Where(d => d.Type == type)
                .ToList();
    }
} 