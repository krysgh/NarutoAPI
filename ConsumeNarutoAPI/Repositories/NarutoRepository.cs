using Dapper;
using NarutoAPI.Database;
using NarutoAPI.Models.Dtos;
using NarutoAPI.Repositories.Interfaces;
using NarutoModels.Dtos;


namespace NarutoAPI.Repositories
{
    public class NarutoRepository : INarutoRepository
    {
        #region ConnectionDependencyInjection
        private readonly DbConnection _connection;

        public NarutoRepository(DbConnection connection)
        {
            _connection = connection;
        }
        #endregion

        public async Task CreateTeamAsync(TeamDTO team)
        {
            using (var con = _connection.GetConnection())
            {
                var insertTEAM = @"INSERT INTO Teams(Id,Name) VALUES (@Id,@Name)";

                var insertTEAMSCHARACTERS= @"INSERT INTO TeamsCharacters(Id,CharacterId) VALUES (@Id,@CharacterId)";

                await con.ExecuteAsync(insertTEAM, new { Id = team.Id, Name = team.Name });

                foreach (int id in team.Characters)
                    await con.ExecuteAsync(insertTEAMSCHARACTERS, new { Id = team.Id, CharacterId = id });

            }
        }

        public async Task CreateVillageAsync(VillageDTO village)
        {
            using (var con = _connection.GetConnection())
            {
                var insertVILLAGE = @"INSERT INTO Villages(Id,Name) VALUES (@Id,@Name)";

                var insertVILLAGESCHARACTERS = @"INSERT INTO VillagesCharacters(Id,CharacterId) VALUES (@Id,@CharacterId)";

                await con.ExecuteAsync(insertVILLAGE, new { Id = village.Id, Name = village.Name});

                foreach (int id in village.Characters)
                    await con.ExecuteAsync(insertVILLAGESCHARACTERS, new { Id = village.Id, CharacterId = id });

            }
        }

        public async Task CreateClanAsync(ClanDTO clan)
        {
            using (var con = _connection.GetConnection())
            {
                var insertCLAN = @"INSERT INTO Clans(Id,Name) VALUES (@Id,@Name)";

                var insertCLANSCHARACTERS = @"INSERT INTO ClansCharacters(Id,CharacterId) VALUES (@Id,@CharacterId)";

                await con.ExecuteAsync(insertCLAN, new { Id = clan.Id, Name = clan.Name });

                foreach (int id in clan.Characters)
                    await con.ExecuteAsync(insertCLANSCHARACTERS, new { Id = clan.Id, CharacterId = id });

            }
        }

    }
}
