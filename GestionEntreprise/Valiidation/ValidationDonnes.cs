using System;

namespace GestionEntreprise.Validations
{
    public static class ValidationDonnees
    {
        // Vérifie si un texte obligatoire est valide.
        public static void VerifierTexte(
            string texte, string champ)
        {
            // Vérifie si le texte est vide.
            if (string.IsNullOrWhiteSpace(texte))
            {
                throw new InvalidOperationException(
                    champ + " est obligatoire.");
            }

            // Vérifie la longueur maximale.
            if (texte.Trim().Length > 255)
            {
                throw new InvalidOperationException(
                    champ + " ne doit pas dépasser 255 caractères.");
            }
        }

        // Vérifie la cohérence entre deux dates.
        public static void VerifierDates(
            DateOnly dateDebut, DateOnly? dateFin)
        {
            if (dateFin.HasValue &&
                dateFin.Value < dateDebut)
            {
                throw new InvalidOperationException(
                    "La date de fin ne peut pas être " +
                    "antérieure à la date de début.");
            }
        }

        // Vérifie la validité du salaire.
        public static void VerifierSalaire(decimal? salaire)
        {
            if (salaire.HasValue)
            {
                if (salaire.Value < 0 ||
                    salaire.Value > 9999999999.99m)
                {
                    throw new InvalidOperationException(
                        "Le salaire est invalide.");
                }
            }
        }

        // Vérifie la validité d'un identifiant.
        public static void VerifierIdentifiant(
            int identifiant, string champ)
        {
            if (identifiant <= 0)
            {
                throw new InvalidOperationException(
                    champ + " est invalide.");
            }
        }
    }
}