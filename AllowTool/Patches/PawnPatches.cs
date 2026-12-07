using AllowTool.Combat;
using AllowTool.Core;
using HarmonyLib;
using RimWorld;
using Verse;

namespace AllowTool.Patches
{
  /// <summary>
  /// Harmony patches on <see cref="Pawn"/> for attaching the Drafted Hunt gizmo
  /// and unforbidding prey killed by Drafted Hunt colonists.
  /// </summary>
  [HarmonyPatch(typeof(Pawn))]
  public static class PawnPatches
  {
    [HarmonyPostfix]
    [HarmonyPatch(nameof(Pawn.GetGizmos))]
    public static void GetGizmos_Postfix(
      Pawn __instance,
      ref IEnumerable<Gizmo> __result)
    {
      Gizmo? draftedHunt = DraftedHuntGizmoProvider.CreateGizmoFor(__instance);
      if (draftedHunt == null)
      {
        return;
      }

      __result = AppendGizmo(__result, draftedHunt);
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(Pawn.Kill))]
    public static void Kill_Postfix(Pawn __instance, DamageInfo? dinfo)
    {
      if (!AllowToolMod.SettingsData.DraftedHuntUnforbidPrey)
      {
        return;
      }
      if (!__instance.IsAnimal || __instance.Corpse == null)
      {
        return;
      }
      if (dinfo?.Instigator is not Pawn killer || !killer.Drafted || killer.Map == null)
      {
        return;
      }

      AllowToolMapComponent? comp = killer.Map.GetComponent<AllowToolMapComponent>();
      if (comp != null && comp.DraftedHunt.IsEnabled(killer))
      {
        ForbidUtility.SetForbidden(__instance.Corpse, false, warnOnFail: false);
      }
    }

    private static IEnumerable<Gizmo> AppendGizmo(IEnumerable<Gizmo> source, Gizmo extra)
    {
      foreach (Gizmo existing in source)
      {
        yield return existing;
      }
      yield return extra;
    }
  }
}
