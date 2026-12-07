using AllowTool.Core;
using RimWorld;
using UnityEngine;
using Verse;

namespace AllowTool.Designators
{
  /// <summary>
  /// Designator forbidding items and buildings in a dragged area, with
  /// clean-room icon toggle support.
  /// </summary>
  public sealed class Designator_Forbid : Designator_ForbiddableBase
  {
    /// <inheritdoc />
    protected override string ToolId => "Forbid";

    /// <inheritdoc />
    protected override bool TargetForbiddenState => true;

    /// <inheritdoc />
    protected override Texture2D HighlightTexture => AllowToolTextures.ForbidHighlight;

    /// <inheritdoc />
    protected override Texture2D CustomIcon => AllowToolTextures.Forbid;

    /// <inheritdoc />
    protected override Texture2D VanillaIcon => TexCommand.ForbidOn;

    /// <inheritdoc />
    protected override string AreaSuccessKey => "AllowTool_Forbid_AreaSuccess";

    /// <inheritdoc />
    protected override string AreaFailureKey => "AllowTool_Forbid_AreaFailure";

    /// <summary>
    /// Initializes a new <see cref="Designator_Forbid"/>.
    /// </summary>
    public Designator_Forbid()
    {
      defaultLabel = "AllowTool_Forbid_Label".Translate();
      defaultDesc = "AllowTool_Forbid_Desc".Translate();
      hotKey = AllowToolDefOf.AllowTool_DesignatorForbid;
      soundSucceeded = SoundDefOf.Tick_Low;
      SyncIcon();
    }
  }
}
