using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AllowTool.Core;
using AllowTool.Designators;
using AllowTool.Work;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace AllowTool.Patches
{
  /// <summary>
  /// Harmony patches for adding the Finish Off right-click order option on downed
  /// pawns and rendering the optional context menu watermark in FloatMenus.
  /// </summary>
  public static class FloatMenuPatches
  {
    private static readonly ConditionalWeakTable<FloatMenu, object> _watermarkedMenus =
      new ConditionalWeakTable<FloatMenu, object>();

    private static readonly object _marker = new object();

    [HarmonyPatch(typeof(FloatMenuMakerMap), nameof(FloatMenuMakerMap.GetOptions))]
    public static class FloatMenuMakerMap_GetOptions_Patch
    {
      [HarmonyPostfix]
      public static void Postfix(
        List<Pawn> selectedPawns,
        ref FloatMenuContext context,
        List<FloatMenuOption> __result)
      {
        if (selectedPawns == null || selectedPawns.Count != 1 ||
            context?.map == null || __result == null)
        {
          return;
        }

        Pawn colonist = selectedPawns[0];
        if (!colonist.IsColonistPlayerControlled ||
            colonist.Dead ||
            colonist.Downed ||
            colonist.WorkTagIsDisabled(WorkTags.Violent))
        {
          return;
        }

        if (!AllowToolMod.SettingsData.IsToolEnabled("FinishOff"))
        {
          return;
        }

        bool shiftHeld = Event.current?.shift == true ||
          Input.GetKey(KeyCode.LeftShift) ||
          Input.GetKey(KeyCode.RightShift);

        List<Pawn> clickedPawns = context.ClickedPawns;
        for (int i = 0; i < clickedPawns.Count; i++)
        {
          Pawn target = clickedPawns[i];
          if (target == colonist || !target.Spawned || target.Dead || !target.Downed)
          {
            continue;
          }

          FloatMenuOption option = BuildFinishOffOption(colonist, target, shiftHeld);
          __result.Add(option);
        }
      }

      private static FloatMenuOption BuildFinishOffOption(
        Pawn colonist,
        Pawn target,
        bool shiftHeld)
      {
        int minSkill = AllowToolMod.SettingsData.FinishOffMinMeleeSkill;
        if (!WorkGiver_FinishOff.HasRequiredMeleeSkill(colonist))
        {
          return new FloatMenuOption(
            "AllowTool_FloatMenu_FinishOff_LowSkill".Translate(
              target.LabelShortCap, minSkill),
            null);
        }

        bool hasDesignation = colonist.Map.designationManager.DesignationOn(
          target, AllowToolDefOf.FinishOffDesignation) != null;

        if (!hasDesignation &&
            !shiftHeld &&
            Designator_FinishOff.IsFriendlyOrColonyPawn(target))
        {
          return new FloatMenuOption(
            "AllowTool_FloatMenu_FinishOff_Friendly".Translate(target.LabelShortCap),
            null);
        }

        if (!colonist.CanReserveAndReach(
          target, PathEndMode.Touch, Danger.Deadly, ignoreOtherReservations: true))
        {
          return new FloatMenuOption(
            "AllowTool_FloatMenu_FinishOff_CannotReach".Translate(target.LabelShortCap),
            null);
        }

        return new FloatMenuOption(
          "AllowTool_FloatMenu_FinishOff".Translate(target.LabelShortCap),
          () =>
          {
            Job job = JobMaker.MakeJob(AllowToolDefOf.FinishOffPawn, target);
            colonist.jobs.TryTakeOrderedJob(job, JobTag.Misc);
          },
          MenuOptionPriority.High);
      }
    }

    [HarmonyPatch(typeof(FloatMenu), MethodType.Constructor, new[] { typeof(List<FloatMenuOption>), typeof(string), typeof(bool) })]
    public static class FloatMenu_Ctor_Patch
    {
      [HarmonyPostfix]
      public static void Postfix(FloatMenu __instance, List<FloatMenuOption> options)
      {
        if (options == null)
        {
          return;
        }
        for (int i = 0; i < options.Count; i++)
        {
          if (DesignatorPatches.IsAllowToolContextOption(options[i]))
          {
            _watermarkedMenus.Add(__instance, _marker);
            return;
          }
        }
      }
    }

    [HarmonyPatch(typeof(FloatMenu), nameof(FloatMenu.DoWindowContents))]
    public static class FloatMenu_DoWindowContents_Patch
    {
      [HarmonyPostfix]
      public static void Postfix(FloatMenu __instance, Rect rect)
      {
        if (!AllowToolMod.SettingsData.ShowContextMenuWatermark)
        {
          return;
        }
        if (!_watermarkedMenus.TryGetValue(__instance, out _))
        {
          return;
        }

        Color prev = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, 0.45f);
        var watermarkRect = new Rect(rect.xMax - 36f, rect.yMax - 36f, 32f, 32f);
        GUI.DrawTexture(watermarkRect, AllowToolTextures.ContextMenuWatermark);
        GUI.color = prev;
      }
    }
  }
}
