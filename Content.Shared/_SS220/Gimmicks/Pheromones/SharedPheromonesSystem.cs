// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: Lokilife
namespace Content.Shared._SS220.Gimmicks.Pheromones;

public abstract partial class SharedPheromonesSystem : EntitySystem
{
    public bool CanSeePheromones(EntityUid? entity)
    {
        if (entity == null)
            return false;

        return HasComp<PheromonesCommunicationComponent>(entity.Value);
    }
}
