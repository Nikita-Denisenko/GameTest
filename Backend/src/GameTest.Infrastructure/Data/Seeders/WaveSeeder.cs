using GameTest.Application.Interfaces;
using GameTest.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace GameTest.Infrastructure.Data.Seeders
{
    public class WaveSeeder
    {
        private readonly IAppDbContext _context;
        private readonly IWaveFactory _waveFactory;

        public WaveSeeder(
            IAppDbContext context,
            IWaveFactory waveFactory)
        {
            _context = context;
            _waveFactory = waveFactory;
        }

        public async Task SeedAsync(CancellationToken ct)
        {
            if (await _context.Waves.AnyAsync(ct))
                return;

            var enemies = await _context.Enemies
                .ToDictionaryAsync(e => e.Name, ct);

            var waves = new[]
            {
                _waveFactory.Create(
                    1,
                    0,
                    30,
                    [
                        new WaveEnemy(
                            enemies["Goblin"].Id,
                            new EnemyQuantityRange(5, 8),
                            2)
                    ]),

                _waveFactory.Create(
                    2,
                    30,
                    60,
                    [
                        new WaveEnemy(
                            enemies["Goblin"].Id,
                            new EnemyQuantityRange(8, 12),
                            2),

                        new WaveEnemy(
                            enemies["Wolf"].Id,
                            new EnemyQuantityRange(2, 4),
                            4)
                    ]),

                _waveFactory.Create(
                    3,
                    60,
                    90,
                    [
                        new WaveEnemy(
                            enemies["Goblin"].Id,
                            new EnemyQuantityRange(10, 15),
                            2),

                        new WaveEnemy(
                            enemies["Wolf"].Id,
                            new EnemyQuantityRange(4, 6),
                            3),

                        new WaveEnemy(
                            enemies["Skeleton Archer"].Id,
                            new EnemyQuantityRange(2, 3),
                            5)
                    ]),

                _waveFactory.Create(
                    4,
                    90,
                    120,
                    [
                        new WaveEnemy(
                            enemies["Wolf"].Id,
                            new EnemyQuantityRange(5, 8),
                            3),

                        new WaveEnemy(
                            enemies["Skeleton Archer"].Id,
                            new EnemyQuantityRange(3, 5),
                            4),

                        new WaveEnemy(
                            enemies["Orc"].Id,
                            new EnemyQuantityRange(1, 2),
                            8)
                    ]),

                _waveFactory.Create(
                    5,
                    120,
                    150,
                    [
                        new WaveEnemy(
                            enemies["Goblin"].Id,
                            new EnemyQuantityRange(12, 18),
                            2),

                        new WaveEnemy(
                            enemies["Wolf"].Id,
                            new EnemyQuantityRange(6, 10),
                            3),

                        new WaveEnemy(
                            enemies["Skeleton Archer"].Id,
                            new EnemyQuantityRange(4, 6),
                            4),

                        new WaveEnemy(
                            enemies["Orc"].Id,
                            new EnemyQuantityRange(2, 3),
                            7)
                    ]),

                _waveFactory.Create(
                    6,
                    150,
                    180,
                    [
                        new WaveEnemy(
                            enemies["Wolf"].Id,
                            new EnemyQuantityRange(8, 12),
                            3),

                        new WaveEnemy(
                            enemies["Skeleton Archer"].Id,
                            new EnemyQuantityRange(5, 8),
                            4),

                        new WaveEnemy(
                            enemies["Orc"].Id,
                            new EnemyQuantityRange(3, 4),
                            6),

                        new WaveEnemy(
                            enemies["Demon"].Id,
                            new EnemyQuantityRange(1, 1),
                            15)
                    ])
            };

            await _context.Waves.AddRangeAsync(waves, ct);
            await _context.SaveChangesAsync(ct);
        }
    }
}
