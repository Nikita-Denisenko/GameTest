using GameTest.Application.Interfaces;
using GameTest.Domain.Entities;
using GameTest.Domain.ValueObjects;

namespace GameTest.Infrastructure.Factories;

public class WaveFactory : IWaveFactory
{
    public Wave Create(
        int number,
        int startSecond,
        int endSecond,
        IEnumerable<WaveEnemy> enemies)
    {
        return new Wave(
            number,
            startSecond,
            endSecond,
            enemies);
    }
}
