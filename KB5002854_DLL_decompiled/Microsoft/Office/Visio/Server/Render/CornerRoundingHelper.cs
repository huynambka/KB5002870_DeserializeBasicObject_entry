using Microsoft.Office.Visio.Server.Model;
using Microsoft.Office.Visio.Utility;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class CornerRoundingHelper : GeoHelper
{
	internal CornerRoundingHelper(double shapeWidth, double shapeHeight)
		: base(shapeWidth, shapeHeight)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		utilityGeoHelper = (MGeoHelper)new MCornerRoundingHelper(shapeWidth, shapeHeight);
	}

	internal override void Apply()
	{
		utilityGeoHelper.Apply();
	}

	internal void SetRadius(double radius)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((MCornerRoundingHelper)utilityGeoHelper).SetRadius(radius);
	}

	internal DrawCmdList ApplyCornerRounding(DrawCmdList cmds, double radius)
	{
		int count = cmds.Count;
		if (count < 2)
		{
			return cmds;
		}
		DrawCmdList drawCmdList = new DrawCmdList();
		SetRadius(radius);
		int num = 0;
		int num2 = 0;
		DrawCmd drawCmd = null;
		checked
		{
			for (int i = 0; i < count; i++)
			{
				drawCmd = cmds[i];
				if (drawCmd == null)
				{
					num2 = 0;
					num = i + 1;
					continue;
				}
				if (RoundingSupported(drawCmd))
				{
					num2++;
					continue;
				}
				if (num2 >= 2)
				{
					ApplyCornerRoundingSection(cmds, num, num2, isLastAndFirstCmds: false, drawCmdList);
					drawCmdList.Add(drawCmd);
					num2 = 0;
				}
				else if (num2 == 1)
				{
					drawCmdList.Add(cmds[num]);
					drawCmdList.Add(drawCmd);
					num2 = 0;
				}
				else if (drawCmd.GetTypeCode() == DrawCmd.TypeCode.Move || drawCmd.GetTypeCode() == DrawCmd.TypeCode.RelativeMove)
				{
					DrawCmd item = GeoHelper.Clone(drawCmd);
					drawCmdList.Add(item);
				}
				else
				{
					drawCmdList.Add(drawCmd);
				}
				num = i + 1;
			}
			if (num2 >= 2)
			{
				ApplyCornerRoundingSection(cmds, num, num2, isLastAndFirstCmds: false, drawCmdList);
			}
			else if (num2 == 1)
			{
				drawCmdList.Add(drawCmd);
			}
			UpdateLastAndFirstCmd(drawCmdList);
			return drawCmdList;
		}
	}

	private bool ApplyCornerRoundingSection(DrawCmdList cmds, int sectionStartIndex, int count, bool isLastAndFirstCmds, DrawCmdList updatedCmds)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		utilityGeoHelper.Clear();
		double x = 0.0;
		double y = 0.0;
		GetCurrentPosition(cmds, sectionStartIndex, ref x, ref y);
		SetCurrentPosition(x, y);
		int index = -1;
		if (isLastAndFirstCmds)
		{
			((MCornerRoundingHelper)utilityGeoHelper).SetLastFirstCmdsFlag(true);
			Add(cmds[sectionStartIndex]);
			double startX = 0.0;
			double startY = 0.0;
			FirstCmdRoundingSupported(cmds, ref index, ref startX, ref startY);
			Add(cmds[index]);
		}
		else
		{
			((MCornerRoundingHelper)utilityGeoHelper).SetLastFirstCmdsFlag(false);
			AddDrawCmds(cmds, sectionStartIndex, count);
		}
		Apply();
		DrawCmdList updatedDrawCmds = GetUpdatedDrawCmds();
		checked
		{
			if (isLastAndFirstCmds)
			{
				if (updatedDrawCmds.Count != 3)
				{
					return false;
				}
				int count2 = updatedCmds.Count;
				DrawCmd cmdTo = updatedCmds[count2 - 1];
				GeoHelper.Copy(updatedDrawCmds[0], ref cmdTo);
				updatedCmds.Add(updatedDrawCmds[1]);
				if (index > 0)
				{
					DrawCmd drawCmd = updatedDrawCmds[1];
					DrawCmd drawCmd2 = updatedCmds[index - 1];
					DrawCmd.TypeCode typeCode = drawCmd2.GetTypeCode();
					if (typeCode == DrawCmd.TypeCode.Move || typeCode == DrawCmd.TypeCode.RelativeMove)
					{
						drawCmd2.X = drawCmd.X;
						drawCmd2.Y = drawCmd.Y;
					}
					DrawCmd drawCmd3 = updatedDrawCmds[2];
					if (IsModifiableRoundingSupportedCmd(drawCmd3))
					{
						switch (drawCmd3.GetTypeCode())
						{
						case DrawCmd.TypeCode.EllipticalArc:
						{
							EllipticalArcCmd ellipticalArcCmd = (EllipticalArcCmd)drawCmd3;
							EllipticalArcCmd ellipticalArcCmd2 = (EllipticalArcCmd)updatedCmds[index];
							ellipticalArcCmd2.ControlX = ellipticalArcCmd.ControlX;
							ellipticalArcCmd2.ControlY = ellipticalArcCmd.ControlY;
							break;
						}
						case DrawCmd.TypeCode.RelativeQuadraticBezier:
						{
							RelativeQuadraticBezierCmd relativeQuadraticBezierCmd = (RelativeQuadraticBezierCmd)drawCmd3;
							RelativeQuadraticBezierCmd relativeQuadraticBezierCmd2 = (RelativeQuadraticBezierCmd)updatedCmds[index];
							relativeQuadraticBezierCmd2.RelativeControlX = relativeQuadraticBezierCmd.RelativeControlX;
							relativeQuadraticBezierCmd2.RelativeControlY = relativeQuadraticBezierCmd.RelativeControlY;
							break;
						}
						case DrawCmd.TypeCode.RelativeCubicBezier:
						{
							RelativeCubicBezierCmd relativeCubicBezierCmd = (RelativeCubicBezierCmd)drawCmd3;
							RelativeCubicBezierCmd relativeCubicBezierCmd2 = (RelativeCubicBezierCmd)updatedCmds[index];
							relativeCubicBezierCmd2.RelativeControl1X = relativeCubicBezierCmd.RelativeControl1X;
							relativeCubicBezierCmd2.RelativeControl1Y = relativeCubicBezierCmd.RelativeControl1Y;
							relativeCubicBezierCmd2.RelativeControl2X = relativeCubicBezierCmd.RelativeControl2X;
							relativeCubicBezierCmd2.RelativeControl2Y = relativeCubicBezierCmd.RelativeControl2Y;
							break;
						}
						default:
							if (drawCmd3.GetTypeCode() != DrawCmd.TypeCode.RelativeEllipticalArc)
							{
							}
							break;
						}
					}
				}
			}
			else
			{
				AppendDrawCmds(updatedCmds, updatedDrawCmds);
			}
			return true;
		}
	}

	private bool UpdateLastAndFirstCmd(DrawCmdList updatedCmds)
	{
		bool result = false;
		int index = -1;
		double startX = 0.0;
		double startY = 0.0;
		int count = updatedCmds.Count;
		checked
		{
			DrawCmd drawCmd = updatedCmds[count - 1];
			if (count >= 2 && FirstCmdRoundingSupported(updatedCmds, ref index, ref startX, ref startY) && RoundingSupported(drawCmd) && index != count - 1 && GeometryUtility.FEqual(startX, drawCmd.X, 9.999999974752427E-07) && GeometryUtility.FEqual(startY, drawCmd.Y, 9.999999974752427E-07))
			{
				return ApplyCornerRoundingSection(updatedCmds, count - 1, 2, isLastAndFirstCmds: true, updatedCmds);
			}
			return result;
		}
	}

	private void GetCurrentPosition(DrawCmdList cmds, int index, ref double x, ref double y)
	{
		if (index == 0)
		{
			x = 0.0;
			y = 0.0;
			return;
		}
		DrawCmd drawCmd = cmds[checked(index - 1)];
		if (drawCmd.IsRelative)
		{
			x = drawCmd.X * shapeWidth;
			y = drawCmd.Y * shapeHeight;
		}
		else
		{
			x = drawCmd.X;
			y = drawCmd.Y;
		}
	}

	private void SetCurrentPosition(double currentX, double currentY)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((MCornerRoundingHelper)utilityGeoHelper).SetCurrentPosition(currentX, currentY);
	}

	private static bool RoundingSupported(DrawCmd cmd)
	{
		DrawCmd.TypeCode typeCode = cmd.GetTypeCode();
		if (typeCode != DrawCmd.TypeCode.Line && typeCode != DrawCmd.TypeCode.RelativeLine && typeCode != DrawCmd.TypeCode.Arc && typeCode != DrawCmd.TypeCode.EllipticalArc && typeCode != DrawCmd.TypeCode.RelativeEllipticalArc && typeCode != DrawCmd.TypeCode.RelativeQuadraticBezier)
		{
			return typeCode == DrawCmd.TypeCode.RelativeCubicBezier;
		}
		return true;
	}

	private static bool IsModifiableRoundingSupportedCmd(DrawCmd cmd)
	{
		DrawCmd.TypeCode typeCode = cmd.GetTypeCode();
		if (typeCode != DrawCmd.TypeCode.EllipticalArc && typeCode != DrawCmd.TypeCode.RelativeEllipticalArc && typeCode != DrawCmd.TypeCode.RelativeQuadraticBezier)
		{
			return typeCode == DrawCmd.TypeCode.RelativeCubicBezier;
		}
		return true;
	}

	private bool FirstCmdRoundingSupported(DrawCmdList cmds, ref int index, ref double startX, ref double startY)
	{
		startX = 0.0;
		startY = 0.0;
		bool result = false;
		for (int i = 0; i < cmds.Count; i = checked(i + 1))
		{
			index = i;
			DrawCmd drawCmd = cmds[i];
			if (drawCmd.GetTypeCode() == DrawCmd.TypeCode.Move)
			{
				startX = drawCmd.X;
				startY = drawCmd.Y;
				continue;
			}
			if (drawCmd.GetTypeCode() == DrawCmd.TypeCode.RelativeMove)
			{
				RelativeMoveCmd relativeMoveCmd = (RelativeMoveCmd)drawCmd;
				startX = relativeMoveCmd.RelativeX * shapeWidth;
				startY = relativeMoveCmd.RelativeY * shapeHeight;
				continue;
			}
			if (RoundingSupported(drawCmd))
			{
				result = true;
			}
			break;
		}
		return result;
	}

	private static void AppendDrawCmds(DrawCmdList cmds, DrawCmdList updatedSectionCmds)
	{
		for (int i = 0; i < updatedSectionCmds.Count; i = checked(i + 1))
		{
			cmds.Add(updatedSectionCmds[i]);
		}
	}
}
