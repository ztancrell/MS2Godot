namespace Ms2.Ui;

/// <summary>
/// The keyboard's state for one frame as MS2InputService reads it: the client samples the keyboard once per frame, and
/// WasKeyPressed (the keyboard part of WasKeyPressedGated, ms2inputservice.cpp:263-315) is a key down this frame that was
/// up the last. The host advances it once per render frame (<see cref="Advance"/>); every reader in that frame sees the same
/// edges, so a press is seen once, as with <see cref="PadInput"/>'s frame for the pad.
/// </summary>
public sealed class KeyboardFrame
{
    public static readonly KeyboardFrame Shared = new();

    bool[] now = new bool[KeyboardKeys.Count], last = new bool[KeyboardKeys.Count];

    /// <summary>The next frame: this frame's state becomes the last, and each keyboard key id is sampled (<paramref name="isDown"/>). 0 B.</summary>
    public void Advance(Func<int, bool> isDown)
    {
        (last, now) = (now, last);
        for (int id = 0; id < now.Length; id++) now[id] = isDown(id);
    }

    /// <summary>NiInputKeyboard::KeyIsDown in this frame.</summary>
    public bool IsKeyDown(int id) => (uint)id < (uint)now.Length && now[id];

    /// <summary>NiInputKeyboard::KeyWasPressed: down this frame, up the last.</summary>
    public bool WasKeyPressed(int id) => (uint)id < (uint)now.Length && now[id] && !last[id];
}
