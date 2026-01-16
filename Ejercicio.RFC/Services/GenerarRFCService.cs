using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Ejercicio.RFC.Services
{
    public class GenerarRFCService
    {
        // Lista de palabras inconvenientes según el Anexo IV del SAT
        private static readonly HashSet<string> PalabrasInconvenientes = new HashSet<string>
    {
        "BUEI", "BUEY", "CACA", "CACO", "CAGA", "CAGO", "CAKA", "CAKO",
        "COGE", "COGI", "COJA", "COJE", "COJI", "COJO", "COLA", "CULO",
        "FALO", "FETO", "GETA", "GUEI", "GUEY", "JETA", "JOTO", "KACA",
        "KACO", "KAGA", "KAGO", "KAKA", "KAKO", "KOGE", "KOGI", "KOJA",
        "KOJE", "KOJI", "KOJO", "KOLA", "KULO", "LILO", "LOCA", "LOCO",
        "LOKA", "LOKO", "MAME", "MAMO", "MEAR", "MEAS", "MEON", "MIAR",
        "MION", "MOCO", "MOKO", "MULA", "MULO", "NACA", "NACO", "PEDA",
        "PEDO", "PENE", "PIPI", "PITO", "POPO", "PUTA", "PUTO", "QULO",
        "RATA", "ROBA", "ROBE", "ROBO", "RUIN", "SENO", "TETA", "VACA",
        "VAGA", "VAGO", "VAKA", "VUEI", "VUEY", "WUEI", "WUEY"
    };

        // Palabras que se deben ignorar en apellidos y nombres
        private static readonly string[] ParticulasAIgnorar = {
        "DE ", "LA ", "LAS ", "MC ", "VON ", "DEL ", "LOS ", "Y ", "MAC ", "VAN "
    };

        public string GenerarRfc(string nombre, string apPaterno, string apMaterno, DateTime fechaNacimiento)
        {
            // 1. Limpieza básica
            nombre = LimpiarCadena(nombre);
            apPaterno = LimpiarCadena(apPaterno);
            apMaterno = LimpiarCadena(apMaterno);

            // 2. Manejo de nombres compuestos (ignorar Jose/Maria si no son únicos)
            nombre = FiltrarNombrePila(nombre);

            // 3. Cálculo de las 4 letras iniciales
            string letras = CalcularLetras(nombre, apPaterno, apMaterno);

            // 4. Cálculo de la fecha (AAMMDD)
            string fecha = fechaNacimiento.ToString("yyMMdd");

            // 5. Generar Homoclave (Simulada para este ejemplo)
            // Nota: La homoclave real requiere un algoritmo matemático complejo basado en valores numéricos de los caracteres.
            string homoclave = GenerarHomoclaveAleatoria();

            return (letras + fecha + homoclave).ToUpper();
        }

        private static string CalcularLetras(string nombre, string apPaterno, string apMaterno)
        {
            char l1, l2, l3, l4;

            // Regla 1: Primera letra del apellido paterno
            l1 = apPaterno.Length > 0 ? apPaterno[0] : 'X';

            // Regla 2: Primera vocal INTERNA del apellido paterno
            l2 = ObtenerPrimeraVocalInterna(apPaterno);

            // Regla 3: Primera letra del apellido materno (X si no existe)
            l3 = string.IsNullOrWhiteSpace(apMaterno) ? 'X' : apMaterno[0];

            // Regla 4: Primera letra del nombre
            l4 = nombre.Length > 0 ? nombre[0] : 'X';

            // Construir iniciales
            string rfcParcial = $"{l1}{l2}{l3}{l4}";

            // Regla 5: Verificar palabras inconvenientes
            if (PalabrasInconvenientes.Contains(rfcParcial))
            {
                // Se reemplaza la última letra por X
                rfcParcial = rfcParcial.Substring(0, 3) + "X";
            }

            return rfcParcial;
        }

        private static char ObtenerPrimeraVocalInterna(string palabra)
        {
            if (palabra.Length <= 1) return 'X'; // Si es muy corto

            // Empezamos desde el índice 1 para ignorar la primera letra
            string vocales = "AEIOU";
            for (int i = 1; i < palabra.Length; i++)
            {
                if (vocales.Contains(palabra[i]))
                {
                    return palabra[i];
                }
            }
            return 'X'; // Fallback si no hay vocales internas
        }

        private static string FiltrarNombrePila(string nombre)
        {
            var partes = nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (partes.Length > 1)
            {
                // Si el primer nombre es José o María, usamos el segundo
                if (partes[0] == "JOSE" || partes[0] == "MARIA" || partes[0] == "MA." || partes[0] == "MA")
                {
                    return partes[1];
                }
            }
            return partes[0];
        }

        private static string LimpiarCadena(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";

            string limpio = texto.ToUpper().Trim();

            // Eliminar acentos
            limpio = QuitarAcentos(limpio);

            // Reemplazar Ñ por X (Regla estándar para sistemas legacy, aunque SAT a veces usa & o X)
            limpio = limpio.Replace("Ñ", "X");

            // Eliminar partículas (DE, LA, etc)
            foreach (var particula in ParticulasAIgnorar)
            {
                if (limpio.StartsWith(particula))
                {
                    limpio = limpio.Substring(particula.Length);
                }
            }

            // Eliminar caracteres especiales (mantener solo letras)
            limpio = Regex.Replace(limpio, "[^A-Z]", "");

            return limpio;
        }

        private static string QuitarAcentos(string texto)
        {
            string consignos = "ÁÉÍÓÚÜ";
            string sinsignos = "AEIOUU";
            for (int i = 0; i < consignos.Length; i++)
            {
                texto = texto.Replace(consignos[i], sinsignos[i]);
            }
            return texto;
        }

        private static string GenerarHomoclaveAleatoria()
        {
            // Esto es un placeholder. La homoclave real se calcula algorítmicamente.
            Random rnd = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, 3)
                .Select(s => s[rnd.Next(s.Length)]).ToArray());
        }
    }
}
