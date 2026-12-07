using System.Collections.Generic;
using System.Text;
using AllowTool.Core;
using RimWorld;
using Verse;

namespace AllowTool.Work
{
  /// <summary>
  /// Alert displayed when items marked <c>HaulUrgentlyDesignation</c> lack any
  /// valid reachable storage cell.
  /// </summary>
  public sealed class Alert_UrgentHaulNoStorage : Alert
  {
    private readonly List<Thing> _culprits = new List<Thing>();

    /// <summary>
    /// Initializes a new <see cref="Alert_UrgentHaulNoStorage"/>.
    /// </summary>
    public Alert_UrgentHaulNoStorage()
    {
      defaultPriority = AlertPriority.Medium;
      defaultLabel = "AllowTool_Alert_NoStorage_Label".Translate();
    }

    /// <inheritdoc />
    public override AlertReport GetReport()
    {
      _culprits.Clear();
      if (!AllowToolMod.SettingsData.StorageSpaceAlert)
      {
        return false;
      }

      DesignationDef? urgentDef = AllowToolDefOf.HaulUrgentlyDesignation;
      if (urgentDef == null)
      {
        return false;
      }

      List<Map> maps = Find.Maps;
      for (int m = 0; m < maps.Count; m++)
      {
        Map map = maps[m];
        if (!map.IsPlayerHome && map.mapPawns.FreeColonistsSpawnedCount == 0)
        {
          continue;
        }
        if (!map.designationManager.AnySpawnedDesignationOfDef(urgentDef))
        {
          continue;
        }

        foreach (Designation des in map.designationManager.SpawnedDesignationsOfDef(urgentDef))
        {
          Thing? item = des.target.Thing;
          if (item == null || !item.Spawned)
          {
            continue;
          }
          if (!StoreUtility.TryFindBestBetterStoreCellFor(
            item,
            carrier: null,
            map: map,
            currentPriority: StoragePriority.Unstored,
            faction: Faction.OfPlayer,
            foundCell: out _,
            needAccurateResult: false))
          {
            _culprits.Add(item);
          }
        }
      }

      return _culprits.Count > 0 ? AlertReport.CulpritsAre(_culprits) : false;
    }

    /// <inheritdoc />
    public override TaggedString GetExplanation()
    {
      var sb = new StringBuilder();
      sb.AppendLine("AllowTool_Alert_NoStorage_Desc".Translate());
      sb.AppendLine();

      int shown = _culprits.Count > 12 ? 12 : _culprits.Count;
      for (int i = 0; i < shown; i++)
      {
        sb.Append("  - ").AppendLine(_culprits[i].LabelCap);
      }
      if (_culprits.Count > shown)
      {
        sb.Append("  ... +").Append(_culprits.Count - shown);
      }

      return sb.ToString();
    }
  }
}
