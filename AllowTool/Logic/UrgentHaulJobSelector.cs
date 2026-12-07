using System;

namespace AllowTool.Logic
{
  /// <summary>
  /// Coordinates job availability checks and job creation so <c>HasJobOnThing</c>
  /// and <c>JobOnThing</c> remain strictly synchronized. Thread-safe and stateless.
  /// </summary>
  public static class UrgentHaulJobSelector
  {
    /// <summary>
    /// Determines whether an urgent haul job can be created for <paramref name="state"/>.
    /// Evaluates the storage job before the preferred bridge job so probe calls
    /// populate failure reasons and avoid eager bridge scans when storage exists.
    /// </summary>
    public static bool HasJob<TState, TJob>(
      TState state,
      Func<TState, bool> canHaulPreconditions,
      Func<TState, TJob?> createPreferredJob,
      Func<TState, TJob?> createStorageJob,
      Action<TJob>? releaseProbeJob = null) where TJob : class
    {
      if (canHaulPreconditions == null)
      {
        throw new ArgumentNullException(nameof(canHaulPreconditions));
      }
      if (createPreferredJob == null)
      {
        throw new ArgumentNullException(nameof(createPreferredJob));
      }
      if (createStorageJob == null)
      {
        throw new ArgumentNullException(nameof(createStorageJob));
      }

      if (!canHaulPreconditions(state))
      {
        return false;
      }

      TJob? storageJob = createStorageJob(state);
      if (storageJob != null)
      {
        releaseProbeJob?.Invoke(storageJob);
        return true;
      }

      TJob? preferredJob = createPreferredJob(state);
      if (preferredJob != null)
      {
        releaseProbeJob?.Invoke(preferredJob);
        return true;
      }

      return false;
    }

    /// <summary>
    /// Creates an urgent haul job for <paramref name="state"/>, preferring the bridge
    /// job when available and falling back to standard storage hauling.
    /// </summary>
    public static TJob? CreateJob<TState, TJob>(
      TState state,
      Func<TState, bool> canHaulPreconditions,
      Func<TState, TJob?> createPreferredJob,
      Func<TState, TJob?> createStorageJob) where TJob : class
    {
      if (canHaulPreconditions == null)
      {
        throw new ArgumentNullException(nameof(canHaulPreconditions));
      }
      if (createPreferredJob == null)
      {
        throw new ArgumentNullException(nameof(createPreferredJob));
      }
      if (createStorageJob == null)
      {
        throw new ArgumentNullException(nameof(createStorageJob));
      }

      if (!canHaulPreconditions(state))
      {
        return null;
      }

      return createPreferredJob(state) ?? createStorageJob(state);
    }
  }
}
