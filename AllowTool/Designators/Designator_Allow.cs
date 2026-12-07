using AllowTool.Core;
using RimWorld;
using UnityEngine;
using Verse;

namespace AllowTool.Designators
{
  /// <summary>
  /// Designator unforbidding items and buildings in a dragged area, with
  /// clean-room icon toggle support.
  /// </summary>
  public sealed class Designator_Allow : Designator_ForbiddableBase
  {
    /// <inheritdoc />
    protected override string ToolId => "Allow";

    /// <inheritdoc />
    protected override bool TargetForbiddenState => false;

    /// <inheritdoc />
    protected override Texture2D HighlightTexture => AllowToolTextures.AllowHighlight;

    /// <inheritdoc />
    protected override Texture2D CustomIcon => AllowToolTextures.Allow;

    /// <inheritdoc />
    protected override Texture2D VanillaIcon => TexCommand.ForbidOff;

    /// <inheritdoc />
    protected override string AreaSuccessKey => "AllowTool_Allow_AreaSuccess";

    /// <inheritdoc />
    protected override string AreaFailureKey => "AllowTool_Allow_AreaFailure";

    /// <summary>
    /// Initializes a new <see cref="Designator_Allow"/>.
    /// </summary>
    public Designator_Allow()
    {
      defaultLabel = "AllowTool_Allow_Label".Translate();
      defaultDesc = "AllowTool_Allow_Desc".Translate();
      hotKey = AllowToolDefOf.AllowTool_DesignatorAllow;
      soundSucceeded = SoundDefOf.Tick_High;
      SyncIcon();
    }
  }
}
