using GameTest.Application.Interfaces;
using GameTest.Domain.Entities;

namespace GameTest.Infrastructure.Factories;

public class PlayerLevelFactory : IPlayerLevelFactory
{
    public PlayerLevel Create(
        int id,
        int experience,
        int level)
    {
        return new PlayerLevel(
            id,
            experience,
            level);
    }
}
