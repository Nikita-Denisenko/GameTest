using GameTest.Application.Features.Catalog.Queries.GetArenas;
using GameTest.Application.Features.Catalog.Queries.GetCats;
using GameTest.Application.Features.Catalog.Queries.GetCatStats;
using GameTest.Application.Features.Catalog.Queries.GetEnemies;
using GameTest.Application.Features.Catalog.Queries.GetEnemyStats;
using GameTest.Application.Features.Catalog.Queries.GetItems;
using GameTest.Application.Features.Catalog.Queries.GetPlayerLevels;
using GameTest.Application.Features.Catalog.Queries.GetUnits;
using GameTest.Application.Features.Catalog.Queries.GetUnitStats;
using GameTest.Application.Features.Catalog.Queries.GetWavesInfo;
using GameTest.Application.Features.Catalog.Queries.GetWeapons;
using GameTest.Application.Features.Catalog.Queries.GetWeaponStats;
using GameTest.Application.Features.Catalog.ReadModels;
using MediatR;

namespace GameTest.Application.Features.Catalog.Queries.GetCatalog
{
    public class GetCatalogQueryHandler : IRequestHandler<GetCatalogQuery, CatalogReadModel>
    {
        private readonly IMediator _mediator;

        public GetCatalogQueryHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<CatalogReadModel> Handle(
            GetCatalogQuery query,
            CancellationToken ct)
        {
            var enemies = await _mediator.Send(
                new GetEnemiesQuery(), ct);

            var enemyStats = await _mediator.Send(
                new GetEnemyStatsQuery(), ct);

            var items = await _mediator.Send(
                new GetItemsQuery(), ct);

            var units = await _mediator.Send(
                new GetUnitsQuery(), ct);

            var unitStats = await _mediator.Send(
                new GetUnitStatsQuery(), ct);

            var weapons = await _mediator.Send(
                new GetWeaponsQuery(), ct);

            var weaponStats = await _mediator.Send(
                new GetWeaponStatsQuery(), ct);

            var waves = await _mediator.Send(
                new GetWavesQuery(), ct);

            var playerLevels = await _mediator.Send(
                new GetPlayerLevelsQuery(), ct);

            var arenas = await _mediator.Send(
                new GetArenasQuery(), ct);

            var cats = await _mediator.Send(
                new GetCatsQuery(), ct);

            var catStats = await _mediator.Send(
                new GetCatStatsQuery(), ct);

            return new CatalogReadModel
            {
                Enemies = enemies,
                EnemyStats = enemyStats,

                Items = items,

                Units = units,
                UnitStats = unitStats,

                Weapons = weapons,
                WeaponStats = weaponStats,

                Waves = waves,

                PlayerLevels = playerLevels,

                Arenas = arenas,

                Cats = cats,
                CatStats = catStats
            };
        }
    }
}
