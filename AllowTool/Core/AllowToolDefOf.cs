using RimWorld;
using Verse;

namespace AllowTool.Core
{
  /// <summary>
  /// Compile-time definition bindings for AllowTool custom XML definitions.
  /// </summary>
  [DefOf]
  public static class AllowToolDefOf
  {
    /// <summary>Designation applied to items marked for urgent hauling.</summary>
    public static DesignationDef HaulUrgentlyDesignation = null!;

    /// <summary>Designation applied to downed pawns marked to be finished off.</summary>
    public static DesignationDef FinishOffDesignation = null!;

    /// <summary>High-priority urgent hauling work type (Haul+).</summary>
    public static WorkTypeDef HaulingUrgent = null!;

    /// <summary>Finish Off work type (Finish).</summary>
    public static WorkTypeDef FinishingOff = null!;

    /// <summary>Job definition for executing the Finish Off melee strike.</summary>
    public static JobDef FinishOffPawn = null!;

    /// <summary>Effecter combining WeaponGlint mote and metallic hit sound.</summary>
    public static EffecterDef EffecterWeaponGlint = null!;

    /// <summary>KeyBinding for Allow designator.</summary>
    public static KeyBindingDef AllowTool_DesignatorAllow = null!;

    /// <summary>KeyBinding for Forbid designator.</summary>
    public static KeyBindingDef AllowTool_DesignatorForbid = null!;

    /// <summary>KeyBinding for Allow Everything command.</summary>
    public static KeyBindingDef AllowTool_DesignatorAllowAll = null!;

    /// <summary>KeyBinding for Select Similar designator.</summary>
    public static KeyBindingDef AllowTool_DesignatorSelectSimilar = null!;

    /// <summary>KeyBinding for Haul Urgently designator.</summary>
    public static KeyBindingDef AllowTool_DesignatorHaulUrgently = null!;

    /// <summary>KeyBinding for Finish Off designator.</summary>
    public static KeyBindingDef AllowTool_DesignatorFinishOff = null!;

    /// <summary>KeyBinding for Harvest Fully Grown designator.</summary>
    public static KeyBindingDef AllowTool_DesignatorHarvestFullyGrown = null!;

    /// <summary>KeyBinding for Strip Mine designator.</summary>
    public static KeyBindingDef AllowTool_DesignatorStripMine = null!;

    /// <summary>KeyBinding for the Context Action hotkey (=).</summary>
    public static KeyBindingDef AllowTool_ToolContextMenuAction = null!;

    /// <summary>Vanilla Orders designation category.</summary>
    public static DesignationCategoryDef Orders = null!;

    /// <summary>Vanilla Work main button.</summary>
    public static MainButtonDef Work = null!;

    static AllowToolDefOf()
    {
      DefOfHelper.EnsureInitializedInCtor(typeof(AllowToolDefOf));
    }
  }
}
