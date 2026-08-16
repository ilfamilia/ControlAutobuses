using System;
using System.Security.Cryptography;

namespace ControlAutobuses.LogicaNegocio.Seguridad
{
    public static class ContrasenaHash
    {
        private const string Algoritmo = "PBKDF2-SHA256";
        private const int Iteraciones = 100000;
        private const int TamanoSalt = 16;
        private const int TamanoHash = 32;

        public static string Generar(string contrasena)
        {
            if (string.IsNullOrWhiteSpace(contrasena))
            {
                throw new ArgumentException(
                    "La contraseña no puede estar vacía.",
                    nameof(contrasena));
            }

            byte[] salt = new byte[TamanoSalt];

            using (RandomNumberGenerator generador =
                RandomNumberGenerator.Create())
            {
                generador.GetBytes(salt);
            }

            byte[] hash;

            using (Rfc2898DeriveBytes pbkdf2 =
                new Rfc2898DeriveBytes(
                    contrasena,
                    salt,
                    Iteraciones,
                    HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(TamanoHash);
            }

            return string.Format(
                "{0}${1}${2}${3}",
                Algoritmo,
                Iteraciones,
                Convert.ToBase64String(salt),
                Convert.ToBase64String(hash));
        }

        public static bool Verificar(
            string contrasena,
            string hashAlmacenado)
        {
            if (string.IsNullOrEmpty(contrasena) ||
                string.IsNullOrWhiteSpace(hashAlmacenado))
            {
                return false;
            }

            try
            {
                string[] partes = hashAlmacenado.Split('$');

                if (partes.Length != 4)
                {
                    return false;
                }

                if (!string.Equals(
                    partes[0],
                    Algoritmo,
                    StringComparison.Ordinal))
                {
                    return false;
                }

                int iteraciones;

                if (!int.TryParse(partes[1], out iteraciones) ||
                    iteraciones <= 0)
                {
                    return false;
                }

                byte[] salt = Convert.FromBase64String(partes[2]);
                byte[] hashEsperado =
                    Convert.FromBase64String(partes[3]);

                if (salt.Length == 0 ||
                    hashEsperado.Length == 0)
                {
                    return false;
                }

                byte[] hashCalculado;

                using (Rfc2898DeriveBytes pbkdf2 =
                    new Rfc2898DeriveBytes(
                        contrasena,
                        salt,
                        iteraciones,
                        HashAlgorithmName.SHA256))
                {
                    hashCalculado =
                        pbkdf2.GetBytes(hashEsperado.Length);
                }

                return CompararTiempoConstante(
                    hashCalculado,
                    hashEsperado);
            }
            catch (FormatException)
            {
                return false;
            }
            catch (CryptographicException)
            {
                return false;
            }
        }

        private static bool CompararTiempoConstante(
            byte[] primero,
            byte[] segundo)
        {
            if (primero == null ||
                segundo == null ||
                primero.Length != segundo.Length)
            {
                return false;
            }

            int diferencia = 0;

            for (int i = 0; i < primero.Length; i++)
            {
                diferencia |= primero[i] ^ segundo[i];
            }

            return diferencia == 0;
        }
    }
}