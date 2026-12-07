using AllowTool.Core;
using AllowTool.Logic;
using UnityEngine;
using Verse;

namespace AllowTool.Designators
{
  /// <summary>
  /// Interactive configuration dialog for Strip Mine shaft spacing and grid anchor mode.
  /// </summary>
  public sealed class Window_StripMine : Window
  {
    /// <inheritdoc />
    public override Vector2 InitialSize => new Vector2(360f, 250f);

    /// <summary>
    /// Initializes a new <see cref="Window_StripMine"/>.
    /// </summary>
    public Window_StripMine()
    {
      doCloseX = true;
      doCloseButton = true;
      draggable = true;
      onlyOneOfTypeAllowed = true;
      focusWhenOpened = false;
      preventCameraMotion = false;
      absorbInputAroundWindow = false;
      closeOnClickedOutside = false;
      layer = WindowLayer.Dialog;
    }

    /// <summary>
    /// Opens the Strip Mine configuration dialog if it is not already open.
    /// </summary>
    public static void OpenOrFocus()
    {
      if (!Find.WindowStack.IsOpen<Window_StripMine>())
      {
        Find.WindowStack.Add(new Window_StripMine());
      }
    }

    /// <inheritdoc />
    public override void DoWindowContents(Rect inRect)
    {
      AllowToolSettingsData data = AllowToolMod.SettingsData;
      var listing = new Listing_Standard();
      listing.Begin(inRect);

      Text.Font = GameFont.Medium;
      listing.Label("AllowTool_StripMine_WindowTitle".Translate());
      Text.Font = GameFont.Small;
      listing.Gap(6f);

      int horiz = data.StripMineHorizontalSpacing;
      listing.Label("AllowTool_StripMine_HorizontalSpacing".Translate(horiz));
      horiz = Mathf.RoundToInt(listing.Slider(
        horiz,
        AllowToolSettingsData.MinStripMineSpacing,
        AllowToolSettingsData.MaxStripMineSpacing));
      data.StripMineHorizontalSpacing = horiz;

      int vert = data.StripMineVerticalSpacing;
      listing.Label("AllowTool_StripMine_VerticalSpacing".Translate(vert));
      vert = Mathf.RoundToInt(listing.Slider(
        vert,
        AllowToolSettingsData.MinStripMineSpacing,
        AllowToolSettingsData.MaxStripMineSpacing));
      data.StripMineVerticalSpacing = vert;

      bool showWindow = data.StripMineShowWindow;
      listing.CheckboxLabeled(
        "AllowTool_StripMine_ShowWindow".Translate(), ref showWindow);
      data.StripMineShowWindow = showWindow;

      bool varOffset = data.StripMineVariableOffset;
      listing.CheckboxLabeled(
        "AllowTool_StripMine_VariableOffset".Translate(), ref varOffset);
      data.StripMineVariableOffset = varOffset;

      listing.End();
    }

    /// <inheritdoc />
    public override void PostClose()
    {
      base.PostClose();
      AllowToolMod.WriteCurrentSettings();
    }
  }
}
