using ConsumeNarutoAPI.Services.Interfaces;
using NarutoAPI.Models.Dtos;
using NarutoAPI.Repositories.Interfaces;
using NarutoModels.Dtos;
using System.Text.Json;

namespace ConsumeNarutoAPI.Services
{
    public class ConsumeNarutoAPIService : IConsumeNarutoAPIService
    {

        private readonly HttpClient _httpClient;
        private readonly INarutoRepository _narutoRepository;
        public ConsumeNarutoAPIService(HttpClient httpClient,INarutoRepository narutoRepository)
        {
            _httpClient = httpClient;
            _narutoRepository = narutoRepository;
        }

        public async Task<TeamDTO> GetTeamByIdAsync(int id)
        {
            var team = await _httpClient.GetAsync("teams/" + id.ToString());

            if (team.Content is null)
                return null;

            var teamjson = await team.Content.ReadAsStringAsync();

            TeamDTO obj = JsonSerializer.Deserialize<TeamDTO>(teamjson);

            await _narutoRepository.CreateTeamAsync(obj);

            return obj;
        }

        public async Task<VillageDTO> GetVillageByIdAsync(int id)
        {
            var village = await _httpClient.GetAsync("villages/" + id.ToString());

            if (village.Content is null)
                return null;

            var villagejson = await village.Content.ReadAsStringAsync();

            VillageDTO obj = JsonSerializer.Deserialize<VillageDTO>(villagejson);

            await _narutoRepository.CreateVillageAsync(obj);

            return obj;
        }

        public async Task<ClanDTO> GetClanByIdAsync(int id)
        {
            var clan = await _httpClient.GetAsync("clans/" + id.ToString());

            if (clan.Content is null)
                return null;

            var clanjson = await clan.Content.ReadAsStringAsync();

            ClanDTO obj = JsonSerializer.Deserialize<ClanDTO>(clanjson);

            await _narutoRepository.CreateClanAsync(obj);

            return obj;
        }
    }
}
