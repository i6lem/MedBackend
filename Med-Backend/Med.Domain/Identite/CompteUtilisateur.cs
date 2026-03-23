using Med.Domain.Identite.Enumerations;
using Med.Domain.Identite.ObjetValeur;
using System;
using System.Security.Principal;

namespace Med.Domain.Identite
{
    internal class CompteUtilisateur : BaseEntity, IAggregateRoot
    {
        public Identifiants Identifiants { get; private set; }
        public Role Role { get; private set; }
        public StatutCompte Statut { get; private set; }
        public Guid? ProfilId { get; private set; } // PatientId ou MedecinId
        public DateTime CreeLe { get; private set; }
        public DateTime? DerniereConnexion { get; private set; }

        protected CompteUtilisateur() { } // EF Core

        private CompteUtilisateur(
            string email,
            string motDePasseHash,
            Role role,
            Guid? profilId)
        {
            Id = Guid.NewGuid();
            Identifiants = Identifiants.Create(email, motDePasseHash); // ✅ Create()
            Role = role;
            Statut = StatutCompte.Inactif; // inactif jusqu'à activation
            ProfilId = profilId;
            CreeLe = DateTime.UtcNow;
        }

        // ✅ Seul point d'entrée
        public static CompteUtilisateur Create(
            string email,
            string motDePasseHash,
            Role role,
            Guid? profilId = null)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("L'email est requis.");
            if (string.IsNullOrWhiteSpace(motDePasseHash))
                throw new ArgumentException("Le mot de passe est requis.");

            return new CompteUtilisateur(email, motDePasseHash, role, profilId);
        }

        // US2, US3 — activation du compte
        public void Activer()
        {
            if (Statut == StatutCompte.Actif)
                throw new InvalidOperationException("Le compte est déjà actif.");
            if (Statut == StatutCompte.Suspendu)
                throw new InvalidOperationException(
                    "Impossible d'activer un compte suspendu.");

            Statut = StatutCompte.Actif;
        }

        // US2 — admin désactive un compte
        public void Desactiver()
        {
            if (Statut == StatutCompte.Inactif)
                throw new InvalidOperationException("Le compte est déjà inactif.");

            Statut = StatutCompte.Inactif;
        }

        // US2 — admin suspend un compte
        public void Suspendre()
        {
            if (Statut == StatutCompte.Suspendu)
                throw new InvalidOperationException("Le compte est déjà suspendu.");

            Statut = StatutCompte.Suspendu;
        }

        // US1 — connexion sécurisée
        public void EnregistrerConnexion()
        {
            if (Statut != StatutCompte.Actif)
                throw new InvalidOperationException(
                    "Le compte doit être actif pour se connecter.");

            DerniereConnexion = DateTime.UtcNow;
        }

        // US2 — modifier le rôle
        public void ChangerRole(Role nouveauRole)
        {
            if (Role == nouveauRole)
                throw new InvalidOperationException("Le compte a déjà ce rôle.");

            Role = nouveauRole;
        }

        // US1 — modifier le mot de passe
        public void ChangerMotDePasse(string nouveauHash)
        {
            if (string.IsNullOrWhiteSpace(nouveauHash))
                throw new ArgumentException("Le nouveau mot de passe est requis.");

            // ✅ Identifiants.Create() au lieu de new Identifiants()
            Identifiants = Identifiants.Create(Identifiants.Email, nouveauHash);
        }

        // Vérifications utiles
        public bool EstActif => Statut == StatutCompte.Actif;
        public bool EstAdmin => Role == Role.ADMIN;
        public bool EstMedecin => Role == Role.Medecin;
        public bool EstSecretaire => Role == Role.Secretaire;
        public bool EstPatient => Role == Role.Patient;
    }
}