using AllowTool.Combat;
using RimWorld;
using Verse;

namespace AllowTool.Core
{
  /// <summary>
  /// Per-map lifecycle component managing Drafted Hunt evaluation and
  /// cleanup of completed <c>HaulUrgentlyDesignation</c> markers.
  /// </summary>
  public sealed class AllowToolMapComponent : MapComponent
  {
    private const int DraftedHuntEvalInterval = 15;
    private const int DesignationCleanupInterval = 120;

    private readonly object _cleanupGate = new object();
    private readonly List<Designation> _cleanupBuffer = new List<Designation>();
    private DraftedHuntTracker _draftedHunt = new DraftedHuntTracker();

    /// <summary>Gets the per-map Drafted Hunt state tracker.</summary>
    public DraftedHuntTracker DraftedHunt => _draftedHunt;

    /// <summary>
    /// Initializes a new <see cref="AllowToolMapComponent"/> for <paramref name="map"/>.
    /// </summary>
    /// <param name="map">Owning RimWorld map.</param>
    public AllowToolMapComponent(Map map) : base(map)
    {
    }

    /// <inheritdoc />
    public override void MapComponentTick()
    {
      int ticks = Find.TickManager.TicksGame;

      if (ticks % DraftedHuntEvalInterval == 0 && _draftedHunt.Count > 0)
      {
        DraftedHuntEvaluator.EvaluateMap(map, _draftedHunt);
      }

      if (ticks % DesignationCleanupInterval == 0)
      {
        CleanupCompletedUrgentHaulDesignations();
      }
    }

    /// <inheritdoc />
    public override void ExposeData()
    {
      base.ExposeData();
      Scribe_Deep.Look(ref _draftedHunt, "draftedHunt");
      if (_draftedHunt == null)
      {
        _draftedHunt = new DraftedHuntTracker();
      }
    }

    private void CleanupCompletedUrgentHaulDesignations()
    {
      DesignationDef? urgentDef = AllowToolDefOf.HaulUrgentlyDesignation;
      if (urgentDef == null ||
          !map.designationManager.AnySpawnedDesignationOfDef(urgentDef))
      {
        return;
      }

      lock (_cleanupGate)
      {
        _cleanupBuffer.Clear();
        foreach (Designation des in map.designationManager.SpawnedDesignationsOfDef(urgentDef))
        {
          Thing? thing = des.target.Thing;
          if (thing == null || !thing.Spawned || StoreUtility.IsInValidBestStorage(thing))
          {
            _cleanupBuffer.Add(des);
          }
        }

        for (int i = 0; i < _cleanupBuffer.Count; i++)
        {
          map.designationManager.RemoveDesignation(_cleanupBuffer[i]);
        }
        _cleanupBuffer.Clear();
      }
    }
  }
}
