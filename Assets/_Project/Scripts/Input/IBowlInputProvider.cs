using UnityEngine;

namespace MovingShpheres.Input
{
    public interface IBowlInputProvider
    {
        Vector2 TargetPressure { get; }
        float YawVelocity { get; }
        bool IsYawActive { get; }
        void Tick();
    }
}
