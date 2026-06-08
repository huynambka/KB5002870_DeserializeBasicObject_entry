using System;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;
using Microsoft.Office.Visio.Utility;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class LineEndHelper : GeoHelper
{
	internal LineEndHelper(double shapeWidth, double shapeHeight)
		: base(shapeWidth, shapeHeight)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		utilityGeoHelper = (MGeoHelper)new MLineEndHelper(shapeWidth, shapeHeight);
	}

	internal void SetIsBegin(bool isStart)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((MLineEndHelper)utilityGeoHelper).SetIsBegin(isStart);
	}

	internal override void Apply()
	{
		utilityGeoHelper.Apply();
	}

	internal void GetTangent(DrawCmd cmd1, DrawCmd cmd2, ref double angle)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		angle = 0.0;
		DrawCmd.TypeCode typeCode = cmd2.GetTypeCode();
		if (cmd1 == null)
		{
			if (typeCode != DrawCmd.TypeCode.Ellipse)
			{
				Logger.Current.LogMessageTag(1622878u, LogCategory.RDM, LogTraceLevel.Medium, "Invalid DrawCmd is passed to the LineEndHelper.GetTangent cmd.");
				return;
			}
		}
		else
		{
			if (typeCode == DrawCmd.TypeCode.Move)
			{
				Logger.Current.LogMessageTag(1622879u, LogCategory.RDM, LogTraceLevel.Medium, "Invalid MoveTo cmd is passed to the LineEndHelper.GetTangent cmd.");
				return;
			}
			Add(cmd1);
		}
		Add(cmd2);
		double x = 0.0;
		double y = 0.0;
		((MLineEndHelper)utilityGeoHelper).GetTangentApply(ref x, ref y);
		angle = Math.Atan2(y, x);
	}

	internal void ApplyCmdTrimByLineEnd(ref DrawCmd cmd1, ref DrawCmd cmd2, bool isBegin, DrawCmdList lineEndCmds)
	{
		SetIsBegin(isBegin);
		Add(cmd1);
		DrawCmd.TypeCode typeCode = cmd2.GetTypeCode();
		if (typeCode == DrawCmd.TypeCode.Move || typeCode == DrawCmd.TypeCode.InfiniteLine || typeCode == DrawCmd.TypeCode.Ellipse)
		{
			return;
		}
		Add(cmd2);
		AddDrawCmds(lineEndCmds);
		Apply();
		DrawCmdList updatedDrawCmds = GetUpdatedDrawCmds();
		if (updatedDrawCmds != null)
		{
			if (isBegin && updatedDrawCmds.Count == 2)
			{
				GeoHelper.Copy(updatedDrawCmds[0], ref cmd1);
				GeoHelper.Copy(updatedDrawCmds[1], ref cmd2);
			}
			else if (!isBegin && updatedDrawCmds.Count == 1)
			{
				GeoHelper.Copy(updatedDrawCmds[0], ref cmd2);
			}
		}
	}
}
