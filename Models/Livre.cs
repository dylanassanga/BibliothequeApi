namespace BibliothequeApi.Models
{
    public class Livre
    {
        public int Id { get; set; }
        public string Titre { get; set; }
        public string Auteur { get; set; }
        public int AnneePublication { get; set; }
        public bool EstDisponible { get; set; }

        public Livre() { }
        public Livre(int id, string titre, string auteur, int annee)
        {
            Id = id;
            Titre = titre;
            Auteur = auteur;
            AnneePublication = annee;
            EstDisponible = true;
        }
    }
}