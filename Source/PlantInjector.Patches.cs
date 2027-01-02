// SPDX-License-Identifier: MPL-2.0
namespace Metachromasia;
#pragma warning disable CA1707
public abstract partial class PlantInjector<TPlugin, TPlant, TBullet> // ReSharper disable InconsistentNaming
{
#if !LEGACY
    /// <summary>Sets the card level.</summary>
    /// <param name="plant">The plant type to check.</param>
    /// <param name="result">The resulting value to assign to.</param>
    /// <param name="value">The value to assign the parameter <paramref name="result"/> to.</param>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static void MatchCard(PlantType plant, ref CardLevel result, CardLevel value = CardLevel.Red) =>
        _ = Plant.Type == plant && (result = value) is var _;
#endif
    /// <summary>Sets whether the plant type matches.</summary>
    /// <param name="__0">The plant to check.</param>
    /// <param name="__result">The resulting value to assign to.</param>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static void MatchThisPlant(Plant __0, ref bool __result) =>
        MatchThisPlantType(__0.thePlantType, ref __result);

    /// <summary>Sets whether the plant type matches.</summary>
    /// <param name="__0">The plant type to check.</param>
    /// <param name="__result">The resulting value to assign to.</param>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static void MatchThisPlantType(PlantType __0, ref bool __result) =>
        _ = __0 == Plant.Type && (__result = true);

    /// <summary>Determines whether both the zombie and the plant share the same row.</summary>
    /// <param name="__instance">The zombie.</param>
    /// <param name="__0">The plant.</param>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static bool ArgCollidesTPlant<TZombie>(Object __instance, Object __0)
        where TZombie : Zombie =>
        __instance &&
        __instance.TryCast<TZombie>() is { theZombieRow: var zombieRow } &&
        __0 &&
        __0.GetComponent<TPlant>() is { thePlantRow: var plantRow } plant &&
        Matches(plant) &&
        plantRow == zombieRow;

    /// <summary>Determines whether the object is the plant.</summary>
    /// <typeparam name="T">The type of instance.</typeparam>
    /// <param name="__instance">The instance.</param>
    /// <param name="__0">The object to test.</param>
    /// <returns></returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static bool IsAnyThenTPlant<T>(T __instance, Object __0) => IsTPlant(__0);

    /// <summary>Determines whether the zombie is of a certain type, and the plant represents this class.</summary>
    /// <typeparam name="TZombie">The type of zombie.</typeparam>
    /// <param name="__instance">The zombie to check for its type.</param>
    /// <param name="__0">The plant to check.</param>
    /// <returns>Whether both parameters match.</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static bool IsTThenTPlant<TZombie>(Object __instance, Object __0)
        where TZombie : Zombie =>
        __instance && __instance.TryCast<TZombie>() is not null && IsTPlant(__0);

    /// <summary>Determines whether the zombie is of a certain type, and the plant represents this class.</summary>
    /// <typeparam name="TZombie">The type of zombie.</typeparam>
    /// <typeparam name="T">The type of second parameter.</typeparam>
    /// <param name="__instance">The zombie to check for its type.</param>
    /// <param name="__result">The unused parameter.</param>
    /// <param name="__0">The plant to check.</param>
    /// <returns>Whether both parameters match.</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static bool IsTThenAnyThenTPlant<TZombie, T>(Object __instance, T __result, Object __0)
        where TZombie : Zombie =>
        __instance && __instance.TryCast<TZombie>() is not null && IsTPlant(__0);

    /// <summary>Determines whether the bullet represents this class.</summary>
    /// <param name="__instance">The bullet to check for its type.</param>
    /// <returns>Whether the parameter <paramref name="__instance"/> is this class' bullet.</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static bool IsTBullet(Object __instance) =>
        __instance && __instance.TryCast<TBullet>() is { } bullet && Matches(bullet);

    /// <summary>Determines whether the plant represents this class.</summary>
    /// <param name="__instance">The plant to check for its type.</param>
    /// <returns>Whether the parameter <paramref name="__instance"/> is this class' plant.</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static bool IsTPlant(Object __instance) =>
        __instance && __instance.TryCast<TPlant>() is { } plant && Matches(plant);

    /// <inheritdoc cref="Localizable{TPlugin}.Postfix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Postfix(
        Expression<Func<TPlant, Action>> target,
        HarmonySignatures.ActPatch<TPlant> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTPlant);
#if !LEGACY
    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Postfix(HarmonySignatures.ActTakeDamage<TPlant> impl, [CallerLineNumber] int line = 0) =>
        Fix((Plant plant) => plant.TakeDamage, impl, line, IsTPlant);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> PostfixZombies(
        HarmonySignatures.ActTakeDamage<Zombie> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix((Zombie zombie) => zombie.TakeDamage, impl, line, null, nameof(Postfix));
#endif
    /// <inheritdoc cref="Localizable{TPlugin}.Postfix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Postfix<T>(
        Expression<Func<TBullet, Action<T>>> target,
        HarmonySignatures.ActPatch<TBullet, T> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTBullet);

    /// <inheritdoc cref="Localizable{TPlugin}.Postfix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Postfix<T>(
        Expression<Func<TPlant, Action<T>>> target,
        HarmonySignatures.ActPatch<TPlant, T> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTPlant);

    /// <inheritdoc cref="Localizable{TPlugin}.Postfix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Postfix<T1, T2>(
        Expression<Func<TPlant, Action<T1, T2>>> target,
        HarmonySignatures.ActPatch<TPlant, T1, T2> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTPlant);

    /// <inheritdoc cref="Localizable{TPlugin}.Postfix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Postfix<TResult>(
        Expression<Func<TPlant, Func<TResult>>> target,
        HarmonySignatures.ActWithRetPatch<TPlant, TResult> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTPlant);

    /// <inheritdoc cref="Localizable{TPlugin}.Postfix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Postfix<TZombie>(
        Expression<Func<TZombie, Action<Plant>>> target,
        HarmonySignatures.ActPatch<TZombie, TPlant> impl,
        [CallerLineNumber] int line = 0
    )
        where TZombie : Zombie =>
        Fix(target, impl, line, IsTThenTPlant<TZombie>);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix(
        Expression<Func<TBullet, Action>> target,
        HarmonySignatures.ActPatch<TBullet> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTBullet);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix(
        Expression<Func<TPlant, Action>> target,
        HarmonySignatures.PredPatch<TPlant> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTPlant);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix(
        Expression<Func<TPlant, Action>> target,
        HarmonySignatures.ActPatch<TPlant> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTPlant);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix(
        Expression<Func<TBullet, Action<Zombie>>> target,
        HarmonySignatures.ActPatch<TBullet, Zombie> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTBullet);
#if !LEGACY
    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix(HarmonySignatures.ActTakeDamage<TPlant> impl, [CallerLineNumber] int line = 0) =>
        Fix((Plant plant) => plant.TakeDamage, impl, line, IsTPlant);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix(HarmonySignatures.PredTakeDamage<TPlant> impl, [CallerLineNumber] int line = 0) =>
        Fix((Plant plant) => plant.TakeDamage, impl, line, IsTPlant);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> PrefixZombies(
        HarmonySignatures.ActTakeDamage<Zombie> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix((Zombie zombie) => zombie.TakeDamage, impl, line, null, nameof(Prefix));

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> PrefixZombies(
        HarmonySignatures.PredTakeDamage<Zombie> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix((Zombie zombie) => zombie.TakeDamage, impl, line, null, nameof(Prefix));
#endif
    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix<TZombie>(
        Expression<Func<TZombie, Action<Collider2D>>> target,
        HarmonySignatures.ActPatch<TZombie, Collider2D> impl,
        [CallerLineNumber] int line = 0
    )
        where TZombie : Zombie =>
        Fix(target, impl, line, ArgCollidesTPlant<TZombie>);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix<T>(
        Expression<Func<TBullet, Action<T>>> target,
        HarmonySignatures.ActPatch<TBullet, T> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTBullet);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix<T>(
        Expression<Func<TPlant, Action<T>>> target,
        HarmonySignatures.ActPatch<TPlant, T> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTPlant);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix<T>(
        Expression<Func<TPlant, Action<T>>> target,
        HarmonySignatures.PredPatch<TPlant, T> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTPlant);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix<T>(
        Expression<Func<T, Action<Plant>>> target,
        HarmonySignatures.ActPatch<T, TPlant> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsAnyThenTPlant<T>);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix<T1, T2>(
        Expression<Func<TBullet, Action<T1, T2>>> target,
        HarmonySignatures.ActPatch<TBullet, T1, T2> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTBullet);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix<T1, T2>(
        Expression<Func<TPlant, Action<T1, T2>>> target,
        HarmonySignatures.ActPatch<TPlant, T1, T2> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTPlant);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix<T1, T2>(
        Expression<Func<TPlant, Action<T1, T2>>> target,
        HarmonySignatures.PredPatch<TPlant, T1, T2> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTPlant);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix<T1, T2, T3>(
        Expression<Func<TPlant, Action<T1, T2, T3>>> target,
        HarmonySignatures.ActPatch<TPlant, T1, T2, T3> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTPlant);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix<T1, T2, T3, T4>(
        Expression<Func<TPlant, Action<T1, T2, T3, T4>>> target,
        HarmonySignatures.ActPatch<TPlant, T1, T2, T3, T4> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTPlant);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix<TResult>(
        Expression<Func<TPlant, Func<TResult>>> target,
        HarmonySignatures.ActWithRetPatch<TPlant, TResult> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTPlant);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix<TZombie, TResult>(
        Expression<Func<TZombie, Func<Plant, TResult>>> target,
        HarmonySignatures.ActWithRetPatch<TZombie, TResult, TPlant> impl,
        [CallerLineNumber] int line = 0
    )
        where TZombie : Zombie =>
        Fix(target, impl, line, IsTThenAnyThenTPlant<TZombie, TResult>);

    /// <inheritdoc cref="Localizable{TPlugin}.Prefix{TInstance}(Expression{Func{TInstance, Action}}, HarmonySignatures.ActPatch{TInstance}, int)"/>
    public static Func<Patch> Prefix<TResult, T1, T2>(
        Expression<Func<TPlant, Func<T1, T2, TResult>>> target,
        HarmonySignatures.ActWithRetPatch<TPlant, TResult, T1, T2> impl,
        [CallerLineNumber] int line = 0
    ) =>
        Fix(target, impl, line, IsTPlant);

    /// <summary>Gets the appropriate matcher.</summary>
    /// <exception cref="InvalidOperationException">
    /// The first parameter of the parameter <paramref name="d"/> is not handled.
    /// </exception>
    /// <param name="d">The type of signature to check.</param>
    /// <returns>The matcher.</returns>
    static Delegate GetMatcher(Delegate d) =>
        d.Method.GetParameters()[0].ParameterType switch
        {
            var x when x == typeof(Plant) => MatchThisPlant,
            var x when x == typeof(PlantType) => MatchThisPlantType,
            var x => throw new InvalidOperationException($"Unknown first parameter type: {x}"),
        };
}
