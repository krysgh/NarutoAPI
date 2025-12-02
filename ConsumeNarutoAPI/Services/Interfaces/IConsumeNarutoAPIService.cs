using NarutoAPI.Models.Dtos;
using NarutoModels.Dtos;

namespace ConsumeNarutoAPI.Services.Interfaces
{
    public interface IConsumeNarutoAPIService
    {
        Task<TeamDTO> GetTeamByIdAsync(int id);

        Task<VillageDTO> GetVillageByIdAsync(int id);

        Task<ClanDTO> GetClanByIdAsync(int id);
    }
}
