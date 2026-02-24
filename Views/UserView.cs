using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionUtilisateurs.Models;

namespace GestionUtilisateurs.Views
{
    internal class UserView
    {
        public void ShowMenu()
        {
            Console.WriteLine("Devoir présenté par FOSSI KOM Marie Paule");
            Console.WriteLine("=== Gestion des Utilisateurs ===");
            Console.WriteLine("1. Créer un utilisateur");
            Console.WriteLine("2. Afficher tous les utilisateurs");
            Console.WriteLine("3. Rechercher un utilisateur par ID");
            Console.WriteLine("4. Supprimer un utilisateur");
            Console.WriteLine("5. Mettre à jour un utilisateur");
            Console.WriteLine("0. Quitter");
            Console.Write("Veuillez choisir une option: ");
        }
        public User GetUserInput()
        {
            User user = new User();
            Console.Write("le nom: ");
            user.FirstName = Console.ReadLine() ?? "";
            Console.Write("le prénom: ");
            user.LastName = Console.ReadLine() ?? "";
            Console.Write("l'email: ");
            user.Email = Console.ReadLine() ?? "";
            return user;
            

        }
        public void DisplayUsers(List<Models.User> users)
        {
            if (users.Count == 0)
            {
                Console.WriteLine("Aucun utilisateur trouvé.");
                return;
            }
            foreach (var user in users)
            {
                Console.WriteLine(user);
            }
        }
        public int getUserId()
        {
            Console.Write("Entrez l'ID de l'utilisateur: ");
            return int.Parse(Console.ReadLine()!);
        }
        public void DisplayUser(User? user)
        {
            if (user == null)
            {
                Console.WriteLine("Utilisateur non trouvé.");
                return;
            }
            Console.WriteLine(user);
        }
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }
    }
}
