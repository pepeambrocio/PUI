namespace PUI.Application.Services;

/// <summary>
/// Mapea el código de dos letras (posiciones 12-13 de la CURP)
/// al valor que debe enviarse en lugar_nacimiento. Anexo 5 del manual.
/// </summary>
public static class LugarNacimientoMapper
{
    private static readonly Dictionary<string, string> _mapa = new(StringComparer.OrdinalIgnoreCase)
    {
        ["AS"] = "AGUASCALIENTES",
        ["BC"] = "BAJA CALIFORNIA",
        ["BS"] = "BAJA CALIFORNIA SUR",
        ["CC"] = "CAMPECHE",
        ["CS"] = "CHIAPAS",
        ["CH"] = "CHIHUAHUA",
        ["DF"] = "CDMX",
        ["CL"] = "COAHUILA",
        ["CM"] = "COLIMA",
        ["DG"] = "DURANGO",
        ["GT"] = "GUANAJUATO",
        ["GR"] = "GUERRERO",
        ["HG"] = "HIDALGO",
        ["JC"] = "JALISCO",
        ["MC"] = "MÉXICO",
        ["MN"] = "MICHOACÁN",
        ["MS"] = "MORELOS",
        ["NT"] = "NAYARIT",
        ["NL"] = "NUEVO LEÓN",
        ["OC"] = "OAXACA",
        ["PL"] = "PUEBLA",
        ["QO"] = "QUERÉTARO",
        ["QR"] = "QUINTANA ROO",
        ["SP"] = "SAN LUIS POTOSÍ",
        ["SL"] = "SINALOA",
        ["SR"] = "SONORA",
        ["TC"] = "TABASCO",
        ["TS"] = "TAMAULIPAS",
        ["TL"] = "TLAXCALA",
        ["VZ"] = "VERACRUZ",
        ["YN"] = "YUCATÁN",
        ["ZS"] = "ZACATECAS",
        ["NE"] = "FORÁNEO",
        ["XX"] = "DESCONOCIDO"
    };

    /// <summary>
    /// Extrae el código de entidad de la CURP (posiciones 11-12, índice base 0)
    /// y retorna el valor del Anexo 5.
    /// </summary>
    public static string ObtenerDesdeCurp(string curp)
    {
        if (string.IsNullOrWhiteSpace(curp) || curp.Length < 13)
            return "DESCONOCIDO";

        var codigo = curp.Substring(11, 2).ToUpperInvariant();
        return _mapa.TryGetValue(codigo, out var estado) ? estado : "DESCONOCIDO";
    }

    public static string ObtenerDesdeCodigo(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            return "DESCONOCIDO";

        return _mapa.TryGetValue(codigo.ToUpperInvariant(), out var estado) ? estado : "DESCONOCIDO";
    }
}
