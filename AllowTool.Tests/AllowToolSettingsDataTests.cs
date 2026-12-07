using AllowTool.Logic;
using Xunit;

namespace AllowTool.Tests
{
  public sealed class AllowToolSettingsDataTests
  {
    [Fact]
    public void Defaults_MatchSpecification()
    {
      var s = new AllowToolSettingsData();

      Assert.True(s.UseGlobalHotkeys);
      Assert.Equal(80, s.SelectionLimit);
      Assert.True(s.ShowContextMenuBadge);
      Assert.False(s.ShowContextMenuWatermark);
      Assert.True(s.ExtendedContextHotkey);
      Assert.True(s.EnableShiftClickToolPickup);
      Assert.True(s.ReplaceForbidAllowIcons);
      Assert.True(s.ShowHaulPlusWorkType);
      Assert.True(s.StorageSpaceAlert);
      Assert.False(s.ShowFinishOffWorkType);
      Assert.Equal(5, s.FinishOffMinMeleeSkill);
      Assert.True(s.FinishOffUnforbidsDrops);
      Assert.True(s.EnableDraftedHunt);
      Assert.True(s.DraftedHuntFinishDowned);
      Assert.False(s.DraftedHuntDesignatedOnly);
      Assert.True(s.DraftedHuntUnforbidPrey);
      Assert.Equal(3, s.StripMineHorizontalSpacing);
      Assert.Equal(3, s.StripMineVerticalSpacing);
      Assert.True(s.StripMineShowWindow);
      Assert.True(s.StripMineVariableOffset);
      Assert.Equal(500, s.MaxConnectedMineCellsLimit);
    }

    [Fact]
    public void ClampingAndToggleSets_EnforceInvariants()
    {
      var s = new AllowToolSettingsData
      {
        SelectionLimit = 9999,
        FinishOffMinMeleeSkill = -3,
        StripMineHorizontalSpacing = 1,
        StripMineVerticalSpacing = 99,
        MaxConnectedMineCellsLimit = 12
      };

      Assert.Equal(500, s.SelectionLimit);
      Assert.Equal(0, s.FinishOffMinMeleeSkill);
      Assert.Equal(2, s.StripMineHorizontalSpacing);
      Assert.Equal(10, s.StripMineVerticalSpacing);
      Assert.Equal(50, s.MaxConnectedMineCellsLimit);

      Assert.True(s.IsToolEnabled("Allow"));
      s.SetToolEnabled("Allow", false);
      Assert.False(s.IsToolEnabled("Allow"));

      s.ResetToDefaults();
      Assert.True(s.IsToolEnabled("Allow"));
      Assert.Equal(80, s.SelectionLimit);
    }

    [Fact]
    public void ToggleSetsAndSnapshots_HandleProvidersReverseAndNullGuards()
    {
      var s = new AllowToolSettingsData();

      Assert.False(s.IsToolEnabled(""));
      Assert.False(s.IsContextProviderEnabled(""));
      Assert.False(s.IsReverseDesignatorEnabled(""));

      s.ReplaceDisabledTools(new[] { "Allow", "", "StripMine" });
      s.ReplaceDisabledContextProviders(new[] { "Context_Mine" });
      s.ReplaceDisabledReverseDesignators(new[] { "ReverseFinishOff" });

      Assert.False(s.IsToolEnabled("Allow"));
      Assert.False(s.IsToolEnabled("StripMine"));
      Assert.True(s.IsToolEnabled("Forbid"));
      Assert.False(s.IsContextProviderEnabled("Context_Mine"));
      Assert.False(s.IsReverseDesignatorEnabled("ReverseFinishOff"));

      Assert.Equal(2, s.GetDisabledToolsSnapshot().Count);
      Assert.Single(s.GetDisabledContextProvidersSnapshot());
      Assert.Single(s.GetDisabledReverseDesignatorsSnapshot());

      s.ReplaceDisabledTools(null);
      Assert.Empty(s.GetDisabledToolsSnapshot());
      Assert.True(s.IsToolEnabled("Allow"));
    }

    [Fact]
    public async Task ConcurrentReadWrite_MaintainsThreadSafetyAndBounds()
    {
      var s = new AllowToolSettingsData();
      const int workers = 8;
      const int iterations = 200;

      var tasks = new List<Task>(workers);
      for (int w = 0; w < workers; w++)
      {
        int workerId = w;
        tasks.Add(Task.Run(() =>
        {
          for (int i = 0; i < iterations; i++)
          {
            string id = $"Tool_{workerId}_{i % 5}";
            s.SetToolEnabled(id, (i & 1) == 0);
            _ = s.IsToolEnabled(id);
            _ = s.GetDisabledToolsSnapshot();
            s.SelectionLimit = i * 10 - 50;
            int limit = s.SelectionLimit;
            Assert.InRange(
              limit,
              AllowToolSettingsData.MinSelectionLimit,
              AllowToolSettingsData.MaxSelectionLimit);
          }
        }));
      }

      await Task.WhenAll(tasks);

      s.ResetToDefaults();
      Assert.Empty(s.GetDisabledToolsSnapshot());
      Assert.Equal(80, s.SelectionLimit);
    }
  }
}
