using AllowTool.Core;
using AllowTool.Logic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace AllowTool.Designators
{
  /// <summary>
  /// Designator selecting things matching the ThingDef and Stuff of currently
  /// selected template objects, with closest-first limit truncation and Alt bypass.
  /// </summary>
  public sealed class Designator_SelectSimilar : Designator_AllowToolBase
  {
    /// <inheritdoc />
    protected override string ToolId => "SelectSimilar";

    /// <inheritdoc />
    protected override Texture2D HighlightTexture =>
      AllowToolTextures.SelectSimilarHighlight;

    /// <summary>
    /// Initializes a new <see cref="Designator_SelectSimilar"/>.
    /// </summary>
    public Designator_SelectSimilar()
    {
      defaultLabel = "AllowTool_SelectSimilar_Label".Translate();
      defaultDesc = "AllowTool_SelectSimilar_Desc".Translate();
      icon = AllowToolTextures.SelectSimilar;
      hotKey = AllowToolDefOf.AllowTool_DesignatorSelectSimilar;
      soundSucceeded = SoundDefOf.ThingSelected;
    }

    /// <inheritdoc />
    protected override Func<IntVec3, bool> CreateHighlightCellPredicate()
    {
      HashSet<SelectionMatcher.ItemTemplateKey>? templateSet = CollectSelectedTemplateSet();
      return cell => CanDesignateCellWithTemplates(cell, templateSet);
    }

    /// <inheritdoc />
    public override AcceptanceReport CanDesignateCell(IntVec3 loc)
    {
      HashSet<SelectionMatcher.ItemTemplateKey>? templateSet = CollectSelectedTemplateSet();
      return CanDesignateCellWithTemplates(loc, templateSet);
    }

    private bool CanDesignateCellWithTemplates(
      IntVec3 loc,
      HashSet<SelectionMatcher.ItemTemplateKey>? templateSet)
    {
      if (!loc.InBounds(Map) || loc.Fogged(Map))
      {
        return false;
      }

      List<Thing> things = loc.GetThingList(Map);
      if (templateSet == null || templateSet.Count == 0)
      {
        for (int i = 0; i < things.Count; i++)
        {
          if (IsEligibleThing(things[i]))
          {
            return true;
          }
        }
        return false;
      }

      for (int i = 0; i < things.Count; i++)
      {
        Thing t = things[i];
        if (IsEligibleThing(t) && templateSet.Contains(CreateTemplateKey(t)))
        {
          return true;
        }
      }
      return false;
    }

    /// <inheritdoc />
    public override AcceptanceReport CanDesignateThing(Thing t) =>
      IsEligibleThing(t);

    /// <inheritdoc />
    public override void DesignateSingleCell(IntVec3 c)
    {
      // Handled by DesignateMultiCell for atomic selection & truncation.
    }

    /// <inheritdoc />
    public override void DesignateThing(Thing t)
    {
      if (!IsEligibleThing(t))
      {
        return;
      }
      Designator_SelectSimilar tool =
        ToolRegistry.FindOrdersDesignator<Designator_SelectSimilar>() ?? this;
      if (!Find.Selector.IsSelected(t))
      {
        Find.Selector.Select(t, playSound: true, forceDesignatorDeselect: false);
      }
      Find.DesignatorManager.Select(tool);
    }

    /// <inheritdoc />
    public override void DesignateMultiCell(IEnumerable<IntVec3> cells)
    {
      List<SelectionMatcher.ItemTemplateKey> templates = CollectSelectedTemplates();
      bool shiftHeld = ModifierKeys.IsShiftHeld();
      bool altHeld = ModifierKeys.IsAltHeld();

      var cellList = new List<IntVec3>();
      foreach (IntVec3 c in cells)
      {
        if (c.InBounds(Map) && !c.Fogged(Map))
        {
          cellList.Add(c);
        }
      }

      if (cellList.Count == 0)
      {
        return;
      }

      var seenIds = new HashSet<int>();
      var allEligible = new List<Thing>();
      for (int i = 0; i < cellList.Count; i++)
      {
        List<Thing> things = cellList[i].GetThingList(Map);
        for (int j = 0; j < things.Count; j++)
        {
          Thing t = things[j];
          if (IsEligibleThing(t) && seenIds.Add(t.thingIDNumber))
          {
            allEligible.Add(t);
          }
        }
      }

      if (allEligible.Count == 0)
      {
        SoundDefOf.Designate_Failed.PlayOneShotOnCamera(Map);
        return;
      }

      if (templates.Count == 0)
      {
        Thing picked = allEligible[0];
        Find.Selector.Select(picked, playSound: true, forceDesignatorDeselect: false);
        templates.Add(CreateTemplateKey(picked));
        if (cellList.Count == 1)
        {
          return;
        }
      }

      IntVec3 anchor = FindAnchorCell(cellList);
      ApplySelection(
        templates,
        allEligible,
        anchor,
        shiftHeld,
        altHeld,
        Map);
    }

    /// <inheritdoc />
    public override void DrawMouseAttachments()
    {
      if (!HasSelectedTemplate())
      {
        GenUI.DrawMouseAttachment(
          icon,
          "AllowTool_SelectSimilar_CursorNeedConstraint".Translate());
        return;
      }
      base.DrawMouseAttachments();
    }

    /// <summary>
    /// Returns <c>true</c> if at least one spawned selectable <see cref="Thing"/>
    /// is currently selected without allocating temporary collections.
    /// </summary>
    public static bool HasSelectedTemplate()
    {
      List<object> selected = Find.Selector.SelectedObjectsListForReading;
      for (int i = 0; i < selected.Count; i++)
      {
        if (selected[i] is Thing t && t.Spawned && t.def.selectable)
        {
          return true;
        }
      }
      return false;
    }

    /// <inheritdoc />
    public override string LabelCapReverseDesignating(Thing t) =>
      "AllowTool_Reverse_SelectSimilar_Label".Translate();

    /// <inheritdoc />
    public override string DescReverseDesignating(Thing t) =>
      "AllowTool_Reverse_SelectSimilar_Desc".Translate();

    /// <inheritdoc />
    public override Texture2D IconReverseDesignating(
      Thing t,
      out float angle,
      out Vector2 offset)
    {
      angle = 0f;
      offset = Vector2.zero;
      return AllowToolTextures.SelectSimilar;
    }

    /// <summary>
    /// Collects template keys from currently selected map things.
    /// </summary>
    public static List<SelectionMatcher.ItemTemplateKey> CollectSelectedTemplates()
    {
      HashSet<SelectionMatcher.ItemTemplateKey>? set = CollectSelectedTemplateSet();
      return set == null
        ? new List<SelectionMatcher.ItemTemplateKey>()
        : new List<SelectionMatcher.ItemTemplateKey>(set);
    }

    private static HashSet<SelectionMatcher.ItemTemplateKey>? CollectSelectedTemplateSet()
    {
      List<object> selected = Find.Selector.SelectedObjectsListForReading;
      HashSet<SelectionMatcher.ItemTemplateKey>? seen = null;
      for (int i = 0; i < selected.Count; i++)
      {
        if (selected[i] is Thing t && t.Spawned && t.def.selectable)
        {
          seen ??= new HashSet<SelectionMatcher.ItemTemplateKey>();
          seen.Add(CreateTemplateKey(t));
        }
      }
      return seen;
    }

    /// <summary>
    /// Creates a <see cref="SelectionMatcher.ItemTemplateKey"/> for <paramref name="t"/>.
    /// </summary>
    public static SelectionMatcher.ItemTemplateKey CreateTemplateKey(Thing t)
    {
      return new SelectionMatcher.ItemTemplateKey(t.def.defName, t.Stuff?.defName);
    }

    /// <summary>
    /// Selects all eligible things in <paramref name="candidates"/> matching
    /// <paramref name="templates"/> while respecting selection limits.
    /// </summary>
    public static void ApplySelection(
      IReadOnlyCollection<SelectionMatcher.ItemTemplateKey> templates,
      IReadOnlyList<Thing> candidates,
      IntVec3 anchor,
      bool appendSelection,
      bool bypassLimit,
      Map map)
    {
      var wrapped = new List<SelectionMatcher.Candidate<Thing>>(candidates.Count);
      for (int i = 0; i < candidates.Count; i++)
      {
        Thing t = candidates[i];
        wrapped.Add(new SelectionMatcher.Candidate<Thing>(
          t,
          CreateTemplateKey(t),
          t.Position.x,
          t.Position.z));
      }

      int limit = AllowToolMod.SettingsData.SelectionLimit;
      SelectionMatcher.MatchResult<Thing> result = SelectionMatcher.SelectMatching(
        templates,
        wrapped,
        anchor.x,
        anchor.z,
        limit,
        bypassLimit);

      if (result.Selected.Count == 0)
      {
        SoundDefOf.Designate_Failed.PlayOneShotOnCamera(map);
        return;
      }

      if (!appendSelection)
      {
        Find.Selector.ClearSelection();
      }

      for (int i = 0; i < result.Selected.Count; i++)
      {
        Find.Selector.Select(
          result.Selected[i],
          playSound: false,
          forceDesignatorDeselect: false);
      }

      SoundDefOf.ThingSelected.PlayOneShotOnCamera(map);
      if (result.WasTruncated)
      {
        Messages.Message(
          "AllowTool_SelectSimilar_Truncated".Translate(
            result.Selected.Count, result.TotalMatchingCount),
          MessageTypeDefOf.SilentInput,
          historical: false);
      }
    }

    private bool IsEligibleThing(Thing? t)
    {
      return t != null && t.Spawned && t.def.selectable && !t.Position.Fogged(Map);
    }

    private static IntVec3 FindAnchorCell(List<IntVec3> cells)
    {
      long sumX = 0;
      long sumZ = 0;
      for (int i = 0; i < cells.Count; i++)
      {
        sumX += cells[i].x;
        sumZ += cells[i].z;
      }
      return new IntVec3((int)(sumX / cells.Count), 0, (int)(sumZ / cells.Count));
    }
  }
}
