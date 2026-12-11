using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace CentroSalud.UI.Utilities;

public static class Archivos
{
    // GUARDAR: según la extensión escribe JSON, CSV o texto plano
    public static void Guardar(string ruta, List<Dictionary<string, string>> registros)
    {
        string extension = Path.GetExtension(ruta).ToLower();

        if (extension == ".json")
        {
            var opciones = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping   // para que se vean las tildes
            };
            File.WriteAllText(ruta, JsonSerializer.Serialize(registros, opciones), Encoding.UTF8);
        }
        else if (extension == ".csv")
        {
            var lineas = new List<string>();
            if (registros.Count > 0)
            {
                lineas.Add(string.Join(";", registros[0].Keys));                       // cabecera
                foreach (var registro in registros)
                    lineas.Add(string.Join(";", registro.Values.Select(Escapar)));     // una línea por registro
            }
            File.WriteAllLines(ruta, lineas, Encoding.UTF8);
        }
        else
        {
            var lineas = new List<string>();
            foreach (var registro in registros)
            {
                foreach (var par in registro)
                    lineas.Add(par.Key + ": " + par.Value);
                lineas.Add("----------");
            }
            File.WriteAllLines(ruta, lineas, Encoding.UTF8);
        }
    }

    // CARGAR: lee un archivo JSON, CSV o TXT y lo devuelve como lista de registros
    public static List<Dictionary<string, string>> Cargar(string ruta)
    {
        string extension = Path.GetExtension(ruta).ToLower();

        if (extension == ".json")
        {
            string texto = File.ReadAllText(ruta, Encoding.UTF8);
            return JsonSerializer.Deserialize<List<Dictionary<string, string>>>(texto)
                   ?? new List<Dictionary<string, string>>();
        }

        if (extension == ".csv")
        {
            var resultado = new List<Dictionary<string, string>>();
            string[] lineas = File.ReadAllLines(ruta, Encoding.UTF8);
            if (lineas.Length < 2) return resultado;

            string[] cabeceras = Dividir(lineas[0]);
            for (int i = 1; i < lineas.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lineas[i])) continue;

                string[] valores = Dividir(lineas[i]);
                var registro = new Dictionary<string, string>();
                for (int c = 0; c < cabeceras.Length; c++)
                    registro[cabeceras[c]] = c < valores.Length ? valores[c] : "";
                resultado.Add(registro);
            }
            return resultado;
        }

        if (extension == ".txt")
        {
            var resultado = new List<Dictionary<string, string>>();
            var actual = new Dictionary<string, string>();

            foreach (string linea in File.ReadAllLines(ruta, Encoding.UTF8))
            {
                if (linea.StartsWith("----------"))
                {
                    if (actual.Count > 0)
                    {
                        resultado.Add(actual);
                        actual = new Dictionary<string, string>();
                    }
                    continue;
                }

                int separador = linea.IndexOf(':');
                if (separador > 0)
                    actual[linea.Substring(0, separador).Trim()] = linea.Substring(separador + 1).Trim();
            }

            if (actual.Count > 0) resultado.Add(actual);
            return resultado;
        }

        throw new NotSupportedException("Solo se pueden cargar archivos .json, .csv o .txt.");
    }

    // Si un valor trae ; o comillas, se encierra entre comillas
    private static string Escapar(string valor)
    {
        if (valor.Contains(';') || valor.Contains('"') || valor.Contains('\n'))
            return "\"" + valor.Replace("\"", "\"\"") + "\"";
        return valor;
    }

    // Separa una línea CSV por ; respetando las comillas
    private static string[] Dividir(string linea)
    {
        var campos = new List<string>();
        var actual = new StringBuilder();
        bool entreComillas = false;

        for (int i = 0; i < linea.Length; i++)
        {
            char c = linea[i];
            if (c == '"')
            {
                if (entreComillas && i + 1 < linea.Length && linea[i + 1] == '"')
                {
                    actual.Append('"');
                    i++;
                }
                else
                {
                    entreComillas = !entreComillas;
                }
            }
            else if (c == ';' && !entreComillas)
            {
                campos.Add(actual.ToString());
                actual.Clear();
            }
            else
            {
                actual.Append(c);
            }
        }

        campos.Add(actual.ToString());
        return campos.ToArray();
    }
}