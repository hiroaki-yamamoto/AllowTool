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
  }
}
