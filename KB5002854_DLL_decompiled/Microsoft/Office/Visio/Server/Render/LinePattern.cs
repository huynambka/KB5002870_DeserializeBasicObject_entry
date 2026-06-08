using System;
using System.Collections.Generic;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal static class LinePattern
{
	internal static readonly float GAP = 4f;

	internal static readonly float DGAP = 8f;

	internal static readonly float HGAP = 2f;

	internal static readonly float HHGAP = 1f;

	internal static readonly float DASH = 8f;

	internal static readonly float DDASH = 16f;

	internal static readonly float HDASH = 4f;

	internal static readonly float HHDASH = 2f;

	internal static readonly float LDASH = 20f;

	internal static readonly float DLDASH = 40f;

	internal static readonly float HLDASH = 10f;

	internal static readonly float DOT = 1f;

	internal static List<float>[] stc_Twos = new List<float>[7]
	{
		TwoPhaseDashPat(DASH, GAP),
		TwoPhaseDashPat(HDASH, HGAP),
		TwoPhaseDashPat(DDASH, DGAP),
		TwoPhaseDashPat(HHDASH, HHGAP),
		TwoPhaseDashPat(DOT, GAP),
		TwoPhaseDashPat(DOT, HGAP),
		TwoPhaseDashPat(DOT, DGAP)
	};

	internal static List<float>[] stc_Fours = new List<float>[6]
	{
		FourPhaseDashPat(DASH, GAP, DOT, GAP),
		FourPhaseDashPat(HDASH, HGAP, DOT, HGAP),
		FourPhaseDashPat(DDASH, DGAP, DOT, DGAP),
		FourPhaseDashPat(LDASH, GAP, DASH, GAP),
		FourPhaseDashPat(HLDASH, HGAP, HDASH, HGAP),
		FourPhaseDashPat(DLDASH, DGAP, DDASH, DGAP)
	};

	internal static List<float>[] stc_Sixes = new List<float>[9]
	{
		SixPhaseDashPat(DASH, GAP, DOT, GAP, DOT, GAP),
		SixPhaseDashPat(HDASH, HGAP, DOT, HGAP, DOT, HGAP),
		SixPhaseDashPat(DDASH, DGAP, DOT, DGAP, DOT, DGAP),
		SixPhaseDashPat(DASH, GAP, DASH, GAP, DOT, GAP),
		SixPhaseDashPat(HDASH, HGAP, HDASH, HGAP, DOT, HGAP),
		SixPhaseDashPat(DDASH, DGAP, DDASH, DGAP, DOT, DGAP),
		SixPhaseDashPat(LDASH, GAP, DASH, GAP, DASH, GAP),
		SixPhaseDashPat(HLDASH, HGAP, HDASH, HGAP, HDASH, HGAP),
		SixPhaseDashPat(DLDASH, DGAP, DDASH, DGAP, DDASH, DGAP)
	};

	private static PenCompound[] compoundMap = (PenCompound[])(object)new PenCompound[5]
	{
		default(PenCompound),
		(PenCompound)1,
		(PenCompound)2,
		(PenCompound)3,
		(PenCompound)4
	};

	private static List<float> TwoPhaseDashPat(float phase1, float phase2)
	{
		List<float> list = new List<float>();
		list.Add(phase1);
		list.Add(phase2);
		return list;
	}

	private static List<float> FourPhaseDashPat(float phase1, float phase2, float phase3, float phase4)
	{
		List<float> list = new List<float>();
		list.Add(phase1);
		list.Add(phase2);
		list.Add(phase3);
		list.Add(phase4);
		return list;
	}

	private static List<float> SixPhaseDashPat(float phase1, float phase2, float phase3, float phase4, float phase5, float phase6)
	{
		List<float> list = new List<float>();
		list.Add(phase1);
		list.Add(phase2);
		list.Add(phase3);
		list.Add(phase4);
		list.Add(phase5);
		list.Add(phase6);
		return list;
	}

	internal static FigureStyle Translate(LineFormat lineFormat, Gradient lineGradient, LineGradientStopList lineGradientStops, RenderingContext context, float lineWeight, bool supportIndexedFormats)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		FigureStyle val = new FigureStyle();
		bool flag = lineGradient?.LineGradientEnabled ?? false;
		bool flag2 = flag && (lineGradientStops.Count == 0 || context.FormatLayer != null);
		if (flag && !flag2)
		{
			Translate(lineGradient, lineGradientStops, lineFormat, context, val, lineWeight);
		}
		else if (((lineFormat.Pattern > 1 && lineFormat.Pattern <= 23) || lineFormat.Pattern == 25) && !flag2 && supportIndexedFormats)
		{
			TranslateLinePattern(lineFormat, context, val, lineWeight);
		}
		else
		{
			TranslateLineSolid(lineFormat, context, val, lineWeight);
		}
		return val;
	}

	private static LineStyle CreateLineStyle(float lineWeight, RenderingContext context)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		return new LineStyle(RenderUtility.NormalizeLineWeight(lineWeight) / context.DrawingScale);
	}

	private static void TranslateLineSolid(LineFormat lineFormat, RenderingContext context, FigureStyle figureStyle, float lineWeight)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		LineStyle lineStyle = null;
		try
		{
			lineStyle = CreateLineStyle(lineWeight, context);
			TranslateMiteringAndCompound(GetMiteringType(lineFormat.LineCap), lineFormat.CompoundType, dash: false, ref lineStyle);
			Color val = TranslateLineColor(lineFormat, ref context);
			figureStyle.SetSolidOutline(lineStyle, val);
		}
		finally
		{
			if (lineStyle != null)
			{
				lineStyle.Dispose();
			}
		}
	}

	private static void TranslateLineDash(LinePatterns linePatterns, ref bool hasDash, ref LineStyle lineStyle)
	{
		hasDash = true;
		List<float> dashCustom = null;
		switch (linePatterns)
		{
		case LinePatterns.DashIndex:
			dashCustom = stc_Twos[0];
			break;
		case LinePatterns.HalfDashIndex:
			dashCustom = stc_Twos[1];
			break;
		case LinePatterns.DoubleDashIndex:
			dashCustom = stc_Twos[2];
			break;
		case LinePatterns.HalfHalfDashIndex:
			dashCustom = stc_Twos[3];
			break;
		case LinePatterns.DotIndex:
			dashCustom = stc_Twos[4];
			break;
		case LinePatterns.HalfDotIndex:
			dashCustom = stc_Twos[5];
			break;
		case LinePatterns.DoubleDotIndex:
			dashCustom = stc_Twos[6];
			break;
		case LinePatterns.DashDotIndex:
			dashCustom = stc_Fours[0];
			break;
		case LinePatterns.HalfDashDotIndex:
			dashCustom = stc_Fours[1];
			break;
		case LinePatterns.DoubleDashDotIndex:
			dashCustom = stc_Fours[2];
			break;
		case LinePatterns.LongDashShortDashIndex:
			dashCustom = stc_Fours[3];
			break;
		case LinePatterns.HalfLongDashShortDashIndex:
			dashCustom = stc_Fours[4];
			break;
		case LinePatterns.DoubleLongDashShortDashIndex:
			dashCustom = stc_Fours[5];
			break;
		case LinePatterns.DashDotDotIndex:
			dashCustom = stc_Sixes[0];
			break;
		case LinePatterns.HalfDashDotDotIndex:
			dashCustom = stc_Sixes[1];
			break;
		case LinePatterns.DoubleDashDotDotIndex:
			dashCustom = stc_Sixes[2];
			break;
		case LinePatterns.DashDashDotIndex:
			dashCustom = stc_Sixes[3];
			break;
		case LinePatterns.HalfDashDashDotIndex:
			dashCustom = stc_Sixes[4];
			break;
		case LinePatterns.DoubleDashDashDotIndex:
			dashCustom = stc_Sixes[5];
			break;
		case LinePatterns.LongDashShortDashShortDashIndex:
			dashCustom = stc_Sixes[6];
			break;
		case LinePatterns.HalfLongDashShortDashShortDashIndex:
			dashCustom = stc_Sixes[7];
			break;
		case LinePatterns.DoubleLongDashShortDashShortDashIndex:
			dashCustom = stc_Sixes[8];
			break;
		case LinePatterns.GridFirstIndex:
			dashCustom = stc_Twos[2];
			break;
		default:
			Logger.Current.LogMessageTag(1446672u, LogCategory.RDM, LogTraceLevel.Medium, "Encountered an invalid line pattern value. {0}. Is throwing an exception now.", linePatterns);
			hasDash = false;
			break;
		}
		if (hasDash)
		{
			lineStyle.DashCustom = dashCustom;
		}
	}

	private static void TranslateLinePattern(LineFormat lineFormat, RenderingContext context, FigureStyle figureStyle, float lineWeight)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		LineStyle lineStyle = null;
		try
		{
			lineStyle = CreateLineStyle(lineWeight, context);
			bool hasDash = false;
			TranslateLineDash((LinePatterns)lineFormat.Pattern, ref hasDash, ref lineStyle);
			TranslateMiteringAndCompound(GetMiteringType(lineFormat.LineCap), lineFormat.CompoundType, hasDash, ref lineStyle);
			Color val = TranslateLineColor(lineFormat, ref context);
			figureStyle.SetSolidOutline(lineStyle, val);
		}
		finally
		{
			if (lineStyle != null)
			{
				lineStyle.Dispose();
			}
		}
	}

	private static void Translate(Gradient lineGradient, LineGradientStopList lineGradientStops, LineFormat lineFormat, RenderingContext context, FigureStyle figureStyle, float lineWeight)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		LineStyle lineStyle = null;
		try
		{
			lineStyle = CreateLineStyle(lineWeight, context);
			LinePatterns pattern = (LinePatterns)lineFormat.Pattern;
			bool hasDash = false;
			if ((pattern > LinePatterns.SolidIndex && pattern <= LinePatterns.HalfHalfDashIndex) || pattern == LinePatterns.GridBaseIndex)
			{
				TranslateLineDash(pattern, ref hasDash, ref lineStyle);
			}
			TranslateMiteringAndCompound(GetMiteringType(lineFormat.LineCap), lineFormat.CompoundType, hasDash, ref lineStyle);
			if (!RenderUtility.TranslateStopList(lineGradientStops, out var colors, out var positions))
			{
				return;
			}
			if (context.IsHighContrast)
			{
				Color item = RenderUtility.TranslateColor(context.ForegroundColor, 1f);
				colors.Clear();
				colors.Add(item);
			}
			if (colors.Count == 1)
			{
				figureStyle.SetSolidOutline(lineStyle, colors[0]);
				return;
			}
			switch ((GradientDirection)lineGradient.LineGradientDirection)
			{
			case GradientDirection.Linear:
				figureStyle.SetLinearGradientOutline(lineStyle, (IList<Color>)colors, (IList<float>)positions, RenderUtility.RadianToDegree((float)lineGradient.LineGradientAngle), false);
				break;
			case GradientDirection.RectTopLeft:
				figureStyle.SetRectangularGradientOutline(lineStyle, (IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect0000());
				break;
			case GradientDirection.RectTopRight:
				figureStyle.SetRectangularGradientOutline(lineStyle, (IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect1010());
				break;
			case GradientDirection.RectBottomLeft:
				figureStyle.SetRectangularGradientOutline(lineStyle, (IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect0101());
				break;
			case GradientDirection.RectFirst:
				figureStyle.SetRectangularGradientOutline(lineStyle, (IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect1111());
				break;
			case GradientDirection.RectCenter:
				figureStyle.SetRectangularGradientOutline(lineStyle, (IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect5555());
				break;
			case GradientDirection.RadialTopLeft:
				figureStyle.SetRadialGradientOutline(lineStyle, (IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect0000(), true);
				break;
			case GradientDirection.RadialTopRight:
				figureStyle.SetRadialGradientOutline(lineStyle, (IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect1010(), true);
				break;
			case GradientDirection.RadialBottomLeft:
				figureStyle.SetRadialGradientOutline(lineStyle, (IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect0101(), true);
				break;
			case GradientDirection.RadialFirst:
				figureStyle.SetRadialGradientOutline(lineStyle, (IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect1111(), true);
				break;
			case GradientDirection.RadialCenter:
				figureStyle.SetRadialGradientOutline(lineStyle, (IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect5555(), true);
				break;
			case GradientDirection.RadialCenterTop:
				figureStyle.SetRadialGradientOutline(lineStyle, (IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect5050(), true);
				break;
			case GradientDirection.RadialCenterBottom:
				figureStyle.SetRadialGradientOutline(lineStyle, (IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect5151(), true);
				break;
			case GradientDirection.Path:
				figureStyle.SetPathGradientOutline(lineStyle, (IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect5555());
				break;
			default:
				figureStyle.SetLinearGradientOutline(lineStyle, (IList<Color>)colors, (IList<float>)positions, RenderUtility.RadianToDegree((float)lineGradient.LineGradientAngle), false);
				break;
			}
		}
		finally
		{
			if (lineStyle != null)
			{
				lineStyle.Dispose();
			}
		}
	}

	internal static void TranslateMiteringAndCompound(MiteringType miteringType, byte compoundType, bool dash, ref LineStyle lineStyle)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		switch (miteringType)
		{
		case MiteringType.RoundEnds:
			lineStyle.LineCap = (PenLineCap)0;
			if (dash)
			{
				lineStyle.DashCap = (PenDashCap)1;
			}
			break;
		case MiteringType.SquareEnds:
			lineStyle.LineCap = (PenLineCap)2;
			if (dash)
			{
				lineStyle.DashCap = (PenDashCap)0;
			}
			break;
		case MiteringType.ExtSquareEnds:
			lineStyle.LineCap = (PenLineCap)1;
			if (dash)
			{
				lineStyle.DashCap = (PenDashCap)0;
			}
			break;
		default:
			Logger.Current.LogMessageTag(1446675u, LogCategory.RDM, LogTraceLevel.Medium, "Encountered invalid line mitering type. {0}. Is throwing an exception now.", miteringType);
			throw new ArgumentOutOfRangeException("miteringType");
		}
		if (miteringType == MiteringType.RoundEnds)
		{
			lineStyle.LineJoin = (PenLineJoin)2;
		}
		else
		{
			lineStyle.LineJoin = (PenLineJoin)1;
			lineStyle.MiterLimit = 2f;
		}
		lineStyle.Compound = TranslateCompoundType(compoundType);
	}

	internal static MiteringType GetMiteringType(byte lineCap)
	{
		if (lineCap <= 2 && lineCap >= 0)
		{
			return (MiteringType)lineCap;
		}
		return MiteringType.SquareEnds;
	}

	internal static PenCompound TranslateCompoundType(byte compoundType)
	{
		if (compoundType < compoundMap.Length)
		{
			return compoundMap[compoundType];
		}
		return compoundMap[0];
	}

	internal static Color TranslateLineColor(LineFormat lineFormat, ref RenderingContext context)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		bool flag = context.FormatLayer != null && !context.FormatLayer.Color.Equals(Color.Empty);
		Color color = ((!context.IsHighContrast) ? (flag ? context.FormatLayer.Color : lineFormat.Color) : Color.GetColorFromString(context.ForegroundColor));
		double num = (flag ? context.FormatLayer.Transparency : lineFormat.ColorTransparency);
		return RenderUtility.Translate(color, (float)num);
	}
}
