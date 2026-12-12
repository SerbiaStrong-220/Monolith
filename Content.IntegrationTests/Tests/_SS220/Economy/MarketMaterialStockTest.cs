// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
using Content.Server._SS220.Economy;
using Content.Server._NF.Market.Components;
using Content.Server._NF.Market.Systems;
using Content.Server.Cargo.Systems;
using Content.Server.Station.Systems;
using Content.Shared.Cargo.Events;
using Content.Shared.Materials;
using Content.Shared.Station.Components;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._SS220.Economy;

[TestFixture]
public sealed class MarketMaterialStockTest
{
    [TestPrototypes]
    private const string Prototypes = @"
- type: material
  id: SS220MarketStockMaterial
  icon:
    sprite: Objects/Materials/Sheets/metal.rsi
    state: steel
  price: 2
  stackEntity: SS220MarketStockSheet

- type: stack
  id: SS220MarketStockStack
  name: stack-steel
  spawn: SS220MarketStockSheet
  maxCount: 50

- type: entity
  id: SS220MarketStockSheet
  components:
  - type: Material
  - type: Stack
    stackType: SS220MarketStockStack
    count: 1
  - type: PhysicalComposition
    materialComposition:
      SS220MarketStockMaterial: 100

- type: material
  id: SS220MarketZeroVolumeMaterial
  icon:
    sprite: Objects/Materials/Sheets/metal.rsi
    state: steel
  price: 2
  stackEntity: SS220MarketZeroVolumeSheet

- type: stack
  id: SS220MarketZeroVolumeStack
  name: stack-steel
  spawn: SS220MarketZeroVolumeSheet
  maxCount: 50

- type: entity
  id: SS220MarketZeroVolumeSheet
  components:
  - type: Material
  - type: Stack
    stackType: SS220MarketZeroVolumeStack
    count: 1
  - type: PhysicalComposition
    materialComposition:
      SS220MarketZeroVolumeMaterial: 0

- type: material
  id: SS220MarketMissingVolumeMaterial
  icon:
    sprite: Objects/Materials/Sheets/metal.rsi
    state: steel
  price: 2
  stackEntity: SS220MarketMissingVolumeSheet

- type: stack
  id: SS220MarketMissingVolumeStack
  name: stack-steel
  spawn: SS220MarketMissingVolumeSheet
  maxCount: 50

- type: entity
  id: SS220MarketMissingVolumeSheet
  components:
  - type: Material
  - type: Stack
    stackType: SS220MarketMissingVolumeStack
    count: 1
  - type: PhysicalComposition
";

    [Test]
    public async Task StoredMaterialsBecomeStackUnitsAndKeepTheirRemainder()
    {
        await using var pair = await PoolManager.GetServerClient();
        var entities = pair.Server.ResolveDependency<IEntityManager>();

        await pair.Server.WaitAssertion(() =>
        {
            var inventory = entities.System<MarketInventorySystem>();
            inventory.Clear();
            var station = CreateMarket(entities);
            var storage = CreateStorage(entities, "SS220MarketStockMaterial");
            var sold = new EntitySoldEvent([storage], station);
            entities.EventBus.RaiseEvent(EventSource.Local, ref sold);

            var stock = inventory.GetStock();
            Assert.Multiple(() =>
            {
                Assert.That(stock, Has.Count.EqualTo(1));
                Assert.That(stock[0].Prototype.Id, Is.EqualTo("SS220MarketStockSheet"));
                Assert.That(stock[0].StackPrototype?.Id, Is.EqualTo("SS220MarketStockStack"));
                Assert.That(stock[0].Quantity, Is.EqualTo(2));
                Assert.That(stock[0].Price, Is.EqualTo(200));
                Assert.That(entities.System<MarketSystem>().GetAmountPerEntitySpace(stock[0]), Is.EqualTo(50));
                Assert.That(entities.System<MarketSystem>().CalculateEntityAmount(stock), Is.EqualTo(1));
                Assert.That(entities.System<SharedMaterialStorageSystem>().GetMaterialAmount(storage, "SS220MarketStockMaterial"),
                    Is.EqualTo(50));
            });

            entities.DeleteEntity(storage);
            entities.DeleteEntity(station);
            inventory.Clear();
        });

        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task RejectedStockIncreaseDoesNotConsumeStoredMaterials()
    {
        await using var pair = await PoolManager.GetServerClient();
        var entities = pair.Server.ResolveDependency<IEntityManager>();

        await pair.Server.WaitAssertion(() =>
        {
            var inventory = entities.System<MarketInventorySystem>();
            inventory.Clear();
            var station = CreateMarket(entities);
            Assert.That(inventory.TryAddStock("SS220MarketStockSheet", int.MaxValue, 300, "SS220MarketStockStack"), Is.True);
            var storage = CreateStorage(entities, "SS220MarketStockMaterial");
            var sold = new EntitySoldEvent([storage], station);
            entities.EventBus.RaiseEvent(EventSource.Local, ref sold);

            Assert.Multiple(() =>
            {
                Assert.That(inventory.GetStock()[0].Quantity, Is.EqualTo(int.MaxValue));
                Assert.That(inventory.GetStock()[0].Price, Is.EqualTo(300));
                Assert.That(entities.System<SharedMaterialStorageSystem>().GetMaterialAmount(storage, "SS220MarketStockMaterial"),
                    Is.EqualTo(250));
            });

            entities.DeleteEntity(storage);
            entities.DeleteEntity(station);
            inventory.Clear();
        });

        await pair.CleanReturnAsync();
    }

    [TestCase("SS220MarketZeroVolumeMaterial")]
    [TestCase("SS220MarketMissingVolumeMaterial")]
    public async Task InvalidPerUnitCompositionDoesNotConsumeMaterials(string material)
    {
        await using var pair = await PoolManager.GetServerClient();
        var entities = pair.Server.ResolveDependency<IEntityManager>();

        await pair.Server.WaitAssertion(() =>
        {
            var inventory = entities.System<MarketInventorySystem>();
            inventory.Clear();
            var station = CreateMarket(entities);
            var storage = CreateStorage(entities, material);
            var sold = new EntitySoldEvent([storage], station);
            entities.EventBus.RaiseEvent(EventSource.Local, ref sold);

            Assert.Multiple(() =>
            {
                Assert.That(inventory.GetStock(), Is.Empty);
                Assert.That(entities.System<SharedMaterialStorageSystem>().GetMaterialAmount(storage, material), Is.EqualTo(250));
            });

            entities.DeleteEntity(storage);
            entities.DeleteEntity(station);
        });

        await pair.CleanReturnAsync();
    }

    private static EntityUid CreateMarket(IEntityManager entities)
    {
        var station = entities.SpawnEntity(null, MapCoordinates.Nullspace);
        entities.AddComponent<StationTrackerComponent>(station);
        entities.System<StationSystem>().SetStation(station, station);
        entities.AddComponent<CargoMarketDataComponent>(station);
        return station;
    }

    private static EntityUid CreateStorage(IEntityManager entities, string material)
    {
        var storage = entities.SpawnEntity(null, MapCoordinates.Nullspace);
        entities.AddComponent<MaterialStorageComponent>(storage);
        Assert.That(entities.System<SharedMaterialStorageSystem>().TryChangeMaterialAmount(storage, material, 250), Is.True);
        return storage;
    }
}
