using System;
using System.Security.Cryptography;

namespace Model.Domain.Helpers
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16; // 128 bits
        private const int KeySize = 32;  // 256 bits
        private const int Iterations = 350000; // Número de iteraciones recomendado por OWASP
        private static readonly HashAlgorithmName HashAlgorithm = HashAlgorithmName.SHA512;

        /// <summary>
        /// Crea un hash seguro con un Salt aleatorio a partir de una contraseña en texto plano.
        /// </summary>
        public static string HashPassword(string password)
        {
            // 1. Generar un Salt criptográficamente seguro y aleatorio
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            // 2. Generar el Hash utilizando PBKDF2 con SHA512
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithm,
                KeySize
            );

            // 3. Combinar Salt y Hash en un solo arreglo de bytes para guardarlo en la Base de Datos
            byte[] result = new byte[SaltSize + KeySize];
            Array.Copy(salt, 0, result, 0, SaltSize);
            Array.Copy(hash, 0, result, SaltSize, KeySize);

            // 4. Convertir a Base64 para guardarlo como un string común en SQL
            return Convert.ToBase64String(result);
        }

        /// <summary>
        /// Verifica si la contraseña ingresada coincide con el hash almacenado en la Base de Datos.
        /// </summary>
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            try
            {
                // 1. Decodificar el string de la BD a bytes
                byte[] decodedHashedPassword = Convert.FromBase64String(hashedPassword);

                // 2. Extraer el Salt original (primeros 16 bytes)
                byte[] salt = new byte[SaltSize];
                Array.Copy(decodedHashedPassword, 0, salt, 0, SaltSize);

                // 3. Extraer el Hash original (los siguientes 32 bytes)
                byte[] originalHash = new byte[KeySize];
                Array.Copy(decodedHashedPassword, SaltSize, originalHash, 0, KeySize);

                // 4. Generar el hash de la contraseña ingresada usando el MISMO Salt e iteraciones
                byte[] testHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    Iterations,
                    HashAlgorithm,
                    KeySize
                );

                // 5. Comparación en tiempo constante (evita ataques de temporización)
                return CryptographicOperations.FixedTimeEquals(originalHash, testHash);
            }
            catch
            {
                return false;
            }
        }
    }
}