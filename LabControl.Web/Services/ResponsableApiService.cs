using LabControl.Web.Models.Responsable;

namespace LabControl.Web.Services
{
    public class ResponsableApiService
    {
        private readonly HttpClient _httpClient;

        public ResponsableApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("LabControlApi");
        }

        public async Task<List<ResponsableListDto>> GetResponsablesAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<List<ResponsableListDto>>("api/Responsables");
            return response ?? new List<ResponsableListDto>();
        }

        public async Task<bool> CreateResponsableAsync(ResponsableCreateDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Responsables", dto);
            return response.IsSuccessStatusCode;
        }
    }
}
