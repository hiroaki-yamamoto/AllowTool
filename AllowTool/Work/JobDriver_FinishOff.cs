using System.Collections.Generic;
using AllowTool.Core;
using RimWorld;
using Verse;
using Verse.AI;

namespace AllowTool.Work
{
  /// <summary>
  /// JobDriver executing a swift melee coup de grace on a designated downed pawn,
  /// spawning <c>EffecterWeaponGlint</c> and optionally unforbidding drops.
  /// </summary>
  public sealed class JobDriver_FinishOff : JobDriver
  {
    private const int WindupTicks = 15;

    private Pawn TargetPawn => (Pawn)job.GetTarget(TargetIndex.A).Thing;

    /// <inheritdoc />
    public override bool TryMakePreToilReservations(bool errorOnFailed)
    {
      return pawn.Reserve(TargetPawn, job, maxPawns: 1, stackCount: -1,
        layer: null, errorOnFailed: errorOnFailed);
    }

    /// <inheritdoc />
    protected override IEnumerable<Toil> MakeNewToils()
    {
      this.FailOnDespawnedOrNull(TargetIndex.A);
      this.FailOn(() =>
      {
        Pawn target = TargetPawn;
        return target == null || target.Dead || !target.Downed;
      });

      yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);

      Toil windup = Toils_General.Wait(WindupTicks, TargetIndex.A);
      windup.WithProgressBarToilDelay(TargetIndex.A);
      windup.FailOnCannotTouch(TargetIndex.A, PathEndMode.Touch);
      yield return windup;

      Toil execute = ToilMaker.MakeToil("ExecuteFinishOff");
      execute.defaultCompleteMode = ToilCompleteMode.Instant;
      execute.initAction = () =>
      {
        Pawn target = TargetPawn;
        Map? map = target.Map;
        if (target == null || target.Dead || map == null)
        {
          return;
        }

        IntVec3 pos = target.Position;
        AllowToolDefOf.EffecterWeaponGlint?.Spawn(pos, map, 1f);
        map.designationManager.TryRemoveDesignationOn(
          target, AllowToolDefOf.FinishOffDesignation);

        var dinfo = new DamageInfo(
          DamageDefOf.Cut,
          amount: 99999f,
          armorPenetration: 999f,
          angle: -1f,
          instigator: pawn);
        target.Kill(dinfo);

        if (AllowToolMod.SettingsData.FinishOffUnforbidsDrops)
        {
          UnforbidDropsAround(target, pos, map);
        }
      };
      yield return execute;
    }

    private static void UnforbidDropsAround(Pawn target, IntVec3 center, Map map)
    {
      if (target.Corpse != null && target.Corpse.Spawned)
      {
        ForbidUtility.SetForbidden(target.Corpse, false, warnOnFail: false);
      }

      for (int dx = -1; dx <= 1; dx++)
      {
        for (int dz = -1; dz <= 1; dz++)
        {
          var cell = new IntVec3(center.x + dx, 0, center.z + dz);
          if (!cell.InBounds(map))
          {
            continue;
          }
          List<Thing> things = cell.GetThingList(map);
          for (int i = 0; i < things.Count; i++)
          {
            Thing t = things[i];
            if (t.def.EverHaulable)
            {
              ForbidUtility.SetForbidden(t, false, warnOnFail: false);
            }
          }
        }
      }
    }
  }
}
