using Barotrauma;
using Microsoft.Xna.Framework;

namespace RealisticDamage2;

public static class Utils {
    public static Boolean IsModdedWithNeurotrauma => AfflictionPrefab.Prefabs.ContainsKey(AfflictionIdentifiers.NeurotraumaLuaLess);
}

public enum WeaponSlot {
    Any,
    LeftHand,
    RightHand,
    Both,
}

public static class WeaponSlotExtension {
    public static String ToString(this WeaponSlot slot) {
        return slot switch {
            WeaponSlot.Any => "Any",
            WeaponSlot.Both => "RightHand+LeftHand",
            WeaponSlot.LeftHand => "LeftHand",
            WeaponSlot.RightHand => "RightHand",
            _ => throw new NotImplementedException(),
        };
    }
}

public static class StringExtensions {
    public static Single? TryToSingle(this String s) => Single.TryParse(s, out var ans) ? ans : null;

    public static Vector2? TryToVector2FromXmlRepresentation(this String s) {
        var singles = s.Split(",").Select(it => it.TryToSingle()).ToList();
        if (singles.Count != 2 || singles.Any(it => it is null)) return null;
        return new(singles[0]!.Value, singles[1]!.Value);
    }
}

public static class Vector2Extensions {
    public static String ToXmlRepresentation(this Vector2 v2) => $"{v2.X:F},{v2.Y:F}";
}

public static class ContentXElementExtensions {
    public static ContentXElement? GetChildElementIgnoreCase(this ContentXElement element, String name)
        => element.Elements().FirstOrDefault(child => String.Equals(child.Name.ToString(), name, StringComparison.InvariantCultureIgnoreCase));

    public static IEnumerable<ContentXElement> GetChildElementsIgnoreCase(this ContentXElement element, String name)
        => element.Elements().Where(child => String.Equals(child.Name.ToString(), name, StringComparison.InvariantCultureIgnoreCase));
}