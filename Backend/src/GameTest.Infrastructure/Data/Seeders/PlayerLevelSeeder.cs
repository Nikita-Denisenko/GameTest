using GameTest.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameTest.Infrastructure.Data.Seeders
{
    public class PlayerLevelSeeder
    {
        private readonly IAppDbContext _context;
        private readonly IPlayerLevelFactory _playerLevelFactory;

        public PlayerLevelSeeder(
            IAppDbContext context,
            IPlayerLevelFactory playerLevelFactory)
        {
            _context = context;
            _playerLevelFactory = playerLevelFactory;
        }

        public async Task SeedAsync(CancellationToken ct)
        {
            if (await _context.PlayerLevels.AnyAsync(ct))
                return;

            var levels = new[]
            {
                _playerLevelFactory.Create(1,  0,    1),
                _playerLevelFactory.Create(2,  100,  2),
                _playerLevelFactory.Create(3,  250,  3),
                _playerLevelFactory.Create(4,  450,  4),
                _playerLevelFactory.Create(5,  700,  5),
                _playerLevelFactory.Create(6,  1000, 6),
                _playerLevelFactory.Create(7,  1350, 7),
                _playerLevelFactory.Create(8,  1750, 8),
                _playerLevelFactory.Create(9,  2200, 9),
                _playerLevelFactory.Create(10, 2700, 10),
                _playerLevelFactory.Create(11, 3300, 11),
                _playerLevelFactory.Create(12, 4000, 12),
                _playerLevelFactory.Create(13, 4800, 13),
                _playerLevelFactory.Create(14, 5700, 14),
                _playerLevelFactory.Create(15, 6700, 15),
                _playerLevelFactory.Create(16, 7800, 16),
                _playerLevelFactory.Create(17, 9000, 17),
                _playerLevelFactory.Create(18, 10300, 18),
                _playerLevelFactory.Create(19, 11700, 19),
                _playerLevelFactory.Create(20, 13200, 20)
            };

            await _context.PlayerLevels.AddRangeAsync(levels, ct);
            await _context.SaveChangesAsync(ct);
        }
    }
}
