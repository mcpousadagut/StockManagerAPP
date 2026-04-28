using StockManagerAPP.Models;
using System.IdentityModel.Tokens.Jwt;

namespace StockManagerAPP.Services
{
    public class AuthService
    {
        private readonly ApiService _apiService = new ApiService();

        public async Task<string> Login(string nombre, string contraseña)
        {
            var loginRequest = new LoginRequest
            {
                Nombre = nombre,
                Contraseña = contraseña
            };

            var result = await _apiService.LoginAsync(loginRequest);

            return result?.token; // Devuelve token o null si falla

        }

        public int ObtenerIdUsuarioDesdeToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var idClaim = jwt.Claims.FirstOrDefault(c => c.Type == "idUsuario");

            return int.Parse(idClaim.Value);
        }
    }
}
