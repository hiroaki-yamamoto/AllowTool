using System.Collections.Generic;
using AllowTool.Core;
using RimWorld;
using Verse;

namespace AllowTool.Combat
{
  /// <summary>
  /// Provides the Drafted Hunt toggle Gizmo and its right-click configuration menu
  /// for drafted colonists.
  /// </summary>
  public static class DraftedHuntGizmoProvider
  {
    /// <summary>
    /// Creates a Drafted Hunt <see cref="Command_Toggle"/> for <paramref name="pawn"/>
    /// if eligible, or returns <c>null</c>.
    /// </summary>
    public static Gizmo? CreateGizmoFor(Pawn pawn)
    {
      if (!AllowToolMod.SettingsData.EnableDraftedHunt)
      {
        return null;
      }
      if (!pawn.IsColonistPlayerControlled || !pawn.Drafted || pawn.Map == null)
      {
        return null;
      }
      if (pawn.WorkTagIsDisabled(WorkTags.Violent))
      {
        return null;
      }

      AllowToolMapComponent? comp = pawn.Map.GetComponent<AllowToolMapComponent>();
      if (comp == null)
      {
        return null;
      }

      return new Command_DraftedHunt(pawn, comp.DraftedHunt);
    }

    private sealed class Command_DraftedHunt : Command_Toggle
    {
      public Command_DraftedHunt(Pawn pawn, DraftedHuntTracker tracker)
      {
        defaultLabel = "AllowTool_DraftedHunt_Label".Translate();
        defaultDesc = "AllowTool_DraftedHunt_Desc".Translate();
        icon = AllowToolTextures.DraftedHunt;
        turnOnSound = SoundDefOf.Checkbox_TurnedOn;
        turnOffSound = SoundDefOf.Checkbox_TurnedOff;
        isActive = () => tracker.IsEnabled(pawn);
        toggleAction = () => tracker.SetEnabled(pawn, !tracker.IsEnabled(pawn));
      }

      public override IEnumerable<FloatMenuOption> RightClickFloatMenuOptions
      {
        get
        {
          var settings = AllowToolMod.SettingsData;
          yield return FloatMenuOption.CheckboxLabeled(
            "AllowTool_DraftedHunt_FinishDowned".Translate(),
            () =>
            {
              settings.DraftedHuntFinishDowned = !settings.DraftedHuntFinishDowned;
              AllowToolMod.WriteCurrentSettings();
            },
            settings.DraftedHuntFinishDowned);

          yield return FloatMenuOption.CheckboxLabeled(
            "AllowTool_DraftedHunt_DesignatedOnly".Translate(),
            () =>
            {
              settings.DraftedHuntDesignatedOnly = !settings.DraftedHuntDesignatedOnly;
              AllowToolMod.WriteCurrentSettings();
            },
            settings.DraftedHuntDesignatedOnly);

          yield return FloatMenuOption.CheckboxLabeled(
            "AllowTool_DraftedHunt_UnforbidPrey".Translate(),
            () =>
            {
              settings.DraftedHuntUnforbidPrey = !settings.DraftedHuntUnforbidPrey;
              AllowToolMod.WriteCurrentSettings();
            },
            settings.DraftedHuntUnforbidPrey);
        }
      }
    }
  }
}
