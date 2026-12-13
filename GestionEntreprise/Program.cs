
/*
 * ================================================
 * TRAVAIL PRATIQUE 2 - GESTION ENTREPRISE
 * ================================================
 *
 * Cours : Exploitation de base de données
 * Session : Automne 2026
 *
 * JUSTIFICATION DU CHOIX DES MÉTHODES ASYNCHRONES
 *
 * J'ai choisi d'utiliser les méthodes asynchrones
 * plutôt que le multithreading, car mon application
 * effectue principalement des opérations de lecture
 * et d'écriture dans une base de données PostgreSQL.
 *
 * Certaines tables contiennent un grand nombre
 * d'enregistrements. Les opérations de chargement,
 * de vérification et d'enregistrement peuvent donc
 * prendre du temps.
 *
 * L'utilisation de async et await permet de ne pas
 * bloquer l'interface graphique pendant l'attente
 * des résultats provenant de la base de données.
 *
 * Entity Framework Core fournit directement des
 * méthodes asynchrones telles que :
 *
 * - ToListAsync()
 * - CountAsync()
 * - AnyAsync()
 * - FindAsync()
 * - SaveChangesAsync()
 *
 * Cette approche simplifie la gestion des opérations
 * et évite la création et la gestion manuelle
 * de plusieurs threads.
 *
 * Le multithreading n'a pas été retenu, car les
 * opérations principales concernent les entrées
 * et sorties de données plutôt que des calculs
 * complexes nécessitant une exécution parallèle.
 *
 * ================================================
 */
namespace GestionEntreprise
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}