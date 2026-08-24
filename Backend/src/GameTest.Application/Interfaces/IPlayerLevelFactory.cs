using GameTest.Domain.Entities;

namespace GameTest.Application.Interfaces;

public interface IPlayerLevelFactory
{
    PlayerLevel Create(
        int id,
        int experience,
        int level);
}
