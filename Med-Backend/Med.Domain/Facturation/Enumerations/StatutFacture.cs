namespace Med.Domain.Facturation.Enumerations
{
    public enum StatutFacture
    {
        EnAttente = 1,      // générée automatiquement
        PartiellemntPayee = 2, // paiement partiel
        Payee = 3,          // paiement complet
        Annulee = 4         // annulation
    }
}
