using Microsoft.AspNetCore.Mvc;
using NarutoAPI.Models.Dtos;
using NarutoModels.Dtos;
namespace ConsumeNarutoAPI.Controllers.Interfaces
{
    public interface IConsumeNarutoAPIController
    {
        Task<ActionResult<TeamDTO>> GetTeamByIdAsync(int id);

        Task<ActionResult<VillageDTO>> GetVillageByIdAsync(int id);

        Task<ActionResult<ClanDTO>> GetClanByIdAsync(int id);
    }
}
