using UnityEngine;
namespace ToadFoot.Core.Events
{
    public struct PlayerSpawnedEvent : IEvent { public GameObject Player; public Vector3 Position; }
    public struct PlayerDiedEvent : IEvent { public GameObject Player; public string Cause; }
    public struct LevelLoadedEvent : IEvent { public string LevelName; public int LevelIndex; }
    public struct GamePausedEvent : IEvent { public bool IsPaused; }
    public struct GameSavedEvent : IEvent { public int SlotIndex; }
    public struct GameLoadedEvent : IEvent { public int SlotIndex; }
    public struct ScreenPushedEvent : IEvent { public string ScreenId; }
    public struct ScreenPoppedEvent : IEvent { public string ScreenId; }
    public struct ItemPickedUpEvent : IEvent { public string ItemId; public int Quantity; }
    public struct DamageDealtEvent : IEvent { public GameObject Source; public GameObject Target; public float Amount; }
}
