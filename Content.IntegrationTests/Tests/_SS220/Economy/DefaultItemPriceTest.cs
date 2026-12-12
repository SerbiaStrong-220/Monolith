// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
using Content.Server._SS220.Economy;
using Content.Server.Cargo.Systems;
using Content.Shared.Materials;
using Content.Shared.Stacks;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._SS220.Economy;

[TestFixture]
public sealed class DefaultItemPriceTest
{
    [TestPrototypes]
    private const string Prototypes = """
        - type: material
          id: SS220DefaultPriceTestMaterial
          icon:
            sprite: Objects/Materials/Sheets/metal.rsi
            state: steel
          price: 10

        - type: reagent
          id: SS220DefaultPriceTestReagent
          parent: Water
          pricePerUnit: 4

        - type: entity
          id: SS220DefaultPriceTestComposition
          components:
          - type: Item
            size: Tiny
          - type: PhysicalComposition
            materialComposition:
              SS220DefaultPriceTestMaterial: 3
            chemicalComposition:
              SS220DefaultPriceTestReagent: 5

        - type: entity
          id: SS220DefaultPriceTestMaterialOnly
          components:
          - type: Item
            size: Tiny
          - type: PhysicalComposition
            materialComposition:
              SS220DefaultPriceTestMaterial: 3

        - type: entity
          id: SS220DefaultPriceTestChemicalOnly
          components:
          - type: Item
            size: Tiny
          - type: PhysicalComposition
            chemicalComposition:
              SS220DefaultPriceTestReagent: 5

        - type: entity
          id: SS220DefaultPriceTestExplicitZero
          parent: SS220DefaultPriceTestComposition
          components:
          - type: StaticPrice
            price: 0

        - type: entity
          id: SS220DefaultPriceTestPriced
          parent: SS220DefaultPriceTestComposition
          components:
          - type: StaticPrice
            price: 7

        - type: entity
          id: SS220DefaultPriceTestStack
          parent: SS220DefaultPriceTestComposition
          components:
          - type: Stack
            stackType: SS220DefaultPriceTestUnits
            count: 10
            lingering: true

        - type: stack
          id: SS220DefaultPriceTestUnits
          name: stack-steel
          spawn: SS220DefaultPriceTestStack
          maxCount: 50

        - type: entity
          id: SS220DefaultPriceTestCheapComposition
          components:
          - type: Item
            size: Tiny
          - type: PhysicalComposition
            chemicalComposition:
              SS220DefaultPriceTestReagent: 0.125

        - type: entity
          id: SS220DefaultPriceTestLatheProduct
          parent: SS220DefaultPriceTestComposition

        - type: latheRecipe
          id: SS220DefaultPriceTestBatchRecipe
          result: SS220DefaultPriceTestLatheProduct
          resultCount: 4
          materials:
            SS220DefaultPriceTestMaterial: 100

        - type: entity
          id: SS220DefaultPriceTestMachinePart
          parent: SS220DefaultPriceTestComposition
          components:
          - type: MachinePart
            part: Capacitor
            rating: 2

        - type: entity
          id: SS220DefaultPriceTestCraftedMachinePart
          parent: SS220DefaultPriceTestMachinePart

        - type: latheRecipe
          id: SS220DefaultPriceTestMachinePartRecipe
          result: SS220DefaultPriceTestCraftedMachinePart
          materials:
            SS220DefaultPriceTestMaterial: 10
        """;

    [TestCase("SS220DefaultPriceTestMaterialOnly", 30.0)]
    [TestCase("SS220DefaultPriceTestChemicalOnly", 20.0)]
    [TestCase("SS220DefaultPriceTestComposition", 50.0)]
    [TestCase("SS220DefaultPriceTestExplicitZero", 50.0)]
    [TestCase("SS220DefaultPriceTestCheapComposition", 1.0)]
    [TestCase("SS220DefaultPriceTestLatheProduct", 162.5)]
    [TestCase("SS220DefaultPriceTestMachinePart", 600.0)]
    [TestCase("SS220DefaultPriceTestCraftedMachinePart", 65.0)]
    public async Task UnpricedItemsUseCompositionValueWithoutReducingExistingFallback(string prototypeId, double expected)
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entities = server.ResolveDependency<IEntityManager>();
        var pricing = server.System<PricingSystem>();
        var fallback = server.System<DefaultItemPriceSystem>();

        await server.WaitAssertion(() =>
        {
            var uid = entities.SpawnEntity(prototypeId, MapCoordinates.Nullspace);
            var prototype = entities.GetComponent<MetaDataComponent>(uid).EntityPrototype!;

            Assert.Multiple(() =>
            {
                Assert.That(pricing.GetPrice(uid), Is.EqualTo(expected));
                Assert.That(pricing.GetEstimatedPrice(prototype), Is.EqualTo(expected));
                Assert.That(fallback.ApplyFallback(uid, 0), Is.EqualTo(expected));
                Assert.That(fallback.ApplyFallback(prototype, 0), Is.EqualTo(expected));
                Assert.That(pricing.GetEstimatedPrice(prototype, out _, applyFallback: false), Is.Zero);
            });

            entities.DeleteEntity(uid);
        });

        await pair.CleanReturnAsync();
    }

    [TestCase(-0.01)]
    [TestCase(0.01)]
    public async Task EffectivelyZeroPricesUseCompositionFallback(double currentPrice)
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entities = server.ResolveDependency<IEntityManager>();
        var fallback = server.System<DefaultItemPriceSystem>();

        await server.WaitAssertion(() =>
        {
            var uid = entities.SpawnEntity("SS220DefaultPriceTestComposition", MapCoordinates.Nullspace);
            var prototype = entities.GetComponent<MetaDataComponent>(uid).EntityPrototype!;

            Assert.Multiple(() =>
            {
                Assert.That(fallback.ApplyFallback(uid, currentPrice), Is.EqualTo(50));
                Assert.That(fallback.ApplyFallback(prototype, currentPrice), Is.EqualTo(50));
            });

            entities.DeleteEntity(uid);
        });

        await pair.CleanReturnAsync();
    }

    [TestCase(-0.011)]
    [TestCase(0.011)]
    [TestCase(7.0)]
    public async Task ExistingPricesRemainUnchangedDespiteMoreValuableComposition(double currentPrice)
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entities = server.ResolveDependency<IEntityManager>();
        var pricing = server.System<PricingSystem>();
        var fallback = server.System<DefaultItemPriceSystem>();

        await server.WaitAssertion(() =>
        {
            var uid = entities.SpawnEntity("SS220DefaultPriceTestPriced", MapCoordinates.Nullspace);
            var prototype = entities.GetComponent<MetaDataComponent>(uid).EntityPrototype!;

            Assert.Multiple(() =>
            {
                Assert.That(pricing.GetPrice(uid), Is.EqualTo(7));
                Assert.That(pricing.GetEstimatedPrice(prototype), Is.EqualTo(7));
                Assert.That(fallback.ApplyFallback(uid, currentPrice), Is.EqualTo(currentPrice));
                Assert.That(fallback.ApplyFallback(prototype, currentPrice), Is.EqualTo(currentPrice));
            });

            entities.DeleteEntity(uid);
        });

        await pair.CleanReturnAsync();
    }

    [TestCase(0, 0.0)]
    [TestCase(1, 50.0)]
    [TestCase(3, 150.0)]
    [TestCase(10, 500.0)]
    public async Task CompositionFallbackUsesCurrentStackCount(int count, double expected)
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entities = server.ResolveDependency<IEntityManager>();
        var pricing = server.System<PricingSystem>();
        var fallback = server.System<DefaultItemPriceSystem>();
        var stacks = server.System<SharedStackSystem>();

        await server.WaitAssertion(() =>
        {
            var uid = entities.SpawnEntity("SS220DefaultPriceTestStack", MapCoordinates.Nullspace);
            var prototype = entities.GetComponent<MetaDataComponent>(uid).EntityPrototype!;
            stacks.SetCount(uid, count);

            Assert.Multiple(() =>
            {
                Assert.That(entities.EntityExists(uid), Is.True);
                Assert.That(pricing.GetPrice(uid), Is.EqualTo(expected));
                Assert.That(fallback.ApplyFallback(uid, 0), Is.EqualTo(expected));
                Assert.That(pricing.GetEstimatedPrice(prototype), Is.EqualTo(500));
                Assert.That(fallback.ApplyFallback(prototype, 0), Is.EqualTo(500));
            });

            entities.DeleteEntity(uid);
        });

        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task RuntimeCompositionChangesDoNotUsePrototypeAmounts()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entities = server.ResolveDependency<IEntityManager>();
        var pricing = server.System<PricingSystem>();
        var fallback = server.System<DefaultItemPriceSystem>();

        await server.WaitAssertion(() =>
        {
            var uid = entities.SpawnEntity("SS220DefaultPriceTestComposition", MapCoordinates.Nullspace);
            var prototype = entities.GetComponent<MetaDataComponent>(uid).EntityPrototype!;
            entities.GetComponent<PhysicalCompositionComponent>(uid).MaterialComposition["SS220DefaultPriceTestMaterial"] = 1;

            Assert.Multiple(() =>
            {
                Assert.That(pricing.GetPrice(uid), Is.EqualTo(30));
                Assert.That(fallback.ApplyFallback(uid, 0), Is.EqualTo(30));
                Assert.That(pricing.GetEstimatedPrice(prototype), Is.EqualTo(50));
                Assert.That(fallback.ApplyFallback(prototype, 0), Is.EqualTo(50));
            });

            entities.DeleteEntity(uid);
        });

        await pair.CleanReturnAsync();
    }
}
