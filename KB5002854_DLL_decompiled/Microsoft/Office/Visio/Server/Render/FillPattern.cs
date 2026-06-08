using System;
using System.Collections.Generic;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal static class FillPattern
{
	private const float LegacyRadialGradientPos = 0.71f;

	internal static FigureStyle Translate(FillFormat fillFormat, Gradient gradient, FillGradientStopList fillGradientStops, Layer layer, RenderingContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		FigureStyle val = new FigureStyle();
		bool flag = layer != null && !layer.Color.Equals(Color.Empty);
		bool flag2 = false;
		bool flag3 = false;
		if (gradient.FillGradientEnabled && fillGradientStops != null && fillGradientStops.Count > 0)
		{
			flag3 = true;
			if (!flag)
			{
				Translate(gradient, fillGradientStops, val, context);
				flag2 = true;
			}
		}
		if (!flag2)
		{
			byte b = fillFormat.FillPattern;
			if (flag && (b >= 25 || flag3))
			{
				b = 1;
			}
			if (b > 1 && b < 25)
			{
				TranslateFillPattern(b, fillFormat, layer, val);
			}
			else if (b >= 25 && b <= 40)
			{
				TranslateGradientPattern(b, fillFormat, val);
			}
			else if (b != 0)
			{
				TranslateFillSolid(fillFormat, layer, val, context);
			}
		}
		return val;
	}

	private static void TranslateFillSolid(FillFormat fillFormat, Layer layer, FigureStyle figureStyle, RenderingContext context)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Color solidFill = default(Color);
		((Color)(ref solidFill))._002Ector(0f, 0f, 0f, 1f);
		solidFill = (context.IsHighContrast ? RenderUtility.TranslateColor(context.BackgroundColor, 1f) : ((layer == null || layer.Color.Equals(Color.Empty)) ? RenderUtility.Translate(fillFormat.ForegroundColor, (float)fillFormat.ForegroundTransparency) : RenderUtility.Translate(LayerHelper.LayerFillColor(layer), (float)layer.Transparency)));
		figureStyle.SetSolidFill(solidFill);
	}

	private static void TranslateFillPattern(byte fillPattern, FillFormat fillFormat, Layer layer, FigureStyle figureStyle)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		PatternInfo patternFill = default(PatternInfo);
		patternFill.Foreground = TranslateFillForegroundColor(fillFormat, layer);
		patternFill.Background = TranslateFillBackgroundColor(fillFormat, layer);
		switch (fillPattern)
		{
		case 2:
			patternFill.Type = (PatternType)3;
			break;
		case 3:
			patternFill.Type = (PatternType)4;
			break;
		case 4:
			patternFill.Type = (PatternType)51;
			break;
		case 5:
			patternFill.Type = (PatternType)2;
			break;
		case 6:
			patternFill.Type = (PatternType)0;
			break;
		case 7:
			patternFill.Type = (PatternType)1;
			break;
		case 8:
			patternFill.Type = (PatternType)15;
			break;
		case 9:
			patternFill.Type = (PatternType)12;
			break;
		case 10:
			patternFill.Type = (PatternType)10;
			break;
		case 11:
			patternFill.Type = (PatternType)9;
			break;
		case 12:
			patternFill.Type = (PatternType)8;
			break;
		case 13:
			patternFill.Type = (PatternType)29;
			break;
		case 14:
			patternFill.Type = (PatternType)28;
			break;
		case 15:
			patternFill.Type = (PatternType)20;
			break;
		case 16:
			patternFill.Type = (PatternType)21;
			break;
		case 17:
			patternFill.Type = (PatternType)49;
			break;
		case 18:
			patternFill.Type = (PatternType)46;
			break;
		case 19:
			patternFill.Type = (PatternType)25;
			break;
		case 20:
			patternFill.Type = (PatternType)24;
			break;
		case 21:
			patternFill.Type = (PatternType)18;
			break;
		case 22:
			patternFill.Type = (PatternType)19;
			break;
		case 23:
			patternFill.Type = (PatternType)48;
			break;
		case 24:
			patternFill.Type = (PatternType)13;
			break;
		default:
			Logger.Current.LogMessageTag(1578843u, LogCategory.RDM, LogTraceLevel.Medium, "Encountered invalid fill pattern value. {0}. Is throwing an exception now.", fillFormat.FillPattern);
			throw new ArgumentOutOfRangeException("fillPattern");
		}
		figureStyle.SetPatternFill(patternFill);
	}

	private static void Translate(Gradient fillGradient, FillGradientStopList fillGradientStops, FigureStyle figureStyle, RenderingContext context)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (RenderUtility.TranslateStopList(fillGradientStops, out var colors, out var positions))
		{
			if (context.IsHighContrast)
			{
				Color item = RenderUtility.TranslateColor(context.BackgroundColor, 0f);
				colors.Clear();
				colors.Add(item);
			}
			if (colors.Count == 1)
			{
				figureStyle.SetSolidFill(colors[0]);
			}
			else
			{
				Translate((GradientDirection)fillGradient.FillGradientDirection, RenderUtility.RadianToDegree((float)fillGradient.FillGradientAngle), colors, positions, figureStyle);
			}
		}
	}

	internal static void Translate(GradientDirection fillGradientDir, float fillGradientAngle, List<Color> colors, List<float> positions, FigureStyle figureStyle)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		switch (fillGradientDir)
		{
		case GradientDirection.Linear:
			figureStyle.SetLinearGradientFill((IList<Color>)colors, (IList<float>)positions, fillGradientAngle, false);
			break;
		case GradientDirection.RectTopLeft:
			figureStyle.SetRectangularGradientFill((IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect0000());
			break;
		case GradientDirection.RectTopRight:
			figureStyle.SetRectangularGradientFill((IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect1010());
			break;
		case GradientDirection.RectBottomLeft:
			figureStyle.SetRectangularGradientFill((IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect0101());
			break;
		case GradientDirection.RectFirst:
			figureStyle.SetRectangularGradientFill((IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect1111());
			break;
		case GradientDirection.RectCenter:
			figureStyle.SetRectangularGradientFill((IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect5555());
			break;
		case GradientDirection.RadialTopLeft:
			figureStyle.SetRadialGradientFill((IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect0000(), false);
			break;
		case GradientDirection.RadialTopRight:
			figureStyle.SetRadialGradientFill((IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect1010(), false);
			break;
		case GradientDirection.RadialBottomLeft:
			figureStyle.SetRadialGradientFill((IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect0101(), false);
			break;
		case GradientDirection.RadialFirst:
			figureStyle.SetRadialGradientFill((IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect1111(), false);
			break;
		case GradientDirection.RadialCenter:
			figureStyle.SetRadialGradientFill((IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect5555(), false);
			break;
		case GradientDirection.RadialCenterTop:
			figureStyle.SetRadialGradientFill((IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect5050(), false);
			break;
		case GradientDirection.RadialCenterBottom:
			figureStyle.SetRadialGradientFill((IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect5151(), false);
			break;
		case GradientDirection.Path:
			figureStyle.SetPathGradientFill((IList<Color>)colors, (IList<float>)positions, RenderUtility.GetRect5555());
			break;
		default:
			figureStyle.SetLinearGradientFill((IList<Color>)colors, (IList<float>)positions, fillGradientAngle, false);
			break;
		}
	}

	private static void TranslateGradientPattern(byte fillPattern, FillFormat fillFormat, FigureStyle figureStyle)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		Color item = RenderUtility.Translate(fillFormat.ForegroundColor, (float)fillFormat.ForegroundTransparency);
		Color item2 = RenderUtility.Translate(fillFormat.BackgroundColor, (float)fillFormat.BackgroundTransparency);
		List<Color> list = new List<Color>();
		List<float> list2 = new List<float>();
		if (fillPattern == 26 || fillPattern == 29)
		{
			list.Add(item2);
			list2.Add(0.01f);
			list.Add(item);
			list2.Add(0.5f);
			list.Add(item2);
			list2.Add(1f);
		}
		else
		{
			list.Add(item);
			list2.Add(0f);
			list.Add(item2);
			if (fillPattern == 36 || fillPattern == 37 || fillPattern == 38 || fillPattern == 39 || fillPattern == 40)
			{
				list2.Add(0.71f);
			}
			else
			{
				list2.Add(1f);
			}
		}
		switch ((FillPatterns)fillPattern)
		{
		case FillPatterns.GradientFirst:
			figureStyle.SetLinearGradientFill((IList<Color>)list, (IList<float>)list2, 0f, false);
			break;
		case FillPatterns.GradientCenterOutHorz:
		case FillPatterns.GradientRightToLeftHorz:
			figureStyle.SetLinearGradientFill((IList<Color>)list, (IList<float>)list2, 180f, false);
			break;
		case FillPatterns.GradientTopToBottomVert:
		case FillPatterns.GradientCenterOutVert:
			figureStyle.SetLinearGradientFill((IList<Color>)list, (IList<float>)list2, 90f, false);
			break;
		case FillPatterns.GradientBottomToTopVert:
			figureStyle.SetLinearGradientFill((IList<Color>)list, (IList<float>)list2, 270f, false);
			break;
		case FillPatterns.GradientTopLeftRect:
			figureStyle.SetRectangularGradientFill((IList<Color>)list, (IList<float>)list2, RenderUtility.GetRect0000());
			break;
		case FillPatterns.GradientTopRightRect:
			figureStyle.SetRectangularGradientFill((IList<Color>)list, (IList<float>)list2, RenderUtility.GetRect1010());
			break;
		case FillPatterns.GradientBottomLeftRect:
			figureStyle.SetRectangularGradientFill((IList<Color>)list, (IList<float>)list2, RenderUtility.GetRect0101());
			break;
		case FillPatterns.GradientBottomRightRect:
			figureStyle.SetRectangularGradientFill((IList<Color>)list, (IList<float>)list2, RenderUtility.GetRect1111());
			break;
		case FillPatterns.GradientCenterOutRect:
			figureStyle.SetRectangularGradientFill((IList<Color>)list, (IList<float>)list2, RenderUtility.GetRect5555());
			break;
		case FillPatterns.GradientTopLeftRadial:
			figureStyle.SetRadialGradientFill((IList<Color>)list, (IList<float>)list2, RenderUtility.GetRect0000(), false);
			break;
		case FillPatterns.GradientTopRightRadial:
			figureStyle.SetRadialGradientFill((IList<Color>)list, (IList<float>)list2, RenderUtility.GetRect1010(), false);
			break;
		case FillPatterns.GradientBottomLeftRadial:
			figureStyle.SetRadialGradientFill((IList<Color>)list, (IList<float>)list2, RenderUtility.GetRect0101(), false);
			break;
		case FillPatterns.GradientBottomRightRadial:
			figureStyle.SetRadialGradientFill((IList<Color>)list, (IList<float>)list2, RenderUtility.GetRect1111(), false);
			break;
		case FillPatterns.GradientCenterOutRadial:
			figureStyle.SetRadialGradientFill((IList<Color>)list, (IList<float>)list2, RenderUtility.GetRect5555(), false);
			break;
		default:
			Logger.Current.LogMessageTag(1639521u, LogCategory.RDM, LogTraceLevel.Medium, "Encountered invalid fill gradient pattern value. {0}. Is throwing an exception now.", fillFormat.FillPattern);
			throw new ArgumentOutOfRangeException("fillPattern");
		}
	}

	internal static Color TranslateFillForegroundColor(FillFormat fillFormat, Layer layer)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (layer != null && !layer.Color.Equals(Color.Empty))
		{
			if (fillFormat.FillPattern == 1)
			{
				return RenderUtility.Translate(LayerHelper.LayerFillColor(layer), (float)layer.Transparency);
			}
			return RenderUtility.Translate(layer.Color, (float)layer.Transparency);
		}
		return RenderUtility.Translate(fillFormat.ForegroundColor, (float)fillFormat.ForegroundTransparency);
	}

	internal static Color TranslateFillBackgroundColor(FillFormat fillFormat, Layer layer)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (layer != null && !layer.Color.Equals(Color.Empty))
		{
			if (fillFormat.FillPattern > 1)
			{
				return RenderUtility.Translate(LayerHelper.LayerFillColor(layer), (float)layer.Transparency);
			}
			return RenderUtility.Translate(layer.Color, (float)layer.Transparency);
		}
		return RenderUtility.Translate(fillFormat.BackgroundColor, (float)fillFormat.BackgroundTransparency);
	}
}
