using System;
using System.Security.Cryptography;

namespace ControlAutobuses.LogicaNegocio.Seguridad
{
    public static class ContrasenaTemporal
    {
        private const int Longitud = 16;

        private const string Mayusculas =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        private const string Minusculas =
            "abcdefghijklmnopqrstuvwxyz";

        private const string Numeros =
            "0123456789";

        private const string Simbolos =
            "!@#$%*-_=+?";

        private const string CaracteresPermitidos =
            Mayusculas + Minusculas + Numeros + Simbolos;

        public static string Generar()
        {
            char[] caracteres = new char[Longitud];

            using (RandomNumberGenerator generador =
                RandomNumberGenerator.Create())
            {
                caracteres[0] =
                    ObtenerCaracter(Mayusculas, generador);

                caracteres[1] =
                    ObtenerCaracter(Minusculas, generador);

                caracteres[2] =
                    ObtenerCaracter(Numeros, generador);

                caracteres[3] =
                    ObtenerCaracter(Simbolos, generador);

                for (int i = 4; i < caracteres.Length; i++)
                {
                    caracteres[i] =
                        ObtenerCaracter(
                            CaracteresPermitidos,
                            generador);
                }

                Mezclar(caracteres, generador);
            }

            return new string(caracteres);
        }

        private static char ObtenerCaracter(
            string conjunto,
            RandomNumberGenerator generador)
        {
            int indice =
                ObtenerIndiceSeguro(
                    conjunto.Length,
                    generador);

            return conjunto[indice];
        }

        private static void Mezclar(
            char[] caracteres,
            RandomNumberGenerator generador)
        {
            for (int i = caracteres.Length - 1; i > 0; i--)
            {
                int indice =
                    ObtenerIndiceSeguro(
                        i + 1,
                        generador);

                char temporal = caracteres[i];
                caracteres[i] = caracteres[indice];
                caracteres[indice] = temporal;
            }
        }

        private static int ObtenerIndiceSeguro(
            int maximoExclusivo,
            RandomNumberGenerator generador)
        {
            if (maximoExclusivo <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maximoExclusivo));
            }

            byte[] bytes = new byte[4];

            ulong rango =
                (ulong)uint.MaxValue + 1UL;

            ulong limite =
                rango -
                (rango % (ulong)maximoExclusivo);

            uint valor;

            do
            {
                generador.GetBytes(bytes);
                valor = BitConverter.ToUInt32(bytes, 0);
            }
            while ((ulong)valor >= limite);

            return (int)(
                valor % (uint)maximoExclusivo);
        }
    }
}