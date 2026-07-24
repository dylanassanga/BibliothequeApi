using BibliothequeApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BibliothequeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LivresController : ControllerBase
    {
        private readonly BibliothequeContext _context;

        // Le contexte est injecté automatiquement par ASP.NET Core
        public LivresController(BibliothequeContext context)
        {
            _context = context;
        }

        // GET api/livres
        [HttpGet]
        public IActionResult GetTousLesLivres()
        {
            return Ok(_context.Livres.ToList());
        }

        // GET api/livres/1
        [HttpGet("{id}")]
        public IActionResult GetLivreParId(int id)
        {
            Livre? livre = _context.Livres.FirstOrDefault(l => l.Id == id);

            if (livre == null)
                return NotFound($"Aucun livre trouvé avec l'Id {id}");

            return Ok(livre);
        }

        // POST api/livres
        [HttpPost]
        public IActionResult AjouterLivre(Livre nouveauLivre)
        {
            _context.Livres.Add(nouveauLivre);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetLivreParId), new { id = nouveauLivre.Id }, nouveauLivre);
        }

        // PUT api/livres/1
        [HttpPut("{id}")]
        public IActionResult ModifierLivre(int id, Livre livreModifie)
        {
            Livre? livre = _context.Livres.FirstOrDefault(l => l.Id == id);

            if (livre == null)
                return NotFound($"Aucun livre trouvé avec l'Id {id}");

            livre.Titre = livreModifie.Titre;
            livre.Auteur = livreModifie.Auteur;
            livre.AnneePublication = livreModifie.AnneePublication;
            livre.EstDisponible = livreModifie.EstDisponible;

            _context.SaveChanges();
            return Ok(livre);
        }

        // DELETE api/livres/1
        [HttpDelete("{id}")]
        public IActionResult SupprimerLivre(int id)
        {
            Livre? livre = _context.Livres.FirstOrDefault(l => l.Id == id);

            if (livre == null)
                return NotFound($"Aucun livre trouvé avec l'Id {id}");

            _context.Livres.Remove(livre);
            _context.SaveChanges();
            return NoContent();
        }
    }
}