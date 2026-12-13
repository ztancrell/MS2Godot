namespace Ms2.Ui;

/// <summary>
/// The action key's (0x493e2) part of the field scene's key handler. Each frame UISwfEntityManager::FUN_1422d1c20
/// (uiswfentitymanager.cpp:337-358) runs a shown scene's vfunc_13 when its clip is visible (UISwfEntity::vfunc_9,
/// uiswfentity.cpp:193-199), else its vfunc_14. UISceneGamePlay::vfunc_13 (uiscenegame.cpp:1095-1100) is
/// HandleDebugHotkeys (@0x141aca870, :1195), whose reads ahead of the action key end the frame's handling.
/// </summary>
public static class GamePlayActionKey
{
    /// <summary>The key actions HandleDebugHotkeys tests, pressed, ahead of the action key: the debug mode toggle (:1381-1384),
    /// then its else-if chain (:1385-1428). Each one pressed returns and so takes the frame, whether or not its feature is ported.</summary>
    public static readonly long[] ActionsAhead =
        { 0x927c1, 0x61a82, 0x61a81, 0x61a85, 0x61a86, 0x61a87, 0x61a89, 0x493ee, 0x61a8f, 0x61a90, 0x61a8a, 0x61a8b };

    /// <summary>NiInputKeyboard ids: left Ctrl and F3.</summary>
    public const int LeftCtrl = 0x1d, F3 = 0x3d;

    /// <summary>
    /// HandleDebugHotkeys up to its action key branch (uiscenegame.cpp:1198-1436). With left Ctrl down, Ctrl+F3 (the frame
    /// limit, WasKeyPressed(0x3d, 0, 0), :1198-1203) takes the frame; the block's other keys are read with bDebugOnly
    /// (WasKeyPressed(key, 1, 0), false while CInputKeyHandler::IsDebugMode is off, <see cref="InputKeyHandler.DebugMode"/>),
    /// so in retail the block falls through (:1379). Then a pressed key of <see cref="ActionsAhead"/> takes the frame. Then,
    /// with the action key down (IsActionKeyDown(0x493e2), :1429) and a local pc that is not dead and holds no state flag
    /// (:1431), TryActivateCurrentAction runs (:1432) and, when it ran nothing, a press of the action key runs
    /// ActivateCurrentAction (:1434). <paramref name="tryActivate"/> and <paramref name="activate"/> are those two.
    /// STILL-OPEN: the Ctrl block's debug keys while the debug mode is on (it is not ported, InputKeyHandler).
    /// </summary>
    public static void HandleDebugHotkeys(Func<int, bool> keyDown, Func<int, bool> keyPressed, Func<long, bool> actionPressed,
        bool actionKeyDown, bool actionKeyPressed, bool canAct, Func<bool> tryActivate, Action activate)
    {
        if (keyDown(LeftCtrl) && keyPressed(F3)) return;
        foreach (long a in ActionsAhead) if (actionPressed(a)) return;
        if (!actionKeyDown || !canAct) return;
        if (tryActivate()) return;
        if (actionKeyPressed) activate();
    }

    /// <summary>
    /// Unk_ActionKeyManager::TryActivateCurrentAction (@0x140953410, actionkeyobject.cpp:628-645): the current action runs while
    /// the key is held only when its vfunc_11 says so, and only InteractNpcAction's does (:1709; ActionKeyObject's is false,
    /// :756). In the port's targets that is <see cref="ActionKeyTarget.Interact"/> when its poll gave the key to the interact npc.
    /// </summary>
    public static bool RunsWhileHeld(ActionKeyTarget current, bool interactNpc) => current == ActionKeyTarget.Interact && interactNpc;
}
