using GestionUtilisateurs.Controllers;
using GestionUtilisateurs.Repositories;
using GestionUtilisateurs.Services;

namespace GestionUtilisateurs
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Initialisation des dépendances
            UserRepositoryImplement repository = new UserRepositoryImplement();
            UserServiceImplement service = new UserServiceImplement(repository);
            UserController controller = new UserController(service);
            // Lancement de l'application
            controller.Run();
        }
    }
}