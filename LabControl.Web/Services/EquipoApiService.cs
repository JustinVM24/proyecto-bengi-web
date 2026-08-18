using LabControl.Web.Models.Categorias;
using LabControl.Web.Models.Equipos;
using LabControl.Web.Models.EstadosEquipo;
using LabControl.Web.Models.Ubicaciones;
using System.Net.Http.Json;

namespace LabControl.Web.Services
{
    public class EquipoApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<EquipoApiService> _logger;

        public EquipoApiService(IHttpClientFactory httpClientFactory, ILogger<EquipoApiService> logger)
        {
            _httpClient = httpClientFactory.CreateClient("LabControlApi");
            _logger = logger;
        }

        public async Task<List<EquipoListDto>> GetEquiposAsync()
        {
            try
            {
                var fullUrl = $"{_httpClient.BaseAddress}api/Equipos";
                _logger.LogInformation("Obteniendo equipos de: {FullUrl}", fullUrl);
                var response = await _httpClient.GetFromJsonAsync<List<EquipoListDto>>("api/Equipos");
                _logger.LogInformation("Se obtuvieron {Count} equipos", response?.Count ?? 0);
                return response ?? new List<EquipoListDto>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Error HTTP al obtener equipos. StatusCode: {StatusCode}", ex.StatusCode);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener equipos");
                throw;
            }
        }

        public async Task<bool> CreateEquipoAsync(EquipoCreateDto dto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/Equipos", dto);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear equipo");
                throw;
            }
        }

        public async Task<List<CategoriaDto>> GetCategoriasAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo categorías");
                var response = await _httpClient.GetFromJsonAsync<List<CategoriaDto>>("api/Categorias");
                return response ?? new List<CategoriaDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener categorías");
                throw;
            }
        }

        public async Task<List<UbicacionDto>> GetUbicacionesAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo ubicaciones");
                var response = await _httpClient.GetFromJsonAsync<List<UbicacionDto>>("api/Ubicaciones");
                return response ?? new List<UbicacionDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener ubicaciones");
                throw;
            }
        }

        public async Task<List<EstadoEquipoDto>> GetEstadosEquipoAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo estados de equipo");
                var response = await _httpClient.GetFromJsonAsync<List<EstadoEquipoDto>>("api/EstadosEquipo");
                return response ?? new List<EstadoEquipoDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estados de equipo");
                throw;
            }
        }
    }
}