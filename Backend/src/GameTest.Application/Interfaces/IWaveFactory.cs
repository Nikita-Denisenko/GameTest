using GameTest.Domain.Entities;
using GameTest.Domain.ValueObjects;

namespace GameTest.Application.Interfaces;

public interface IWaveFactory
{
    Wave Create(
        int number,
        int startSecond,
        int endSecond,
        IEnumerable<WaveEnemy> enemies);
}
