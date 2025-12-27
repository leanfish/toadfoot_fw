#if UNITY_EDITOR
using UnityEngine;

namespace ToadFoot.Editor.Data
{
    public enum GamePerspective
    {
        FirstPerson,
        ThirdPerson,
        TopDown,
        SideScroller,
        FixedCamera
    }

    public enum GameCoreLoop
    {
        Action,
        Exploration,
        Narrative,
        Strategy,
        Hybrid
    }

    public enum GameCombatStyle
    {
        None,
        RealTime,
        TurnBased,
        CardBased
    }

    public enum GamePlayerCount
    {
        SinglePlayer,
        LocalCoop,
        Online
    }

    [CreateAssetMenu(fileName = "GameTypeManifest", menuName = "ToadFoot/Game Type Manifest")]
    public class GameTypeManifest : ScriptableObject
    {
        [Header("Core Settings")]
        public string gameName = "Untitled Game";
        public GamePerspective perspective = GamePerspective.ThirdPerson;
        public GameCoreLoop coreLoop = GameCoreLoop.Action;
        public GameCombatStyle combatStyle = GameCombatStyle.RealTime;
        public GamePlayerCount playerCount = GamePlayerCount.SinglePlayer;

        [Header("Generated Info")]
        public string createdDate;
        public string lastModified;

        // Helpers for other wizards to query
        public bool HasCombat => combatStyle != GameCombatStyle.None;
        public bool IsFirstPerson => perspective == GamePerspective.FirstPerson;
        public bool IsThirdPerson => perspective == GamePerspective.ThirdPerson;
        public bool IsTopDown => perspective == GamePerspective.TopDown;
    }
}
#endif
