//using BibliothequeApi.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.IdentityModel.Tokens;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;

//namespace BibliothequeApi.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AuthController : ControllerBase
//    {
//        private readonly BibliothequeContext _context;
//        private readonly IConfiguration _configuration;

//        public AuthController(BibliothequeContext context, IConfiguration configuration)
//        {
//            _context = context;
//            _configuration = configuration;
//        }

//        // POST api/auth/register
//        [HttpPost("register")]
//        public IActionResult Register(RegisterDto dto)
//        {
//            // Vérifier si l'utilisateur existe déjà
//            if (_context.Utilisateurs.Any(u => u.NomUtilisateur == dto.NomUtilisateur))
//                return BadRequest("Cet utilisateur existe déjà.");

//            // Créer l'utilisateur avec mot de passe hashé
//            var utilisateur = new Utilisateur
//            {
//                NomUtilisateur = dto.NomUtilisateur,
//                MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(dto.MotDePasse)
//            };

//            _context.Utilisateurs.Add(utilisateur);
//            _context.SaveChanges();

//            return Ok("Compte créé avec succès !");
//        }

//        // POST api/auth/login
//        [HttpPost("login")]
//        public IActionResult Login(RegisterDto dto)
//        {
//            // Chercher l'utilisateur
//            var utilisateur = _context.Utilisateurs
//                .FirstOrDefault(u => u.NomUtilisateur == dto.NomUtilisateur);

//            // Vérifier mot de passe
//            if (utilisateur == null || !BCrypt.Net.BCrypt.Verify(dto.MotDePasse, utilisateur.MotDePasseHash))
//                return Unauthorized("Nom d'utilisateur ou mot de passe incorrect.");

//            // Générer le token JWT
//            var token = GenererToken(utilisateur);

//            return Ok(new { token });
//        }

//        private string GenererToken(Utilisateur utilisateur)
//        {
//            var key = new SymmetricSecurityKey(
//                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
//            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//            var claims = new[]
//            {
//                new Claim(ClaimTypes.Name, utilisateur.NomUtilisateur),
//                new Claim(ClaimTypes.NameIdentifier, utilisateur.Id.ToString())
//            };

//            var token = new JwtSecurityToken(
//                issuer: _configuration["Jwt:Issuer"],
//                audience: _configuration["Jwt:Audience"],
//                claims: claims,
//                expires: DateTime.Now.AddHours(1),
//                signingCredentials: credentials
//            );

//            return new JwtSecurityTokenHandler().WriteToken(token);
//        }
//    }
//}