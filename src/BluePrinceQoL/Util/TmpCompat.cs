using System;
using System.Runtime.CompilerServices;
using Il2CppTMPro;

namespace BluePrinceQoL.Util;

/// <summary>
/// TextMeshPro calls that differ between game builds. Older TextMeshPro has only
/// <c>enableWordWrapping</c>; newer has <c>textWrappingMode</c>. A member missing from the
/// player's interop assemblies throws when the method that uses it is compiled, so each variant
/// lives in its own non-inlined method and a miss falls through to the next.
/// </summary>
internal static class TmpCompat
{
    public static void SetWrap(TMP_Text t, bool wrap)
    {
        try { SetModern(t, wrap); return; }
        catch (Exception e) when (e is MissingMemberException or TypeLoadException) { }
        try { SetLegacy(t, wrap); }
        catch (Exception e) when (e is MissingMemberException or TypeLoadException) { }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void SetModern(TMP_Text t, bool wrap) =>
        t.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;

#pragma warning disable CS0618 // obsolete in new TextMeshPro, the only option in old
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void SetLegacy(TMP_Text t, bool wrap) => t.enableWordWrapping = wrap;
#pragma warning restore CS0618
}
