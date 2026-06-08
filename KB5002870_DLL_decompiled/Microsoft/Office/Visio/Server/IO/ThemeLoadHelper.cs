using System.Collections.Generic;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.IO;

internal static class ThemeLoadHelper
{
	private struct GradientDirectionEntry
	{
		internal GradientType type;

		internal double Left;

		internal double Top;

		internal double Right;

		internal double Bottom;

		internal GradientDirection direction;

		internal GradientDirectionEntry(GradientType type, double left, double top, double right, double bottom, GradientDirection direction)
		{
			this.type = type;
			Left = left;
			Top = top;
			Right = right;
			Bottom = bottom;
			this.direction = direction;
		}
	}

	private static List<GradientDirectionEntry> gradientDirMapTable = CreateGradientDirMapTable();

	private static List<GradientDirectionEntry> CreateGradientDirMapTable()
	{
		List<GradientDirectionEntry> list = new List<GradientDirectionEntry>();
		list.Add(new GradientDirectionEntry(GradientType.Circle, 1.0, 1.0, 0.0, 0.0, GradientDirection.GradientRadialFirst));
		list.Add(new GradientDirectionEntry(GradientType.Circle, 0.0, 1.0, 1.0, 0.0, GradientDirection.GradientRadialBottomLeft));
		list.Add(new GradientDirectionEntry(GradientType.Circle, 0.5, 0.5, 0.5, 0.5, GradientDirection.GradientRadialCenter));
		list.Add(new GradientDirectionEntry(GradientType.Circle, 0.5, -0.8, 0.5, 1.8, GradientDirection.GradientRadialCenterTop));
		list.Add(new GradientDirectionEntry(GradientType.Circle, 0.5, 1.3, 0.5, -0.3, GradientDirection.GradientRadialCenterBottom));
		list.Add(new GradientDirectionEntry(GradientType.Circle, 1.0, 0.0, 0.0, 1.0, GradientDirection.GradientRadialTopRight));
		list.Add(new GradientDirectionEntry(GradientType.Circle, 0.0, 0.0, 1.0, 1.0, GradientDirection.GradientRadialTopLeft));
		list.Add(new GradientDirectionEntry(GradientType.Rect, 1.0, 1.0, 0.0, 0.0, GradientDirection.GradientRectFirst));
		list.Add(new GradientDirectionEntry(GradientType.Rect, 0.0, 1.0, 1.0, 0.0, GradientDirection.GradientRectBottomLeft));
		list.Add(new GradientDirectionEntry(GradientType.Rect, 0.5, 0.5, 0.5, 0.5, GradientDirection.GradientRectCenter));
		list.Add(new GradientDirectionEntry(GradientType.Rect, 1.0, 0.0, 0.0, 1.0, GradientDirection.GradientRectTopRight));
		list.Add(new GradientDirectionEntry(GradientType.Rect, 0.0, 0.0, 1.0, 1.0, GradientDirection.GradientRectTopLeft));
		list.Add(new GradientDirectionEntry(GradientType.Path, 0.5, 0.5, 0.5, 0.5, GradientDirection.GradientPath));
		return list;
	}

	internal static GradientDirection GetGradientDirectionFromFillToRect(GradientType type, double left, double top, double right, double bottom)
	{
		foreach (GradientDirectionEntry item in gradientDirMapTable)
		{
			if (item.type == type && Helper.IsFuzzyEqual(item.Left, left) && Helper.IsFuzzyEqual(item.Right, right) && Helper.IsFuzzyEqual(item.Top, top) && Helper.IsFuzzyEqual(item.Bottom, bottom))
			{
				return item.direction;
			}
		}
		return GradientDirection.GradientLinear;
	}

	internal static CompoundType GetLineCompoundTypeFromLn(string cmpd)
	{
		return cmpd switch
		{
			"sng" => CompoundType.Sng, 
			"dbl" => CompoundType.Dbl, 
			"thickThin" => CompoundType.ThickThin, 
			"thinThick" => CompoundType.ThinThick, 
			"thinThickThin" => CompoundType.ThinThickThin, 
			_ => CompoundType.None, 
		};
	}

	internal static LineCap GetLineCapIndexFromLn(string cap)
	{
		return cap switch
		{
			"rnd" => LineCap.Rnd, 
			"flat" => LineCap.Flat, 
			"sq" => LineCap.Sq, 
			_ => LineCap.None, 
		};
	}

	internal static LinePattern GetLinePatternIndexFromPrstDashVal(string val)
	{
		return val switch
		{
			"solid" => LinePattern.Solid, 
			"dot" => LinePattern.Dot, 
			"dash" => LinePattern.Dash, 
			"lgDash" => LinePattern.LgDash, 
			"dashDot" => LinePattern.DashDot, 
			"lgDashDot" => LinePattern.LgDashDot, 
			"lgDashDotDot" => LinePattern.LgDashDotDot, 
			"sysDash" => LinePattern.SysDash, 
			"sysDot" => LinePattern.SysDot, 
			"sysDashDot" => LinePattern.SysDashDot, 
			"sysDashDotDot" => LinePattern.SysDashDotDot, 
			_ => LinePattern.None, 
		};
	}

	internal static BevelLightingType GetBevelLightingTypeFromRig(string rig)
	{
		return rig switch
		{
			"threePt" => BevelLightingType.ThreePt, 
			"balanced" => BevelLightingType.Balanced, 
			"soft" => BevelLightingType.Soft, 
			"harsh" => BevelLightingType.Harsh, 
			"flood" => BevelLightingType.Flood, 
			"contrasting" => BevelLightingType.Contrasting, 
			"morning" => BevelLightingType.Morning, 
			"sunrise" => BevelLightingType.Sunrise, 
			"sunset" => BevelLightingType.Sunset, 
			"chilly" => BevelLightingType.Chilly, 
			"freezing" => BevelLightingType.Freezing, 
			"flat" => BevelLightingType.Flat, 
			"twoPt" => BevelLightingType.TwoPt, 
			"glow" => BevelLightingType.Glow, 
			"brightRoom" => BevelLightingType.BrightRoom, 
			_ => BevelLightingType.None, 
		};
	}

	internal static BevelMaterialType GetBevelMaterialTypeFromPrstMaterial(string prstMaterial)
	{
		return prstMaterial switch
		{
			"matte" => BevelMaterialType.Matte, 
			"warmMatte" => BevelMaterialType.WarmMatte, 
			"plastic" => BevelMaterialType.Plastic, 
			"metal" => BevelMaterialType.Metal, 
			"dkEdge" => BevelMaterialType.DkEdge, 
			"softEdge" => BevelMaterialType.SoftEdge, 
			"flat" => BevelMaterialType.Flat, 
			"legacyWireframe" => BevelMaterialType.LegacyWireframe, 
			"powder" => BevelMaterialType.Powder, 
			"translucentPowder" => BevelMaterialType.TranslucentPowder, 
			"clear" => BevelMaterialType.Clear, 
			_ => BevelMaterialType.None, 
		};
	}

	internal static BevelTopType GetBevelTopTypeFromPrst(string prst)
	{
		return prst switch
		{
			"circle" => BevelTopType.Circle, 
			"relaxedInset" => BevelTopType.RelaxedInset, 
			"cross" => BevelTopType.Cross, 
			"coolSlant" => BevelTopType.CoolSlant, 
			"angle" => BevelTopType.Angle, 
			"softRound" => BevelTopType.SoftRound, 
			"convex" => BevelTopType.Convex, 
			"slope" => BevelTopType.Slope, 
			"divot" => BevelTopType.Divot, 
			"riblet" => BevelTopType.Riblet, 
			"hardEdge" => BevelTopType.HardEdge, 
			"artDeco" => BevelTopType.ArtDeco, 
			_ => BevelTopType.None, 
		};
	}
}
