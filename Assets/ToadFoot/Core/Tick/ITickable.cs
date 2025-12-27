namespace ToadFoot.Core.Tick
{
    public interface ITickable { void Tick(float dt); }
    public interface ILateTick { void LateTick(float dt); }
    public interface IFixedTick { void FixedTick(float dt); }
}
