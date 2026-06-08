using Microsoft.Office.Visio.Server.Model;
using Microsoft.Office.Visio.Utility;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class SketchEffectHelper : GeoHelper
{
	internal SketchEffectHelper(double shapeWidth, double shapeHeight)
		: base(shapeWidth, shapeHeight)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		utilityGeoHelper = (MGeoHelper)new MSketchEffectHelper(shapeWidth, shapeHeight);
	}

	internal override void Apply()
	{
		utilityGeoHelper.Apply();
	}

	internal void SetSketchParams(long id, int sketchSeed, int sketchAmount, double sketchLineChange, double sketchFillChange, double sketchLineWeight, bool bConn)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((MSketchEffectHelper)utilityGeoHelper).SetSketchParams(checked((int)id), sketchSeed, sketchAmount, sketchLineChange, sketchFillChange, sketchLineWeight, bConn);
	}

	internal void SetSketchParamsLineEnd(bool bLineEndBegin)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((MSketchEffectHelper)utilityGeoHelper).SetSketchParamsLineEnd(bLineEndBegin);
	}

	internal DrawCmdList GetFillCmds()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((MSketchEffectHelper)utilityGeoHelper).SetFillCmds();
		return GetUpdatedDrawCmds();
	}

	internal DrawCmdList GetLineCmds(int index)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((MSketchEffectHelper)utilityGeoHelper).SetLineCmds(index);
		return GetUpdatedDrawCmds();
	}

	internal int GetNumLineCmds()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((MSketchEffectHelper)utilityGeoHelper).GetNumLineCmds();
	}

	internal void ApplySketchEffect(DrawCmdList cmds, long id, int sketchSeed, int sketchAmount, double sketchLineChange, double sketchFillChange, double sketchLineWeight, bool bConn)
	{
		SetSketchParams(id, sketchSeed, sketchAmount, sketchLineChange, sketchFillChange, sketchLineWeight, bConn);
		AddDrawCmds(cmds);
		utilityGeoHelper.Apply();
	}

	internal void ApplySketchEffectLineEnd(DrawCmdList cmds, bool bLineEndBegin)
	{
		SetSketchParamsLineEnd(bLineEndBegin);
		AddDrawCmds(cmds);
		utilityGeoHelper.Apply();
	}

	internal byte ConvertMarkerSize(byte size)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((MSketchEffectHelper)utilityGeoHelper).ConvertMarkerSize(size);
	}
}
