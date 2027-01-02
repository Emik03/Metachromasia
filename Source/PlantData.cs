// SPDX-License-Identifier: MPL-2.0
namespace Metachromasia;

using Fusions = IReadOnlyCollection<(PlantType, PlantType)>;
using Interface = IReadOnlyDictionary<string, Action<GameObject>>;

/// <summary>Represents plant metadata, alongside registration overrides.</summary>
/// <param name="Id">The <see cref="PlantType"/> id of the plant.</param>
/// <param name="AddSeedSlot">Whether to always add itself in the seed selection page.</param>
/// <param name="Tag">The attributes of the plant.</param>
/// <param name="Fusions">The ingredients necessary to create this plant.</param>
#pragma warning disable CA1710
public sealed record PlantData(int Id, bool AddSeedSlot = false, Tag Tag = default, params Fusions Fusions) : Interface
#pragma warning restore CA1710
{
    /// <summary>Contains all the assets.</summary>
    static readonly Dictionary<Assembly, IReadOnlyList<Object>> s_assets = [];

    /// <summary>The language fonts.</summary>
    static readonly Lazy<IReadOnlyDictionary<string, TMP_FontAsset>?> s_languageFonts = new(LanguageFonts);

    /// <summary>Contains the registered callbacks.</summary>
    readonly Dictionary<string, Action<GameObject>> _callbacks = new(StringComparer.Ordinal);

    /// <inheritdoc />
    public PlantData(int id, params Fusions fusions)
        : this(id, false, default, fusions) { }

    /// <inheritdoc />
    public PlantData(int id, Tag tag, params Fusions fusions)
        : this(id, false, tag, fusions) { }

    /// <summary>Contains callbacks for registration.</summary>
    /// <param name="name">The name of the game object.</param>
    public Action<GameObject> this[string name]
    {
        get => _callbacks[name];
        init => _callbacks[name] = value;
    }

    /// <summary>Gets the current language.</summary>
    public static string? Language => MelonPreferences.GetEntryValue<string?>("PvZ_Fusion_Translator", nameof(Language));

    /// <summary>Gets the font.</summary>
    /// <returns>The font.</returns>
    // ReSharper disable once ReturnTypeCanBeEnumerable.Global
    public static TMP_FontAsset? LanguageFont => s_languageFonts.Value?.GetValueOrDefault(Language ?? "");

    /// <inheritdoc />
    int IReadOnlyCollection<KeyValuePair<string, Action<GameObject>>>.Count => _callbacks.Count;

    /// <inheritdoc />
    IEnumerable<string> Interface.Keys => _callbacks.Keys;

    /// <inheritdoc />
    IEnumerable<Action<GameObject>> Interface.Values => _callbacks.Values;

    /// <summary>Gets or sets whether to stop this plant from being used in Adventure mode.</summary>
    public bool NoAdventure { get; init; }

    /// <summary>Gets or sets the damage from the plant.</summary>
    /// <remarks><para>In older versions: <c>attackDamage</c></para></remarks>
    public required int Damage { get; init; }

    /// <summary>Gets or sets the value that corresponds to <see cref="Plant.attributeCount"/>.</summary>
    public int AttributeCount { get; [UsedImplicitly] init; }

    /// <summary>Gets or sets the maximum health of the plant.</summary>
    /// <remarks><para>In older versions: <c>field_Public_Int32_0</c></para></remarks>
    public int Health { get; [UsedImplicitly] init; } = 300;

    /// <summary>Gets or sets the price in Sun for the card that places this plant.</summary>
    /// <remarks><para>In older versions: <c>field_Public_Int32_1</c></para></remarks>
    public int Price { get; [UsedImplicitly] init; } = 1000;

    /// <summary>Gets or sets the rate of attack.</summary>
    /// <remarks><para>In older versions: <c>field_Public_Single_0</c></para></remarks>
    public float AttackInterval { get; [UsedImplicitly] init; } = 1;

    /// <summary>Gets or sets the cooldown for the card that places this plant.</summary>
    /// <remarks><para>In older versions: <c>field_Public_Single_2</c></para></remarks>
    public float Cooldown { get; [UsedImplicitly] init; } = 60;

    /// <summary>Gets or sets the rate of production.</summary>
    /// <remarks><para>In older versions: <c>field_Public_Single_1</c></para></remarks>
    public float ProductionInterval { get; [UsedImplicitly] init; } = 1;

    /// <summary>Gets or sets the prefix of all game object names to trim out.</summary>
    public string? Prefix { get; init; }

    /// <summary>The id of this plant.</summary>
    /// <remarks><para>In older versions: <c>field_Public_PlantType_0</c></para></remarks>
    public PlantType Type => (PlantType)Id;
#if LEGACY
    /// <summary>Converts this instance to the <see cref="PlantDataLoader.PlantData_"/>.</summary>
    /// <param name="data">The instance to convert.</param>
    /// <returns>The converted <see cref="PlantDataLoader.PlantData_"/>.</returns>
    public static explicit operator PlantDataLoader.PlantData_(PlantData data) =>
        new()
        {
            field_Public_PlantType_0 = data.Type,
            field_Public_Int32_0 = data.Health,
            field_Public_Int32_1 = data.Price,
            field_Public_Single_0 = data.AttackInterval,
            field_Public_Single_1 = data.ProductionInterval,
            field_Public_Single_2 = data.Cooldown,
            attackDamage = data.Damage,
        };
#else
    /// <summary>Converts this instance to the <see cref="PlantDataManager.PlantData"/>.</summary>
    /// <param name="data">The instance to convert.</param>
    /// <returns>The converted <see cref="PlantDataManager.PlantData"/>.</returns>
    public static explicit operator PlantDataManager.PlantData(PlantData data) =>
        new()
        {
            cost = data.Price,
            cd = data.Cooldown,
            maxHealth = data.Health,
            thePlantType = data.Type,
            attackDamage = data.Damage,
            attackInterval = data.AttackInterval,
            produceInterval = data.ProductionInterval,
        };
#endif
    /// <summary>Gets the embedded assets from the plugin.</summary>
    /// <typeparam name="TPlugin">The plugin whose assembly contains assets.</typeparam>
    /// <returns>The list of assets from <typeparamref name="TPlugin"/>.</returns>
    // ReSharper disable once ReturnTypeCanBeEnumerable.Global
    public static IReadOnlyList<Object> GetAssets<TPlugin>()
        where TPlugin : Localizable<TPlugin> =>
        s_assets.GetOrCreate(
            typeof(TPlugin).Assembly,
            _ => Il2CppAssetBundleManager.LoadFromMemory(GetEmbeddedBundle<TPlugin>()).LoadAllAssets()
        );

    /// <inheritdoc />
    public bool ContainsKey(string key) => _callbacks.ContainsKey(key);

    /// <inheritdoc />
    public bool TryGetValue(string key, [MaybeNullWhen(false)] out Action<GameObject> value) =>
        _callbacks.TryGetValue(key, out value);

    /// <inheritdoc />
    public IEnumerator<KeyValuePair<string, Action<GameObject>>> GetEnumerator() => _callbacks.GetEnumerator();

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>Gets the embedded bundle.</summary>
    /// <exception cref="InvalidOperationException">
    /// The assembly that the type parameter <typeparamref name="TPlugin"/> comes
    /// from does not contain the expected bundle as an embedded resource.
    /// </exception>
    /// <typeparam name="TPlugin">The type of plugin to get the bundle from.</typeparam>
    /// <returns>The embedded bundle.</returns>
    static byte[] GetEmbeddedBundle<TPlugin>() =>
        $"{typeof(TPlugin).Assembly.GetName().Name}.bundle".Debug() is var name &&
        typeof(TPlugin).GetManifestResource<byte[]>(name) is { } bytes
            ? bytes
            : throw new InvalidOperationException(
                $"This assembly does not contain the following required file as an embedded resource: {name}"
            );

    /// <summary>Gets the language fonts.</summary>
    /// <returns>The language fonts.</returns>
    static IReadOnlyDictionary<string, TMP_FontAsset>? LanguageFonts() =>
        MelonAssembly.LoadedAssemblies.Select(x => x.Assembly)
           .FirstOrDefault(x => x.GetName().Name is "PvZ_Fusion_Translator")
          ?.GetType("PvZ_Fusion_Translator.AssetStore.FontStore", false)
          ?.GetField("fontAssetDict", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
          ?.GetValue(null) as IReadOnlyDictionary<string, TMP_FontAsset>;
}
