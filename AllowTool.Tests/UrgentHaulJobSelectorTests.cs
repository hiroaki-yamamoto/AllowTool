using System;
using System.Collections.Generic;
using AllowTool.Logic;
using Xunit;

namespace AllowTool.Tests
{
  public sealed class UrgentHaulJobSelectorTests
  {
    private sealed class FakeJob
    {
      public string Kind { get; }
      public FakeJob(string kind) => Kind = kind;
    }

    [Fact]
    public void HasJobAndCreateJob_SynchronizeWhenNoStorageOrBridgeJobExists()
    {
      var state = (Preconditions: true, StorageAvailable: false, BridgeAvailable: false);
      var released = new List<FakeJob>();

      bool hasJob = UrgentHaulJobSelector.HasJob(
        state,
        static s => s.Preconditions,
        static s => s.BridgeAvailable ? new FakeJob("Bridge") : null,
        static s => s.StorageAvailable ? new FakeJob("Storage") : null,
        released.Add);

      FakeJob? created = UrgentHaulJobSelector.CreateJob(
        state,
        static s => s.Preconditions,
        static s => s.BridgeAvailable ? new FakeJob("Bridge") : null,
        static s => s.StorageAvailable ? new FakeJob("Storage") : null);

      Assert.False(hasJob);
      Assert.Null(created);
      Assert.Empty(released);
    }

    [Fact]
    public void HasJobAndCreateJob_SynchronizeWhenPreconditionsFail()
    {
      var state = (Preconditions: false, StorageAvailable: true, BridgeAvailable: true);
      int factoryCalls = 0;

      bool hasJob = UrgentHaulJobSelector.HasJob(
        state,
        static s => s.Preconditions,
        _ =>
        {
          factoryCalls++;
          return new FakeJob("Bridge");
        },
        _ =>
        {
          factoryCalls++;
          return new FakeJob("Storage");
        });

      FakeJob? created = UrgentHaulJobSelector.CreateJob(
        state,
        static s => s.Preconditions,
        _ =>
        {
          factoryCalls++;
          return new FakeJob("Bridge");
        },
        _ =>
        {
          factoryCalls++;
          return new FakeJob("Storage");
        });

      Assert.False(hasJob);
      Assert.Null(created);
      Assert.Equal(0, factoryCalls);
    }

    [Fact]
    public void HasJob_ProbesStorageFirstAndReleasesProbeJob()
    {
      var state = (Preconditions: true, StorageAvailable: true, BridgeAvailable: true);
      int bridgeCallsDuringHasJob = 0;
      var released = new List<FakeJob>();

      bool hasJob = UrgentHaulJobSelector.HasJob(
        state,
        static s => s.Preconditions,
        s =>
        {
          bridgeCallsDuringHasJob++;
          return new FakeJob("Bridge");
        },
        static s => s.StorageAvailable ? new FakeJob("Storage") : null,
        released.Add);

      FakeJob? created = UrgentHaulJobSelector.CreateJob(
        state,
        static s => s.Preconditions,
        static s => s.BridgeAvailable ? new FakeJob("Bridge") : null,
        static s => s.StorageAvailable ? new FakeJob("Storage") : null);

      Assert.True(hasJob);
      Assert.Equal(0, bridgeCallsDuringHasJob);
      Assert.Single(released);
      Assert.Equal("Storage", released[0].Kind);
      Assert.NotNull(created);
      Assert.Equal("Bridge", created!.Kind);
    }

    [Fact]
    public void HasJobAndCreateJob_FallBackToStorageWhenBridgeReturnsNull()
    {
      var state = (Preconditions: true, StorageAvailable: true, BridgeAvailable: false);
      var released = new List<FakeJob>();

      bool hasJob = UrgentHaulJobSelector.HasJob(
        state,
        static s => s.Preconditions,
        static s => s.BridgeAvailable ? new FakeJob("Bridge") : null,
        static s => s.StorageAvailable ? new FakeJob("Storage") : null,
        released.Add);

      FakeJob? created = UrgentHaulJobSelector.CreateJob(
        state,
        static s => s.Preconditions,
        static s => s.BridgeAvailable ? new FakeJob("Bridge") : null,
        static s => s.StorageAvailable ? new FakeJob("Storage") : null);

      Assert.True(hasJob);
      Assert.Single(released);
      Assert.NotNull(created);
      Assert.Equal("Storage", created!.Kind);
    }

    [Fact]
    public void HasJobAndCreateJob_AcceptBridgeOnlyJobWhenStorageReturnsNull()
    {
      var state = (Preconditions: true, StorageAvailable: false, BridgeAvailable: true);
      var released = new List<FakeJob>();

      bool hasJob = UrgentHaulJobSelector.HasJob(
        state,
        static s => s.Preconditions,
        static s => s.BridgeAvailable ? new FakeJob("Bridge") : null,
        static s => s.StorageAvailable ? new FakeJob("Storage") : null,
        released.Add);

      FakeJob? created = UrgentHaulJobSelector.CreateJob(
        state,
        static s => s.Preconditions,
        static s => s.BridgeAvailable ? new FakeJob("Bridge") : null,
        static s => s.StorageAvailable ? new FakeJob("Storage") : null);

      Assert.True(hasJob);
      Assert.Single(released);
      Assert.Equal("Bridge", released[0].Kind);
      Assert.NotNull(created);
      Assert.Equal("Bridge", created!.Kind);
    }

    [Fact]
    public void NullCallbacks_ThrowArgumentNullException()
    {
      Assert.Throws<ArgumentNullException>(() =>
        UrgentHaulJobSelector.HasJob<int, FakeJob>(
          0,
          null!,
          _ => null,
          _ => null));
      Assert.Throws<ArgumentNullException>(() =>
        UrgentHaulJobSelector.HasJob<int, FakeJob>(
          0,
          _ => true,
          null!,
          _ => null));
      Assert.Throws<ArgumentNullException>(() =>
        UrgentHaulJobSelector.HasJob<int, FakeJob>(
          0,
          _ => true,
          _ => null,
          null!));

      Assert.Throws<ArgumentNullException>(() =>
        UrgentHaulJobSelector.CreateJob<int, FakeJob>(
          0,
          null!,
          _ => null,
          _ => null));
      Assert.Throws<ArgumentNullException>(() =>
        UrgentHaulJobSelector.CreateJob<int, FakeJob>(
          0,
          _ => true,
          null!,
          _ => null));
      Assert.Throws<ArgumentNullException>(() =>
        UrgentHaulJobSelector.CreateJob<int, FakeJob>(
          0,
          _ => true,
          _ => null,
          null!));
    }
  }
}
