using GestionUtilisateurs.Models;
using GestionUtilisateurs.Services;
using GestionUtilisateurs.Views;

namespace GestionUtilisateurs.Controllers
{
    public class UserController
    {
        private readonly UserServiceImplement _userService;
        private readonly UserView _userView;
        private int nextId = 1;
        public UserController(UserServiceImplement userService)
        {
            _userService = userService;
            _userView = new UserView();
        }
        public void Run()
        {
            bool running = true;
            while (running)
            {
                _userView.ShowMenu();
                int choix = int.Parse(Console.ReadLine()!);
                switch (choix)
                {
                    case 1:
                        CreateUser();
                        break;
                    case 2:
                        ShowAllUsers();
                        break;
                    case 3:
                        FindByUsers();
                        break;
                    case 4:
                        DeleteUsers();
                        break;
                    case 5:
                        UpdateUser();
                        break;
                    case 0:
                        running = false;
                        break;
                    default:
                        _userView.ShowMessage("Le Choix est invalide, veuillez réessayer.");
                        break;
                }
            }
        }
        private void CreateUser()
        {
            User user = _userView.GetUserInput();
            user.Id = nextId++;
            _userService.CreateUser(user);
            _userView.ShowMessage("Utilisateur ajouté !");
        }
        private void ShowAllUsers()
        {
            var users = _userService.GetAllUsers();
            _userView.DisplayUsers(users);
        }
        private void FindByUsers()
        {
            int id = _userView.getUserId();
            var user = _userService.FindUserById(id);
            _userView.DisplayUser(user);
        }
        private void DeleteUsers()
        {
            int id = _userView.getUserId();
            _userService.DeleteUser(id);
            _userView.ShowMessage("Utilisateur supprimé avec succès.");
        }
        private void UpdateUser()
        {
            int id = _userView.getUserId();
            var existingUser = _userService.FindUserById(id);
            if (existingUser == null)
            {
                _userView.ShowMessage("Utilisateur introuvable.");
                return;
            }

            _userView.ShowMessage("Entrez les nouvelles informations :");

            User updatedUser = _userView.GetUserInput();
            updatedUser.Id = id;

            _userService.UpdateUser(updatedUser);

            _userView.ShowMessage("Utilisateur modifié !");
        }
    }
}