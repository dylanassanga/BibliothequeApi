namespace BibliothequeApi.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public string NomUtilisateur { get; set; } = string.Empty;
        public string MotDePasseHash { get; set; } = string.Empty;
    }
}