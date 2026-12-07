using UnityEngine;
using Verse;

namespace AllowTool.Core
{
  /// <summary>
  /// Preloaded UI textures for AllowTool designators, highlights, gizmos, and badges.
  /// </summary>
  [StaticConstructorOnStartup]
  public static class AllowToolTextures
  {
    private const string Root = "AllowTool/UI/";

    public static readonly Texture2D Allow = Load("Designators/Allow");
    public static readonly Texture2D AllowHighlight = Load("Designators/AllowHighlight");
    public static readonly Texture2D Forbid = Load("Designators/Forbid");
    public static readonly Texture2D ForbidHighlight = Load("Designators/ForbidHighlight");
    public static readonly Texture2D AllowAll = Load("Designators/AllowAll");
    public static readonly Texture2D SelectSimilar = Load("Designators/SelectSimilar");
    public static readonly Texture2D SelectSimilarHighlight = Load("Designators/SelectSimilarHighlight");
    public static readonly Texture2D HaulUrgently = Load("Designators/HaulUrgently");
    public static readonly Texture2D HaulUrgentlyHighlight = Load("Designators/HaulUrgentlyHighlight");
    public static readonly Texture2D FinishOff = Load("Designators/FinishOff");
    public static readonly Texture2D FinishOffHighlight = Load("Designators/FinishOffHighlight");
    public static readonly Texture2D HarvestFullyGrown = Load("Designators/HarvestFullyGrown");
    public static readonly Texture2D HarvestFullyGrownHighlight = Load("Designators/HarvestFullyGrownHighlight");
    public static readonly Texture2D StripMine = Load("Designators/StripMine");
    public static readonly Texture2D StripMineHighlight = Load("Designators/StripMineHighlight");
    public static readonly Texture2D DraftedHunt = Load("Gizmos/DraftedHunt");
    public static readonly Texture2D RightClickOverlay = Load("Badges/RightClickOverlay");
    public static readonly Texture2D ContextMenuWatermark = Load("Badges/ContextMenuWatermark");

    private static Texture2D Load(string relativePath)
    {
      return ContentFinder<Texture2D>.Get(Root + relativePath, reportFailure: true);
    }
  }
}
