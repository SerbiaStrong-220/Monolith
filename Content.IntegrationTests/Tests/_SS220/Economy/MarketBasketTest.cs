// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
using System.Collections.Generic;
using System.Linq;
using Content.Server._SS220.Economy;
using Content.Server.Cargo.Systems;
using Content.Shared.Cargo.Prototypes;
using Content.Shared.VendingMachines;
using Robust.Shared.GameObjects;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._SS220.Economy;

[TestFixture]
public sealed class MarketBasketTest
{
    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: SS220BasketLeaf
  components:
  - type: Item
    size: Tiny
  - type: StaticPrice
    price: 100

- type: entity
  id: SS220BasketArmor
  parent: SS220BasketLeaf
  components:
  - type: Armor
    modifiers:
      coefficients:
        Blunt: 0.5
  - type: StaticPrice
    price: 10

- type: entity
  id: SS220BasketBattery
  parent: SS220BasketLeaf
  components:
  - type: Battery
    maxCharge: 100
    startingCharge: 100
    pricePerJoule: 0.5
  - type: StaticPrice
    price: 10

- type: entity
  id: SS220BasketMagazine
  parent: SS220BasketLeaf
  components:
  - type: BallisticAmmoProvider
    proto: SS220BasketLeaf
    capacity: 3
  - type: StaticPrice
    price: 10

- type: entity
  id: SS220BasketInfiniteMagazine
  parent: SS220BasketMagazine
  components:
  - type: BallisticAmmoProvider
    infiniteUnspawned: true

- type: entity
  id: SS220BasketRevolver
  parent: SS220BasketLeaf
  components:
  - type: RevolverAmmoProvider
    proto: SS220BasketLeaf
    capacity: 3
  - type: StaticPrice
    price: 10

- type: entity
  id: SS220BasketBox
  parent: BoxCardboard
  components:
  - type: StaticPrice
    price: 10
  - type: StorageFill
    contents:
    - id: SS220BasketLeaf
      amount: 2

- type: entity
  id: SS220BasketCrate
  parent: CrateGenericSteel
  components:
  - type: StaticPrice
    price: 50
  - type: StorageFill
    contents:
    - id: SS220BasketBox
    - id: SS220BasketArmor

- type: entity
  id: SS220BasketContainer
  parent: SS220BasketLeaf
  components:
  - type: ContainerContainer
    containers:
      contents: !type:Container
  - type: ContainerFill
    containers:
      contents:
      - SS220BasketBattery

- type: entity
  id: SS220BasketSlot
  parent: SS220BasketLeaf
  components:
  - type: ItemSlots
    slots:
      payload:
        startingItem: SS220BasketBattery

- type: entity
  id: SS220BasketRandom
  parent: SS220BasketBox
  components:
  - type: StorageFill
    contents:
    - id: SS220BasketLeaf
      prob: 0.01
      amount: 2
      maxAmount: 4

- type: entity
  id: SS220BasketCycle
  parent: SS220BasketLeaf
  components:
  - type: ContainerFill
    containers:
      contents:
      - SS220BasketCycle

- type: entity
  id: SS220BasketGas
  parent: SS220BasketLeaf
  components:
  - type: GasTank
    air:
      volume: 10
      temperature: 293.15
      moles:
      - 10

- type: entity
  id: SS220BasketStack
  parent: SS220BasketLeaf
  components:
  - type: Stack
    stackType: SS220BasketStack
    count: 10
  - type: StackPrice
    price: 7

- type: stack
  id: SS220BasketStack
  name: stack-steel
  spawn: SS220BasketStack
  maxCount: 50

- type: entity
  id: SS220BasketCompositeStack
  parent: SS220BasketStack
  components:
  - type: ItemSlots
    slots:
      payload:
        startingItem: SS220BasketBattery

- type: entity
  id: SS220BasketPackageStack
  parent: SS220BasketStack
  components:
  - type: SpawnItemsOnUse
    items:
    - id: SS220BasketLeaf

- type: entity
  id: SS220BasketBin
  parent: SS220BasketLeaf
  components:
  - type: Bin
    initialContents: [SS220BasketBattery, SS220BasketArmor]

- type: entity
  id: SS220BasketMachineBoard
  parent: SS220BasketLeaf
  components:
  - type: MachineBoard
    prototype: SS220BasketMachine
    stackRequirements:
      SS220BasketStack: 20
    tagRequirements:
      CableCoil:
        amount: 2
        defaultPrototype: SS220BasketBattery

- type: entity
  id: SS220BasketMachine
  parent: SS220BasketLeaf
  components:
  - type: Machine
    board: SS220BasketMachineBoard

- type: entity
  id: SS220BasketComputerBoard
  parent: SS220BasketLeaf
  components:
  - type: ComputerBoard
    prototype: SS220BasketComputer

- type: entity
  id: SS220BasketComputer
  parent: SS220BasketLeaf
  components:
  - type: Computer
    board: SS220BasketComputerBoard

- type: entity
  id: SS220BasketBody
  parent: SS220BasketLeaf
  components:
  - type: Body
    prototype: SS220BasketAnatomy

- type: body
  id: SS220BasketAnatomy
  name: basket test body
  root: torso
  slots:
    torso:
      part: SS220BasketBodyPart
      organs:
        heart: SS220BasketOrgan

- type: entity
  id: SS220BasketBodyPart
  parent: SS220BasketLeaf
  components:
  - type: BodyPart
    partType: Torso

- type: entity
  id: SS220BasketOrgan
  parent: SS220BasketLeaf
  components:
  - type: Organ

- type: entity
  id: SS220BasketMob
  parent: SS220BasketBody
  components:
  - type: MobState
  - type: MobPrice
    price: 80
    labGrownPenalty: 0.5

- type: entity
  id: SS220BasketLabMob
  parent: SS220BasketMob
  components:
  - type: LabGrown

- type: reagent
  id: SS220BasketReagent
  parent: Water
  pricePerUnit: 5

- type: weightedRandomFillSolution
  id: SS220BasketRandomSolutionFill
  fills:
  - quantity: 10
    weight: 1
    reagents: [SS220BasketReagent]

- type: entity
  id: SS220BasketRandomSolution
  parent: SS220BasketLeaf
  components:
  - type: SolutionContainerManager
    solutions:
      chemicals:
        maxVol: 10
  - type: RandomFillSolution
    solution: chemicals
    weightedRandomId: SS220BasketRandomSolutionFill
";

    [TestCase("SS220BasketArmor", 110)]
    [TestCase("SS220BasketBattery", 60)]
    [TestCase("SS220BasketBox", 210)]
    [TestCase("SS220BasketCrate", 370)]
    [TestCase("SS220BasketContainer", 160)]
    [TestCase("SS220BasketSlot", 160)]
    [TestCase("SS220BasketMagazine", 310)]
    [TestCase("SS220BasketInfiniteMagazine", 10)]
    [TestCase("SS220BasketRevolver", 310, false)]
    [TestCase("SS220BasketBin", 270)]
    [TestCase("SS220BasketMachine", 460)]
    [TestCase("SS220BasketComputer", 200)]
    [TestCase("SS220BasketBody", 300)]
    [TestCase("SS220BasketMob", 340)]
    [TestCase("SS220BasketLabMob", 380)]
    public async Task PrototypeAndLiveBasketIncludeRuntimePricesAndContents(string prototype, double expected,
        bool compareLegacyPrice = true)
    {
        await using var pair = await PoolManager.GetServerClient();
        var map = await pair.CreateTestMap();
        var server = pair.Server;
        var entities = server.ResolveDependency<IEntityManager>();
        var baskets = server.System<MarketBasketSystem>();
        var pricing = server.System<PricingSystem>();

        await server.WaitAssertion(() =>
        {
            Assert.That(baskets.TryGetPrototypeBasket(prototype, out var estimated, out var failure), Is.True, failure);
            var uid = entities.SpawnEntity(prototype, map.MapCoords);
            Assert.That(baskets.TryGetEntityBasket(uid, out var actual, out failure), Is.True, failure);
            Assert.Multiple(() =>
            {
                Assert.That(estimated.Exact, Is.True);
                Assert.That(actual.Exact, Is.True);
                Assert.That(estimated.NominalValue, Is.EqualTo(expected).Within(0.00001));
                Assert.That(actual.NominalValue, Is.EqualTo(expected).Within(0.00001));
                if (compareLegacyPrice)
                    Assert.That(pricing.GetPrice(uid), Is.EqualTo(expected).Within(0.00001));
                Assert.That(actual.Lines.GroupBy(x => x.MarketKey).Select(x => (x.Key, Quantity: x.Sum(y => y.Quantity))),
                    Is.EquivalentTo(estimated.Lines.GroupBy(x => x.MarketKey)
                        .Select(x => (x.Key, Quantity: x.Sum(y => y.Quantity)))));
            });
            entities.DeleteEntity(uid);
        });

        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task GasAndStackUseCommodityUnitsAndSeparateShells()
    {
        await using var pair = await PoolManager.GetServerClient();
        var baskets = pair.Server.System<MarketBasketSystem>();
        await pair.Server.WaitAssertion(() =>
        {
            Assert.That(baskets.TryGetPrototypeBasket("SS220BasketGas", out var gas, out var failure), Is.True, failure);
            Assert.That(baskets.TryGetPrototypeBasket("SS220BasketStack", out var stack, out failure), Is.True, failure);
            Assert.Multiple(() =>
            {
                Assert.That(gas.Lines.Single(x => x.MarketKey == "proto:SS220BasketGas").UnitBasePrice, Is.EqualTo(100));
                Assert.That(gas.Lines.Single(x => x.MarketKey == "gas:Oxygen").Quantity, Is.EqualTo(10));
                Assert.That(stack.SpawnedUnits, Is.EqualTo(10));
                Assert.That(stack.Lines.Single().MarketKey, Is.EqualTo("stack:SS220BasketStack"));
                Assert.That(stack.Lines.Single().Quantity, Is.EqualTo(10));
                Assert.That(stack.NominalValue, Is.EqualTo(70));
                Assert.That(stack.Lines.Single().ResaleUnitPrice, Is.EqualTo(7).Within(0.00001));
            });
        });
        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task RandomContentsAreUpperBoundsAndCannotPretendToBeExactDeliveries()
    {
        await using var pair = await PoolManager.GetServerClient();
        var baskets = pair.Server.System<MarketBasketSystem>();
        await pair.Server.WaitAssertion(() =>
        {
            Assert.That(baskets.TryGetPrototypeBasket("SS220BasketRandom", out var basket, out var failure), Is.True, failure);
            Assert.Multiple(() =>
            {
                Assert.That(basket.Exact, Is.False);
                Assert.That(basket.NominalValue, Is.GreaterThanOrEqualTo(410));
            });
        });
        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task RandomSolutionInitialValueIsIncludedInTheBound()
    {
        await using var pair = await PoolManager.GetServerClient();
        var map = await pair.CreateTestMap();
        var entities = pair.Server.ResolveDependency<IEntityManager>();
        var baskets = pair.Server.System<MarketBasketSystem>();
        await pair.Server.WaitAssertion(() =>
        {
            Assert.That(baskets.TryGetPrototypeBasket("SS220BasketRandomSolution", out var basket, out var failure),
                Is.True, failure);
            var uid = entities.SpawnEntity("SS220BasketRandomSolution", map.MapCoords);
            Assert.That(baskets.TryGetEntityBasket(uid, out var actual, out failure), Is.True, failure);
            Assert.Multiple(() =>
            {
                Assert.That(basket.Exact, Is.False);
                Assert.That(basket.NominalValue, Is.EqualTo(150));
                Assert.That(actual.NominalValue, Is.EqualTo(150));
            });
            entities.DeleteEntity(uid);
        });
        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task CyclicContentsFailClosedAndRepeatedQuotesReuseTheCache()
    {
        await using var pair = await PoolManager.GetServerClient();
        var baskets = pair.Server.System<MarketBasketSystem>();
        await pair.Server.WaitAssertion(() =>
        {
            Assert.That(baskets.TryGetPrototypeBasket("SS220BasketCycle", out _, out var failure), Is.False);
            Assert.That(failure, Does.Contain("Cyclic"));
            Assert.That(baskets.TryGetPrototypeBasket("SS220BasketBox", out var first, out failure), Is.True, failure);
            Assert.That(baskets.TryGetPrototypeBasket("SS220BasketBox", out var second, out failure), Is.True, failure);
            Assert.That(second, Is.SameAs(first));
        });
        await pair.CleanReturnAsync();
    }

    [TestCase("SS220BasketCompositeStack")]
    [TestCase("SS220BasketPackageStack")]
    public async Task CompositeStacksRequireASplitContentsAdapter(string prototype)
    {
        await using var pair = await PoolManager.GetServerClient();
        var baskets = pair.Server.System<MarketBasketSystem>();
        await pair.Server.WaitAssertion(() =>
        {
            Assert.That(baskets.TryGetPrototypeBasket(prototype, out _, out var failure), Is.False);
            Assert.That(failure, Does.Contain("Composite"));
        });
        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task ReportCatalogBasketCoverageWithoutSpawningProducts()
    {
        await using var pair = await PoolManager.GetServerClient();
        var prototypes = pair.Server.ResolveDependency<IPrototypeManager>();
        var baskets = pair.Server.System<MarketBasketSystem>();
        await pair.Server.WaitAssertion(() =>
        {
            var cargo = prototypes.EnumeratePrototypes<CargoProductPrototype>()
                .Where(x => !x.Abstract).Select(x => x.Product).Distinct().ToArray();
            var vending = new HashSet<EntProtoId>();
            foreach (var inventory in prototypes.EnumeratePrototypes<VendingMachineInventoryPrototype>())
            {
                foreach (var id in inventory.StartingInventory.Keys)
                    vending.Add(id);
                if (inventory.EmaggedInventory != null)
                {
                    foreach (var id in inventory.EmaggedInventory.Keys)
                        vending.Add(id);
                }
                if (inventory.ContrabandInventory != null)
                {
                    foreach (var id in inventory.ContrabandInventory.Keys)
                        vending.Add(id);
                }
            }

            Report("Cargo", cargo);
            Report("Vending", vending);

            void Report(string channel, IEnumerable<EntProtoId> products)
            {
                var exact = 0;
                var bounded = 0;
                var failed = 0;
                foreach (var id in products.OrderBy(x => x.Id))
                {
                    if (!baskets.TryGetPrototypeBasket(id, out var basket, out _))
                    {
                        failed++;
                    }
                    else if (!basket.Exact)
                    {
                        bounded++;
                    }
                    else
                    {
                        exact++;
                    }
                }
                TestContext.Progress.WriteLine($"Basket coverage {channel}: exact={exact}, bounded={bounded}, blocked={failed}");
                Assert.That(exact, Is.GreaterThan(0), $"{channel} catalog has no exact delivery baskets.");
            }
        });
        await pair.CleanReturnAsync();
    }
}
