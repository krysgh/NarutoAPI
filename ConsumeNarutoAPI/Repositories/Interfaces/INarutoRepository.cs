using NarutoAPI.Models.Dtos;
using NarutoModels.Dtos;

namespace NarutoAPI.Repositories.Interfaces
{
    public interface INarutoRepository
    {

        Task CreateTeamAsync(TeamDTO team);

        Task CreateVillageAsync(VillageDTO village);

        Task CreateClanAsync(ClanDTO clan);

    }
}
