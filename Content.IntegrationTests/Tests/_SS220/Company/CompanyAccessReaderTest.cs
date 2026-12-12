using Content.Shared._Mono.Company;
using Content.Shared.Access.Components;
using Content.Shared.DoAfter;
using Content.Shared.Hands.Components;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Storage.Components;
using Content.Shared.UserInterface;
using Robust.Shared.GameObjects;

namespace Content.IntegrationTests.Tests._SS220.Company;

[TestFixture]
[TestOf(typeof(CompanyAccessReaderSystem))]
public sealed class CompanyAccessReaderTest
{
    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: SS220TestCompanyAccessReader
  components:
  - type: CompanyAccessReader
    requireCompanyCard: true
    requiredCompanies:
    - HorizonHarmonyHammerMatter
    popupMessage: null

- type: entity
  id: SS220TestCompanyCard
  components:
  - type: Item
  - type: IdCard

- type: entity
  id: SS220TestLegacyCardReader
  parent: SS220TestCompanyAccessReader
  components:
  - type: CompanyAccessReader
    requiredCompanies: [SteelHammerManufacturing]

- type: entity
  id: SS220TestLegacyInvertedCardReader
  parent: SS220TestLegacyCardReader
  components:
  - type: CompanyAccessReader
    inverted: true

- type: entity
  id: SS220TestLegacyCompanyReader
  parent: SS220TestLegacyCardReader
  components:
  - type: CompanyAccessReader
    requireCompanyCard: false

- type: entity
  id: SS220TestLegacyInvertedCompanyReader
  parent: SS220TestLegacyCompanyReader
  components:
  - type: CompanyAccessReader
    inverted: true
";

    [Test]
    public async Task DumpRequiresMatchingCompanyCard()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entMan = server.ResolveDependency<IEntityManager>();

        await server.WaitAssertion(() =>
        {
            var readerUid = entMan.Spawn("SS220TestCompanyAccessReader");
            var user = entMan.Spawn();

            var denied = CreateDumpEvent(entMan, readerUid, user);
            entMan.EventBus.RaiseLocalEvent(readerUid, denied);
            Assert.That(denied.Handled, Is.True);

            var idCard = entMan.AddComponent<IdCardComponent>(user);
            idCard.CompanyName = "HorizonHarmonyHammerMatter";

            var allowed = CreateDumpEvent(entMan, readerUid, user);
            entMan.EventBus.RaiseLocalEvent(readerUid, allowed);
            Assert.That(allowed.Handled, Is.False);

            idCard.CompanyName = "SteelHammerManufacturing";
            var legacyCardAllowed = CreateDumpEvent(entMan, readerUid, user);
            entMan.EventBus.RaiseLocalEvent(readerUid, legacyCardAllowed);
            Assert.That(legacyCardAllowed.Handled, Is.False);

            entMan.DeleteEntity(readerUid);
            entMan.DeleteEntity(user);
        });

        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task AnyAccessibleMatchingCompanyCardAllowsAccess()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entMan = server.ResolveDependency<IEntityManager>();
        var handsSystem = entMan.System<SharedHandsSystem>();

        await server.WaitAssertion(() =>
        {
            var readerUid = entMan.Spawn("SS220TestCompanyAccessReader");
            var user = entMan.Spawn();
            var hands = entMan.AddComponent<HandsComponent>(user);
            handsSystem.AddHand(user, "left", HandLocation.Left, hands);
            handsSystem.AddHand(user, "right", HandLocation.Right, hands);

            var wrongCard = entMan.Spawn("SS220TestCompanyCard");
            entMan.GetComponent<IdCardComponent>(wrongCard).CompanyName = "DrakeBlackArmsUSA";
            Assert.That(handsSystem.TryPickup(user, wrongCard, "left", checkActionBlocker: false, animate: false));

            var matchingCard = entMan.Spawn("SS220TestCompanyCard");
            entMan.GetComponent<IdCardComponent>(matchingCard).CompanyName = "HorizonHarmonyHammerMatter";
            Assert.That(handsSystem.TryPickup(user, matchingCard, "right", checkActionBlocker: false, animate: false));

            var allowed = CreateDumpEvent(entMan, readerUid, user);
            entMan.EventBus.RaiseLocalEvent(readerUid, allowed);
            Assert.That(allowed.Handled, Is.False);

            entMan.DeleteEntity(readerUid);
            entMan.DeleteEntity(user);
        });

        await pair.CleanReturnAsync();
    }

    [TestCase("SS220TestLegacyCardReader", false)]
    [TestCase("SS220TestLegacyInvertedCardReader", true)]
    [TestCase("SS220TestLegacyCompanyReader", false)]
    [TestCase("SS220TestLegacyInvertedCompanyReader", true)]
    public async Task SavedLegacyReaderRecognizesConcernAndSubsidiaries(string readerId, bool inverted)
    {
        await using var pair = await PoolManager.GetServerClient();
        var entities = pair.Server.EntMan;
        await pair.Server.WaitAssertion(() =>
        {
            var reader = entities.Spawn(readerId);
            var user = entities.Spawn();
            var card = entities.AddComponent<IdCardComponent>(user);
            var company = entities.AddComponent<CompanyComponent>(user);
            try
            {
                foreach (var id in new[] { "HorizonHarmonyHammerMatter", "SteelHammerManufacturing", "DarkMatterEnterprises" })
                {
                    card.CompanyName = company.CompanyName = id;
                    var attempt = new ActivatableUIOpenAttemptEvent(user);
                    entities.EventBus.RaiseLocalEvent(reader, attempt);
                    Assert.That(attempt.Cancelled, Is.EqualTo(inverted), id);
                }

                card.CompanyName = company.CompanyName = "Buno";
                var wrongConcern = new ActivatableUIOpenAttemptEvent(user);
                entities.EventBus.RaiseLocalEvent(reader, wrongConcern);
                Assert.That(wrongConcern.Cancelled, Is.EqualTo(!inverted));
            }
            finally
            {
                entities.DeleteEntity(reader);
                entities.DeleteEntity(user);
            }
        });
        await pair.CleanReturnAsync();
    }

    private static DumpableDoAfterEvent CreateDumpEvent(
        IEntityManager entMan,
        EntityUid reader,
        EntityUid user)
    {
        var dumpEvent = new DumpableDoAfterEvent();
        var args = new DoAfterArgs(entMan,
            user,
            TimeSpan.Zero,
            dumpEvent,
            reader,
            target: reader,
            used: reader);
        dumpEvent.DoAfter = new Content.Shared.DoAfter.DoAfter(0, args, TimeSpan.Zero);
        return dumpEvent;
    }
}
