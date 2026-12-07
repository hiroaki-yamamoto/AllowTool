using RimWorld;
using Verse;

namespace AllowTool.Core
{
  /// <summary>
  /// Immutable metadata descriptor for an AllowTool Architect designator.
  /// </summary>
  public sealed class ToolDescriptor
  {
    /// <summary>Gets the stable settings identifier.</summary>
    public string Id { get; }

    /// <summary>Gets the concrete <see cref="Designator"/> CLR type.</summary>
    public Type DesignatorType { get; }

    /// <summary>Gets the localization key for the tool's display label.</summary>
    public string LabelKey { get; }

    /// <summary>Gets the resolver for the tool's hotkey <see cref="KeyBindingDef"/>.</summary>
    public Func<KeyBindingDef?> HotkeyResolver { get; }

    /// <summary>Gets the factory constructing an instance of the tool.</summary>
    public Func<Designator> Factory { get; }

    /// <summary>
    /// Initializes a new <see cref="ToolDescriptor"/>.
    /// </summary>
    public ToolDescriptor(
      string id,
      Type designatorType,
      string labelKey,
      Func<KeyBindingDef?> hotkeyResolver,
      Func<Designator> factory)
    {
      Id = id;
      DesignatorType = designatorType;
      LabelKey = labelKey;
      HotkeyResolver = hotkeyResolver;
      Factory = factory;
    }
  }

  /// <summary>
  /// Immutable metadata descriptor for a toggleable context menu provider.
  /// </summary>
  public sealed class ContextProviderDescriptor
  {
    /// <summary>Gets the stable settings identifier.</summary>
    public string Id { get; }

    /// <summary>Gets the localization key for the provider name.</summary>
    public string LabelKey { get; }

    /// <summary>Gets the target <see cref="Designator"/> CLR type.</summary>
    public Type DesignatorType { get; }

    /// <summary>
    /// Initializes a new <see cref="ContextProviderDescriptor"/>.
    /// </summary>
    public ContextProviderDescriptor(string id, string labelKey, Type designatorType)
    {
      Id = id;
      LabelKey = labelKey;
      DesignatorType = designatorType;
    }
  }

  /// <summary>
  /// Immutable metadata descriptor for an injected reverse designator.
  /// </summary>
  public sealed class ReverseDesignatorDescriptor
  {
    /// <summary>Gets the stable settings identifier.</summary>
    public string Id { get; }

    /// <summary>Gets the localization key for the reverse designator name.</summary>
    public string LabelKey { get; }

    /// <summary>Gets the factory producing the reverse designator instance.</summary>
    public Func<Designator> Factory { get; }

    /// <summary>
    /// Initializes a new <see cref="ReverseDesignatorDescriptor"/>.
    /// </summary>
    public ReverseDesignatorDescriptor(
      string id,
      string labelKey,
      Func<Designator> factory)
    {
      Id = id;
      LabelKey = labelKey;
      Factory = factory;
    }
  }

  /// <summary>
  /// Strongly-typed compile-time registry of all AllowTool tools, context menu
  /// providers, and reverse designators without runtime reflection.
  /// </summary>
  public static class ToolRegistry
  {
    private static readonly IReadOnlyList<ToolDescriptor> _tools = new[]
    {
      new ToolDescriptor(
        "Allow",
        typeof(Designators.Designator_Allow),
        "AllowTool_Tool_Allow",
        () => AllowToolDefOf.AllowTool_DesignatorAllow,
        () => new Designators.Designator_Allow()),
      new ToolDescriptor(
        "Forbid",
        typeof(Designators.Designator_Forbid),
        "AllowTool_Tool_Forbid",
        () => AllowToolDefOf.AllowTool_DesignatorForbid,
        () => new Designators.Designator_Forbid()),
      new ToolDescriptor(
        "AllowAll",
        typeof(Designators.Designator_AllowAll),
        "AllowTool_Tool_AllowAll",
        () => AllowToolDefOf.AllowTool_DesignatorAllowAll,
        () => new Designators.Designator_AllowAll()),
      new ToolDescriptor(
        "SelectSimilar",
        typeof(Designators.Designator_SelectSimilar),
        "AllowTool_Tool_SelectSimilar",
        () => AllowToolDefOf.AllowTool_DesignatorSelectSimilar,
        () => new Designators.Designator_SelectSimilar()),
      new ToolDescriptor(
        "HaulUrgently",
        typeof(Designators.Designator_HaulUrgently),
        "AllowTool_Tool_HaulUrgently",
        () => AllowToolDefOf.AllowTool_DesignatorHaulUrgently,
        () => new Designators.Designator_HaulUrgently()),
      new ToolDescriptor(
        "FinishOff",
        typeof(Designators.Designator_FinishOff),
        "AllowTool_Tool_FinishOff",
        () => AllowToolDefOf.AllowTool_DesignatorFinishOff,
        () => new Designators.Designator_FinishOff()),
      new ToolDescriptor(
        "HarvestFullyGrown",
        typeof(Designators.Designator_HarvestFullyGrown),
        "AllowTool_Tool_HarvestFullyGrown",
        () => AllowToolDefOf.AllowTool_DesignatorHarvestFullyGrown,
        () => new Designators.Designator_HarvestFullyGrown()),
      new ToolDescriptor(
        "StripMine",
        typeof(Designators.Designator_StripMine),
        "AllowTool_Tool_StripMine",
        () => AllowToolDefOf.AllowTool_DesignatorStripMine,
        () => new Designators.Designator_StripMine())
    };

    private static readonly IReadOnlyList<ContextProviderDescriptor> _contextProviders = new[]
    {
      new ContextProviderDescriptor("Context_Allow", "AllowTool_Provider_Allow", typeof(Designators.Designator_Allow)),
      new ContextProviderDescriptor("Context_Forbid", "AllowTool_Provider_Forbid", typeof(Designators.Designator_Forbid)),
      new ContextProviderDescriptor("Context_SelectSimilar", "AllowTool_Provider_SelectSimilar", typeof(Designators.Designator_SelectSimilar)),
      new ContextProviderDescriptor("Context_HaulUrgently", "AllowTool_Provider_HaulUrgently", typeof(Designators.Designator_HaulUrgently)),
      new ContextProviderDescriptor("Context_FinishOff", "AllowTool_Provider_FinishOff", typeof(Designators.Designator_FinishOff)),
      new ContextProviderDescriptor("Context_HarvestFullyGrown", "AllowTool_Provider_HarvestFullyGrown", typeof(Designators.Designator_HarvestFullyGrown)),
      new ContextProviderDescriptor("Context_Mine", "AllowTool_Provider_Mine", typeof(Designator_Mine)),
      new ContextProviderDescriptor("Context_Haul", "AllowTool_Provider_Haul", typeof(Designator_Haul)),
      new ContextProviderDescriptor("Context_Strip", "AllowTool_Provider_Strip", typeof(Designator_Strip)),
      new ContextProviderDescriptor("Context_PlantsHarvest", "AllowTool_Provider_PlantsHarvest", typeof(Designator_PlantsHarvest)),
      new ContextProviderDescriptor("Context_PlantsHarvestWood", "AllowTool_Provider_PlantsHarvestWood", typeof(Designator_PlantsHarvestWood)),
      new ContextProviderDescriptor("Context_PlantsCut", "AllowTool_Provider_PlantsCut", typeof(Designator_PlantsCut)),
      new ContextProviderDescriptor("Context_Hunt", "AllowTool_Provider_Hunt", typeof(Designator_Hunt)),
      new ContextProviderDescriptor("Context_Cancel", "AllowTool_Provider_Cancel", typeof(Designator_Cancel))
    };

    private static readonly IReadOnlyList<ReverseDesignatorDescriptor> _reverseDesignators = new[]
    {
      new ReverseDesignatorDescriptor(
        "ReverseSelectSimilar",
        "AllowTool_Reverse_SelectSimilar",
        () => new Designators.Designator_SelectSimilar()),
      new ReverseDesignatorDescriptor(
        "ReverseHaulUrgently",
        "AllowTool_Reverse_HaulUrgently",
        () => new Designators.Designator_HaulUrgently()),
      new ReverseDesignatorDescriptor(
        "ReverseFinishOff",
        "AllowTool_Reverse_FinishOff",
        () => new Designators.Designator_FinishOff()),
      new ReverseDesignatorDescriptor(
        "ReverseHarvestFullyGrown",
        "AllowTool_Reverse_HarvestFullyGrown",
        () => new Designators.Designator_HarvestFullyGrown())
    };

    private static readonly Dictionary<Type, string> _toolIdByType = BuildToolIdMap();
    private static readonly Dictionary<Type, string> _providerIdByType = BuildProviderIdMap();

    /// <summary>Gets all registered custom AllowTool tools.</summary>
    public static IReadOnlyList<ToolDescriptor> Tools => _tools;

    /// <summary>Gets all registered toggleable context menu providers.</summary>
    public static IReadOnlyList<ContextProviderDescriptor> ContextProviders => _contextProviders;

    /// <summary>Gets all registered reverse designators.</summary>
    public static IReadOnlyList<ReverseDesignatorDescriptor> ReverseDesignators => _reverseDesignators;

    /// <summary>
    /// Looks up the settings tool identifier for a designator CLR type.
    /// </summary>
    public static bool TryGetToolId(Type designatorType, out string toolId)
    {
      return _toolIdByType.TryGetValue(designatorType, out toolId!);
    }

    /// <summary>
    /// Looks up the context provider identifier for a designator CLR type.
    /// </summary>
    public static bool TryGetProviderId(Type designatorType, out string providerId)
    {
      return _providerIdByType.TryGetValue(designatorType, out providerId!);
    }

    /// <summary>
    /// Finds an active Orders <see cref="Designator"/> instance of <typeparamref name="T"/>.
    /// </summary>
    public static T? FindOrdersDesignator<T>() where T : Designator
    {
      return FindOrdersDesignator(typeof(T)) as T;
    }

    /// <summary>
    /// Finds an active Orders <see cref="Designator"/> matching <paramref name="designatorType"/>.
    /// </summary>
    /// <param name="designatorType">Exact designator CLR type to locate.</param>
    /// <returns>Matching Orders designator instance, or <c>null</c> if not found.</returns>
    public static Designator? FindOrdersDesignator(Type? designatorType)
    {
      DesignationCategoryDef? orders = AllowToolDefOf.Orders;
      if (orders == null || designatorType == null)
      {
        return null;
      }

      List<Designator> all = orders.AllResolvedDesignators;
      for (int i = 0; i < all.Count; i++)
      {
        if (all[i].GetType() == designatorType)
        {
          return all[i];
        }
      }
      return null;
    }

    private static Dictionary<Type, string> BuildToolIdMap()
    {
      var map = new Dictionary<Type, string>(_tools.Count);
      for (int i = 0; i < _tools.Count; i++)
      {
        map[_tools[i].DesignatorType] = _tools[i].Id;
      }
      return map;
    }

    private static Dictionary<Type, string> BuildProviderIdMap()
    {
      var map = new Dictionary<Type, string>(_contextProviders.Count);
      for (int i = 0; i < _contextProviders.Count; i++)
      {
        map[_contextProviders[i].DesignatorType] = _contextProviders[i].Id;
      }
      return map;
    }
  }
}
