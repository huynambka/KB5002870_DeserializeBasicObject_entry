using System;
using System.Collections.Generic;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class RenderingCache : RObject
{
	internal const int MASTER_ID_INV = -1;

	private Dictionary<long, List<RenderingCacheEntry>> masterIdToCacheDic = new Dictionary<long, List<RenderingCacheEntry>>();

	private static int MaxCompareEntriesForAMaster = 10;

	internal static int MinBitmapCacheThreshhold = 2;

	private List<ShapeBuilder> bitmapCacheEnabledNonTextGsbList = new List<ShapeBuilder>();

	internal Dictionary<long, List<RenderingCacheEntry>> MasterIdToCacheDic => masterIdToCacheDic;

	internal List<ShapeBuilder> BitmapCacheEnabledNonTextGsbList => bitmapCacheEnabledNonTextGsbList;

	internal RenderingCacheEntry FindAMatch(RenderingShape renShape)
	{
		if (renShape.MasterId == -1)
		{
			return null;
		}
		if (!masterIdToCacheDic.TryGetValue(renShape.MasterId, out var value))
		{
			return null;
		}
		int num = Math.Min(value.Count, MaxCompareEntriesForAMaster);
		for (int i = 0; i < num; i = checked(i + 1))
		{
			RenderingCacheEntry renderingCacheEntry = value[i];
			if (IsAMatch(renShape, renderingCacheEntry))
			{
				return renderingCacheEntry;
			}
		}
		return null;
	}

	internal void CreateNewCacheEntry(RenderingShape renShape)
	{
		RenderingCacheEntry item = new RenderingCacheEntry(renShape);
		if (!masterIdToCacheDic.TryGetValue(renShape.MasterId, out var value))
		{
			value = new List<RenderingCacheEntry>();
			masterIdToCacheDic.Add(renShape.MasterId, value);
		}
		value.Add(item);
	}

	internal static long GetMasterId(Shape shape)
	{
		if (shape == null || shape.Prototype == null)
		{
			return -1L;
		}
		Master master;
		switch (shape.Prototype.GetTypeCode())
		{
		case VObject.TypeCode.Master:
			master = shape.Prototype as Master;
			break;
		case VObject.TypeCode.Shape:
			master = ((Shape)shape.Prototype).Page as Master;
			break;
		default:
			return -1L;
		}
		return master?.ID ?? (-1);
	}

	internal static bool IsAMatch(RenderingShape renShape, RenderingCacheEntry cacheEntry)
	{
		RenderingShape renderingShape = cacheEntry.RenderingShape;
		if (!renShape.IsVisible && !renderingShape.IsVisible)
		{
			return true;
		}
		if (renShape.IsVisible != renderingShape.IsVisible)
		{
			return false;
		}
		Shape shape = renShape.Shape;
		if (shape == null)
		{
			return false;
		}
		Shape shape2 = renderingShape.Shape;
		if (shape2 == null)
		{
			return false;
		}
		bool flag = Shape.RenderingEqualityComparer.Equals(shape, shape2);
		if (flag && renShape.FormatLayer != renderingShape.FormatLayer)
		{
			if (renShape.FormatLayer == null || renderingShape.FormatLayer == null)
			{
				return false;
			}
			if (renShape.FormatLayer.Transparency != renderingShape.FormatLayer.Transparency || !renShape.FormatLayer.Color.Equals(renderingShape.FormatLayer.Color))
			{
				return false;
			}
		}
		return flag;
	}

	internal static bool ShouldCacheShapeBuilder(Shape shape, ThemeProperties pageThemeProperties)
	{
		if (Helper.Is1D(shape))
		{
			return false;
		}
		if (HasChildNodes(shape) && !GetDisplayBeforeChildren(shape))
		{
			return false;
		}
		if (!HasOnlyCacheableEffect(shape))
		{
			return false;
		}
		if (HasReferredCustomMaster(shape))
		{
			return false;
		}
		if (RenderingShape.HasForeignObject(shape))
		{
			return false;
		}
		if (HasChildNodes(shape) && HasGroupEffects(shape))
		{
			if (HasDifferentThemeFromPage(shape, pageThemeProperties))
			{
				return false;
			}
			if (HasChildrenLocalizedOrDifferentThemedOrText(shape, pageThemeProperties))
			{
				return false;
			}
		}
		return true;
	}

	private static bool HasOnlyCacheableEffect(Shape shape)
	{
		Effects effects = shape.Effects;
		if (effects != null && HasSketchEffect(effects))
		{
			return false;
		}
		if (Has3DRotation(shape) || (effects != null && HasReflection(effects)))
		{
			if (IsTextEffectivelyEmpty(shape))
			{
				return true;
			}
			return false;
		}
		if (HasShadow(shape) || HasBevel(shape))
		{
			return true;
		}
		if (effects != null)
		{
			if (!HasGlow(effects))
			{
				return HasSoftEdge(effects);
			}
			return true;
		}
		return false;
	}

	private static bool HasReferredCustomMaster(Shape shape)
	{
		LineFormat lineFormat = shape.LineFormat;
		if (lineFormat != null)
		{
			if (lineFormat.Pattern == 254)
			{
				return true;
			}
			if (lineFormat.BeginArrow == 254)
			{
				return true;
			}
			if (lineFormat.EndArrow == 254)
			{
				return true;
			}
		}
		FillFormat fillFormat = shape.FillFormat;
		if (fillFormat != null && fillFormat.FillPattern == 254)
		{
			return true;
		}
		return false;
	}

	private static bool HasGroupEffects(Shape shape)
	{
		if (HasShadow(shape) || Has3DRotation(shape))
		{
			return true;
		}
		Effects effects = shape.Effects;
		if (effects != null && (HasGlow(effects) || HasReflection(effects)))
		{
			return true;
		}
		return false;
	}

	private static bool HasChildrenLocalizedOrDifferentThemedOrText(Shape shape, ThemeProperties pageThemeProperties)
	{
		InnerShapeContainer shapes = shape.Shapes;
		if (shapes == null)
		{
			return false;
		}
		for (int i = 0; i < shapes.Count; i = checked(i + 1))
		{
			Shape shape2 = shapes[i];
			if (shape2 != null)
			{
				if (shape2.HasLocalValue || HasDifferentThemeFromPage(shape2, pageThemeProperties))
				{
					return true;
				}
				if (shape2.RichText != null && !TextIsHiddenTextShape(shape2) && !IsTextEffectivelyEmpty(shape2))
				{
					return true;
				}
				if (HasChildrenLocalizedOrDifferentThemedOrText(shape2, pageThemeProperties))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool HasDifferentThemeFromPage(Shape shape, ThemeProperties pageThemeProperties)
	{
		ThemeProperties themeProperties = shape.ThemeProperties;
		if (themeProperties.ColorSchemeIndex != pageThemeProperties.ColorSchemeIndex)
		{
			return true;
		}
		if (themeProperties.ConnectorSchemeIndex != pageThemeProperties.ConnectorSchemeIndex)
		{
			return true;
		}
		if (themeProperties.EffectSchemeIndex != pageThemeProperties.EffectSchemeIndex)
		{
			return true;
		}
		if (themeProperties.EmbellishmentIndex != pageThemeProperties.EmbellishmentIndex)
		{
			return true;
		}
		if (themeProperties.FontSchemeIndex != pageThemeProperties.FontSchemeIndex)
		{
			return true;
		}
		if (themeProperties.ThemeIndex != pageThemeProperties.ThemeIndex)
		{
			return true;
		}
		if (themeProperties.VariationColorIndex != pageThemeProperties.VariationColorIndex)
		{
			return true;
		}
		if (themeProperties.VariationStyleIndex != pageThemeProperties.VariationStyleIndex)
		{
			return true;
		}
		return false;
	}

	internal static bool GetDisplayBeforeChildren(Shape shape)
	{
		return Helper.GetGroupDisplayMode(shape) == GroupDisplayModes.InFrontOfSubShapes;
	}

	private static bool TextIsHiddenTextShape(Shape shape)
	{
		return shape.ShouldHideText;
	}

	private static bool IsTextEffectivelyEmpty(Shape shape)
	{
		if (shape.RichText != null)
		{
			return shape.RichText.TextEmpty;
		}
		return true;
	}

	internal static bool HasChildNodes(Shape shape)
	{
		return shape.Shapes != null;
	}

	private static bool HasSketchEffect(Effects effects)
	{
		if (effects.SketchEnabled)
		{
			if (effects.SketchSeed == 0 && effects.SketchAmount == 0 && GeometryUtility.FZero(effects.SketchLineWeight, 9.999999974752427E-07) && GeometryUtility.FZero(effects.SketchLineChange, 9.999999974752427E-07))
			{
				return !GeometryUtility.FZero(effects.SketchFillChange, 9.999999974752427E-07);
			}
			return true;
		}
		return false;
	}

	private static bool HasShadow(Shape shape)
	{
		FillFormat fillFormat = shape.FillFormat;
		if (fillFormat != null)
		{
			if (fillFormat.ShadowPattern == 0 && GeometryUtility.FZero(fillFormat.ShadowColorTransparency, 9.999999974752427E-07) && fillFormat.ShadowType == 0 && GeometryUtility.FZero(fillFormat.ShadowOffsetX, 9.999999974752427E-07) && GeometryUtility.FZero(fillFormat.ShadowOffsetY, 9.999999974752427E-07) && GeometryUtility.FZero(fillFormat.ShadowObliqueAngle, 9.999999974752427E-07) && GeometryUtility.FZero(fillFormat.ShadowBlur, 9.999999974752427E-07))
			{
				return fillFormat.ShadowShow != 0;
			}
			return true;
		}
		return false;
	}

	private static bool Has3DRotation(Shape shape)
	{
		Rotation3D rotation3D = shape.Rotation3D;
		if (rotation3D != null)
		{
			if (GeometryUtility.FZero(rotation3D.DistanceFromGround, 9.999999974752427E-07) && !rotation3D.KeepTextFlat && GeometryUtility.FZero(rotation3D.Perspective, 9.999999974752427E-07) && rotation3D.RotationType == 0 && GeometryUtility.FZero(rotation3D.RotationXAngle, 9.999999974752427E-07) && GeometryUtility.FZero(rotation3D.RotationYAngle, 9.999999974752427E-07))
			{
				return !GeometryUtility.FZero(rotation3D.RotationZAngle, 9.999999974752427E-07);
			}
			return true;
		}
		return false;
	}

	private static bool HasGlow(Effects effects)
	{
		if (GeometryUtility.FZero(effects.GlowColorTransparency, 9.999999974752427E-07))
		{
			return !GeometryUtility.FZero(effects.GlowSize, 9.999999974752427E-07);
		}
		return true;
	}

	internal static bool HasReflection(Effects effects)
	{
		if (GeometryUtility.FZero(effects.ReflectionTransparency, 9.999999974752427E-07) && GeometryUtility.FZero(effects.ReflectionDistance, 9.999999974752427E-07) && GeometryUtility.FZero(effects.ReflectionSize, 9.999999974752427E-07))
		{
			return !GeometryUtility.FZero(effects.ReflectionBlur, 9.999999974752427E-07);
		}
		return true;
	}

	private static bool HasBevel(Shape shape)
	{
		Bevel bevel = shape.Bevel;
		if (bevel != null)
		{
			if (bevel.TopType == 0 && GeometryUtility.FZero(bevel.TopWidth, 9.999999974752427E-07) && GeometryUtility.FZero(bevel.TopHeight, 9.999999974752427E-07) && bevel.BottomType == 0 && GeometryUtility.FZero(bevel.BottomWidth, 9.999999974752427E-07) && GeometryUtility.FZero(bevel.BottomHeight, 9.999999974752427E-07) && GeometryUtility.FZero(bevel.DepthSize, 9.999999974752427E-07) && GeometryUtility.FZero(bevel.ContourSize, 9.999999974752427E-07) && bevel.MaterialType == 0 && bevel.LightingType == 0)
			{
				return !GeometryUtility.FZero(bevel.LightingAngle, 9.999999974752427E-07);
			}
			return true;
		}
		return false;
	}

	private static bool HasSoftEdge(Effects effects)
	{
		return !GeometryUtility.FZero(effects.SoftEdgesSize, 9.999999974752427E-07);
	}
}
