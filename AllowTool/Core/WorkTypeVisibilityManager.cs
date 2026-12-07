using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace AllowTool.Core
{
  /// <summary>
  /// Synchronizes <see cref="WorkTypeDef.visible"/> and the Work tab column list
  /// dynamically at runtime without requiring a game restart.
  /// </summary>
  public static class WorkTypeVisibilityManager
  {
    /// <summary>
    /// Applies the current mod settings to <c>HaulingUrgent</c> and
    /// <c>FinishingOff</c> work type visibility and refreshes the Work tab.
    /// </summary>
    public static void ApplySettings()
    {
      if (Current.ProgramState == ProgramState.Entry &&
          DefDatabase<WorkTypeDef>.AllDefsListForReading.Count == 0)
      {
        return;
      }

      var settings = AllowToolMod.SettingsData;
      ApplySingle(AllowToolDefOf.HaulingUrgent, settings.ShowHaulPlusWorkType);
      ApplySingle(AllowToolDefOf.FinishingOff, settings.ShowFinishOffWorkType);
      RefreshWorkTab();
    }

    private static void ApplySingle(WorkTypeDef? workType, bool visible)
    {
      if (workType == null)
      {
        return;
      }

      workType.visible = visible;

      PawnTableDef? workTable = PawnTableDefOf.Work;
      if (workTable?.columns == null)
      {
        return;
      }

      int existingIndex = FindColumnIndex(workTable.columns, workType);
      if (visible)
      {
        if (existingIndex < 0)
        {
          PawnColumnDef column = BuildWorkColumn(workType);
          InsertColumnByPriority(workTable.columns, column, workType.naturalPriority);
        }
      }
      else if (existingIndex >= 0)
      {
        workTable.columns.RemoveAt(existingIndex);
      }
    }

    private static int FindColumnIndex(List<PawnColumnDef> columns, WorkTypeDef workType)
    {
      for (int i = 0; i < columns.Count; i++)
      {
        if (columns[i].workType == workType)
        {
          return i;
        }
      }
      return -1;
    }

    private static PawnColumnDef BuildWorkColumn(WorkTypeDef workType)
    {
      string defName = "WorkPriority_" + workType.defName;
      PawnColumnDef? existing = DefDatabase<PawnColumnDef>.GetNamedSilentFail(defName);
      if (existing != null)
      {
        return existing;
      }

      var column = new PawnColumnDef
      {
        defName = defName,
        label = workType.labelShort,
        workType = workType,
        workerClass = typeof(PawnColumnWorker_WorkPriority),
        sortable = true
      };
      column.PostLoad();
      return column;
    }

    private static void InsertColumnByPriority(
      List<PawnColumnDef> columns,
      PawnColumnDef newColumn,
      int naturalPriority)
    {
      for (int i = 0; i < columns.Count; i++)
      {
        WorkTypeDef? wt = columns[i].workType;
        if (wt != null && wt.naturalPriority < naturalPriority)
        {
          columns.Insert(i, newColumn);
          return;
        }
      }
      columns.Add(newColumn);
    }

    private static void RefreshWorkTab()
    {
      MainButtonDef? workTabButton = AllowToolDefOf.Work;
      if (workTabButton?.TabWindow is MainTabWindow_Work workWindow)
      {
        workWindow.Notify_PawnsChanged();
      }
    }
  }
}
