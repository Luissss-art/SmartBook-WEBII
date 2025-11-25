using BCrypt.Net;

namespace SmartBook.Application.Seguridad
{
    public static class HashHelper
    {
        
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool VerificarPassword(string passwordPlano, string passwordHash)
        {
            return BCrypt.Net.BCrypt.Verify(passwordPlano, passwordHash);
        }
    }
}
