using Content.Shared.Emp;

namespace Content.Server._SS220.Emp;

public sealed class EmpImmuneSystem : EntitySystem
{
    public override void Initialize()
    {
        SubscribeLocalEvent<EmpImmuneComponent, EmpAttemptEvent>(OnEmpAttempt);
    }

    private void OnEmpAttempt(Entity<EmpImmuneComponent> ent, ref EmpAttemptEvent args)
    {
        args.Cancelled = true;
    }
}
