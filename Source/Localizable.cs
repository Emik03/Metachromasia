// SPDX-License-Identifier: MPL-2.0
// ReSharper disable once CheckNamespace
namespace Metachromasia;

/// <summary>A mod capable of localization.</summary>
/// <param name="patches">The list of patches.</param>
/// <typeparam name="TPlugin">The type inheriting this class.</typeparam>
public abstract partial class Localizable<TPlugin>(params IReadOnlyCollection<Func<Patch>> patches) : MelonMod
    where TPlugin : Localizable<TPlugin>
{
    static string? s_loc;

    /// <summary>Adds the component to the provided <see cref="GameObject"/>.</summary>
    /// <typeparam name="T">The type of <see cref="MonoBehaviour"/> to add to the <see cref="GameObject"/>.</typeparam>
    /// <param name="go">The <see cref="GameObject"/> to add <typeparamref name="T"/> to.</param>
    public static void AddComponent<T>(GameObject go)
        where T : MonoBehaviour
    {
        if (!ClassInjector.IsTypeRegisteredInIl2Cpp<T>())
            ClassInjector.RegisterTypeInIl2Cpp<T>();

        go.AddComponent<T>();
    }

    /// <summary>Adds the <see cref="SortingGroup"/> to the provided <see cref="GameObject"/>.</summary>
    /// <param name="go">The <see cref="GameObject"/> to add <c>SortingGroup</c> to.</param>
    public static void AddSortingGroup(GameObject go)
    {
        var x = go.AddComponent<SortingGroup>();
        x.sortingOrder = ushort.MaxValue;
        x.sortingLayerName = "UI";
        x.sortAtRoot = true;
    }

    /// <summary>Gets the harmony instance for this assembly.</summary>
    /// <returns>The harmony instance.</returns>
    [EditorBrowsable(EditorBrowsableState.Advanced)]
    public static HarmonyLib.Harmony? GetHarmony()
    {
        for (var i = 0; i < RegisteredMelons.Count && RegisteredMelons[i] is var melon; i++)
            if (typeof(TPlugin).Assembly == melon.MelonAssembly.Assembly)
                return melon.HarmonyInstance;

        return null;
    }

    /// <summary>Localizes a string.</summary>
    /// <param name="raw">The key.</param>
    /// <param name="fallback">The string to use as fallback.</param>
    /// <returns>The localized string.</returns>
    public static ReadOnlySpan<char> Localize(string raw, string? fallback = null) =>
        MelonPreferences.GetEntryValue<string?>("PvZ_Fusion_Translator", "Language") is { } language &&
        Find(raw, language, out var first) ? first :
        Find(raw, null, out var second) ? second : fallback ?? $"{{{raw}}}";

    /// <summary>Creates a new resized array with the element at the end.</summary>
    /// <typeparam name="T">The type of array and element.</typeparam>
    /// <param name="array">The array to copy.</param>
    /// <param name="element">The element to append to the parameter <paramref name="array"/>.</param>
    /// <returns>The new array that concatenates all parameters.</returns>
    public static Il2CppReferenceArray<T> ResizeAndAdd<T>(Il2CppReferenceArray<T> array, T element)
        where T : Il2CppObjectBase?
    {
        Il2CppReferenceArray<T> expandedPrefabs = new(array.Count * 2) { [array.Count] = element };

        for (var i = 0; i < array.Count; i++)
            expandedPrefabs[i] = array[i];

        return expandedPrefabs;
    }

    /// <inheritdoc />
    public override void OnEarlyInitializeMelon()
    {
        base.OnEarlyInitializeMelon();

        if (GetType().Name is "Plugin")
            LoggerInstance.MsgPastel("Credits: Original mod by LibraHP, MelonLoader port by Emik. Made with love. <3");

        LoggerInstance.Msg($"Using {nameof(Metachromasia)} v{typeof(Localizable<>).Assembly.GetName().Version}.");
    }

    /// <inheritdoc />
    public override void OnInitializeMelon()
    {
        var pathName = GetType().Name is "Plugin" ? GetType().Assembly.GetName().Name : GetType().Name;

        if ($"{pathName}.loc.txt".Debug() is var path &&
            string.IsNullOrWhiteSpace(s_loc = GetType().GetManifestResource<string>(path)))
            LoggerInstance.Error($"Failed to acquire localization! Is \"{path}\" included as an embedded resource?");

        if ((GetHarmony() ?? HarmonyInstance) is { } harmony)
            Patch(harmony);
        else
            LoggerInstance?.Warning("Refusing to patch because no harmony instance could be found.");
    }

    /// <summary>Patches all methods with the given <see cref="Harmony"/> instance.</summary>
    /// <param name="harmony">The harmony instance to patch with.</param>
    protected virtual void Patch(HarmonyLib.Harmony harmony)
    {
        foreach (var p in patches)
        {
            var (target, impl, type) = p();
            var isPrefix = type is HarmonyPatchType.All or HarmonyPatchType.Prefix;
            var isPostfix = type is HarmonyPatchType.All or HarmonyPatchType.Postfix;
            harmony.Patch(target!.Debug(), isPrefix ? new(impl!.Debug()) : null, isPostfix ? new(impl!.Debug()) : null);
        }
    }

    /// <summary>Finds the substring containing the localized string.</summary>
    /// <param name="raw">The key to search.</param>
    /// <param name="preference">The preferred language to prioritize.</param>
    /// <param name="text">Set to the localized string.</param>
    /// <returns>Whether a localized string was found.</returns>
    static bool Find(string? raw, string? preference, out ReadOnlySpan<char> text)
    {
        const char Start = '{', End = '}', Separator = '.';

        foreach (var read in s_loc.AsSpan().Tokenize(Start))
        {
            var header = SplitBy(read, End, out var rest);
            var key = SplitBy(header, Separator, out var lang);

            if (lang.Equals(preference, StringComparison.Ordinal) && key.Equals(raw, StringComparison.Ordinal))
                return (text = SplitBy(rest, Start, out _).Trim()) is var _;
        }

        text = default;
        return false;
    }

    /// <summary>Splits the substring into before and after the desired character..</summary>
    /// <param name="text">The text to split.</param>
    /// <param name="separator">The separator to find.</param>
    /// <param name="after">The substring containing the value after the first separator.</param>
    /// <returns>The substring containing the value before the first separator.</returns>
    static ReadOnlySpan<char> SplitBy(scoped in ReadOnlySpan<char> text, char separator, out ReadOnlySpan<char> after)
    {
        if (text.IndexOf(separator) is var i && (i is -1 || i + 1 == text.Length))
        {
            after = default;
            return text;
        }

        after = text[(i + 1)..];
        return text[..i];
    }
}
