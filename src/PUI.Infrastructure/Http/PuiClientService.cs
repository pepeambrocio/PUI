using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PUI.Application.DTOs.Requests;
using PUI.Application.Interfaces;

namespace PUI.Infrastructure.Http;

/// <summary>
/// Cliente HTTP que consume los endpoints expuestos por la PUI.
/// Sección 7 del manual técnico.
/// </summary>
public class PuiClientService(
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    ILogger<PuiClientService> logger) : IPuiClientService
{
    private static readonly SemaphoreSlim _tokenLock = new(1, 1);
    private static string? _tokenCache;
    private static DateTime _tokenExpiracion = DateTime.MinValue;

    private readonly string _institucionId = configuration["PUI:InstitucionId"]
        ?? throw new InvalidOperationException("PUI:InstitucionId no configurado.");
    private readonly string _clave = configuration["PUI:Clave"]
        ?? throw new InvalidOperationException("PUI:Clave no configurado.");

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    public async Task<string> ObtenerTokenAsync(CancellationToken ct = default)
    {
        await _tokenLock.WaitAsync(ct);
        try
        {
            // Renovar si está al 80% de expiración (recomendación del manual)
            if (_tokenCache is not null && DateTime.UtcNow < _tokenExpiracion)
                return _tokenCache;

            var client = httpClientFactory.CreateClient("PUI");
            var payload = JsonSerializer.Serialize(new
            {
                institucion_id = _institucionId,
                clave = _clave
            });

            var response = await client.PostAsync("/login",
                new StringContent(payload, Encoding.UTF8, "application/json"), ct);

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            var token = doc.RootElement.GetProperty("token").GetString()
                ?? throw new InvalidOperationException("Token no recibido de la PUI.");

            _tokenCache = token;
            // Vigencia 1 hora; renovamos al 80% = 48 minutos
            _tokenExpiracion = DateTime.UtcNow.AddMinutes(48);

            logger.LogInformation("Token PUI renovado exitosamente.");
            return _tokenCache;
        }
        finally
        {
            _tokenLock.Release();
        }
    }

    public async Task<int> NotificarCoincidenciaAsync(NotificarCoincidenciaRequest request, CancellationToken ct = default)
    {
        var token = await ObtenerTokenAsync(ct);
        var client = httpClientFactory.CreateClient("PUI");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var payload = JsonSerializer.Serialize(request, _jsonOptions);
        var response = await client.PostAsync("/notificar-coincidencia",
            new StringContent(payload, Encoding.UTF8, "application/json"), ct);

        var codigo = (int)response.StatusCode;
        logger.LogInformation("notificar-coincidencia respondió {Codigo} para id={Id}", codigo, request.Id);
        return codigo;
    }

    public async Task<int> BusquedaFinalizadaAsync(string id, string institucionId, CancellationToken ct = default)
    {
        var token = await ObtenerTokenAsync(ct);
        var client = httpClientFactory.CreateClient("PUI");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var payload = JsonSerializer.Serialize(new { id, institucion_id = institucionId });
        var response = await client.PostAsync("/busqueda-finalizada",
            new StringContent(payload, Encoding.UTF8, "application/json"), ct);

        var codigo = (int)response.StatusCode;
        logger.LogInformation("busqueda-finalizada respondió {Codigo} para id={Id}", codigo, id);
        return codigo;
    }

    public async Task<string> ObtenerReportesAsync(CancellationToken ct = default)
    {
        var token = await ObtenerTokenAsync(ct);
        var client = httpClientFactory.CreateClient("PUI");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("/reportes", ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(ct);
    }
}
