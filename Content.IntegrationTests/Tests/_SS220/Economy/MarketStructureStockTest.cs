// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
using Content.Server._SS220.Economy;
using Content.Server.Cargo.Systems;
using Content.Server.Construction.Components;
using Content.Server.Station.Systems;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._SS220.Economy;

[TestFixture]
public sealed class MarketStructureStockTest
{
    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: SS220StructureStockStation
  parent: BaseStationCargoMarket
  components:
  - type: StationTracker

- type: entity
  id: SS220StructureStockAllowed
  parent: BaseItem
  components:
  - type: Anchorable
  - type: StaticPrice
    price: 100

- type: entity
  id: SS220StructureStockGun
  parent: SS220StructureStockAllowed
  components:
  - type: Gun

- type: entity
  id: SS220StructureStockStorage
  parent: SS220StructureStockAllowed
  components:
  - type: Storage

- type: entity
  id: SS220StructureStockContraband
  parent: SS220StructureStockAllowed
  components:
  - type: Contraband
";

    [Test]
    public async Task SoldShieldIsStockedOnceWithoutSeparateMachineParts()
    {
        await using var pair = await PoolManager.GetServerClient();
        var map = await pair.CreateTestMap();
        var entities = pair.Server.ResolveDependency<IEntityManager>();

        await pair.Server.WaitAssertion(() =>
        {
            var inventory = entities.System<MarketInventorySystem>();
            inventory.Clear();
            var station = entities.SpawnEntity("SS220StructureStockStation", MapCoordinates.Nullspace);
            entities.System<StationSystem>().SetStation(station, station);
            var shield = entities.SpawnEntity("ShieldGeneratorCdm", map.MapCoords);
            try
            {
                var machine = entities.GetComponent<MachineComponent>(shield);
                Assert.Multiple(() =>
                {
                    Assert.That(machine.BoardContainer.ContainedEntities, Has.Count.EqualTo(1));
                    Assert.That(machine.PartContainer.ContainedEntities, Is.Not.Empty,
                        "The stocked shield must actually contain its construction parts.");
                });

                var sold = new EntitySoldEvent([shield], station);
                entities.EventBus.RaiseEvent(EventSource.Local, ref sold);

                var stock = inventory.GetStock();
                Assert.That(stock, Has.Count.EqualTo(1), "The machine and its parts must not become separate stock.");
                Assert.Multiple(() =>
                {
                    Assert.That(stock[0].Prototype.Id, Is.EqualTo("ShieldGeneratorCdm"));
                    Assert.That(stock[0].Quantity, Is.EqualTo(1));
                    Assert.That(stock[0].StackPrototype, Is.Null);
                });
            }
            finally
            {
                entities.DeleteEntity(shield);
                entities.DeleteEntity(station);
                inventory.Clear();
            }
        });

        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task StructureStockRulePreservesRestrictedComponentBlacklist()
    {
        await using var pair = await PoolManager.GetServerClient();
        var entities = pair.Server.ResolveDependency<IEntityManager>();

        await pair.Server.WaitAssertion(() =>
        {
            var inventory = entities.System<MarketInventorySystem>();
            inventory.Clear();
            var station = entities.SpawnEntity("SS220StructureStockStation", MapCoordinates.Nullspace);
            entities.System<StationSystem>().SetStation(station, station);
            var allowed = entities.SpawnEntity("SS220StructureStockAllowed", MapCoordinates.Nullspace);
            var gun = entities.SpawnEntity("SS220StructureStockGun", MapCoordinates.Nullspace);
            var storage = entities.SpawnEntity("SS220StructureStockStorage", MapCoordinates.Nullspace);
            var contraband = entities.SpawnEntity("SS220StructureStockContraband", MapCoordinates.Nullspace);
            try
            {
                var sold = new EntitySoldEvent([allowed, gun, storage, contraband], station);
                entities.EventBus.RaiseEvent(EventSource.Local, ref sold);

                var stock = inventory.GetStock();
                Assert.That(stock, Has.Count.EqualTo(1));
                Assert.Multiple(() =>
                {
                    Assert.That(stock[0].Prototype.Id, Is.EqualTo("SS220StructureStockAllowed"));
                    Assert.That(stock[0].Quantity, Is.EqualTo(1));
                });
            }
            finally
            {
                entities.DeleteEntity(allowed);
                entities.DeleteEntity(gun);
                entities.DeleteEntity(storage);
                entities.DeleteEntity(contraband);
                entities.DeleteEntity(station);
                inventory.Clear();
            }
        });

        await pair.CleanReturnAsync();
    }
}
