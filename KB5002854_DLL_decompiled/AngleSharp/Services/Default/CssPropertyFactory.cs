using System;
using System.Collections.Generic;
using AngleSharp.Css;
using AngleSharp.Dom.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Services.Default;

internal sealed class CssPropertyFactory : ICssPropertyFactory
{
	private delegate CssProperty LonghandCreator();

	private delegate CssShorthandProperty ShorthandCreator();

	private readonly Dictionary<string, LonghandCreator> longhands = new Dictionary<string, LonghandCreator>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, ShorthandCreator> shorthands = new Dictionary<string, ShorthandCreator>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, LonghandCreator> fonts = new Dictionary<string, LonghandCreator>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, string[]> mappings = new Dictionary<string, string[]>();

	private readonly List<string> animatables = new List<string>();

	public CssPropertyFactory()
	{
		AddShorthand(PropertyNames.Animation, () => new CssAnimationProperty(), PropertyNames.AnimationName, PropertyNames.AnimationDuration, PropertyNames.AnimationTimingFunction, PropertyNames.AnimationDelay, PropertyNames.AnimationDirection, PropertyNames.AnimationFillMode, PropertyNames.AnimationIterationCount, PropertyNames.AnimationPlayState);
		AddLonghand(PropertyNames.AnimationDelay, () => new CssAnimationDelayProperty());
		AddLonghand(PropertyNames.AnimationDirection, () => new CssAnimationDirectionProperty());
		AddLonghand(PropertyNames.AnimationDuration, () => new CssAnimationDurationProperty());
		AddLonghand(PropertyNames.AnimationFillMode, () => new CssAnimationFillModeProperty());
		AddLonghand(PropertyNames.AnimationIterationCount, () => new CssAnimationIterationCountProperty());
		AddLonghand(PropertyNames.AnimationName, () => new CssAnimationNameProperty());
		AddLonghand(PropertyNames.AnimationPlayState, () => new CssAnimationPlayStateProperty());
		AddLonghand(PropertyNames.AnimationTimingFunction, () => new CssAnimationTimingFunctionProperty());
		AddShorthand(PropertyNames.Background, () => new CssBackgroundProperty(), PropertyNames.BackgroundAttachment, PropertyNames.BackgroundClip, PropertyNames.BackgroundColor, PropertyNames.BackgroundImage, PropertyNames.BackgroundOrigin, PropertyNames.BackgroundPosition, PropertyNames.BackgroundRepeat, PropertyNames.BackgroundSize);
		AddLonghand(PropertyNames.BackgroundAttachment, () => new CssBackgroundAttachmentProperty());
		AddLonghand(PropertyNames.BackgroundColor, () => new CssBackgroundColorProperty(), animatable: true);
		AddLonghand(PropertyNames.BackgroundClip, () => new CssBackgroundClipProperty());
		AddLonghand(PropertyNames.BackgroundOrigin, () => new CssBackgroundOriginProperty());
		AddLonghand(PropertyNames.BackgroundSize, () => new CssBackgroundSizeProperty(), animatable: true);
		AddLonghand(PropertyNames.BackgroundImage, () => new CssBackgroundImageProperty());
		AddLonghand(PropertyNames.BackgroundPosition, () => new CssBackgroundPositionProperty(), animatable: true);
		AddLonghand(PropertyNames.BackgroundRepeat, () => new CssBackgroundRepeatProperty());
		AddLonghand(PropertyNames.BorderSpacing, () => new CssBorderSpacingProperty());
		AddLonghand(PropertyNames.BorderCollapse, () => new CssBorderCollapseProperty());
		AddLonghand(PropertyNames.BoxShadow, () => new CssBoxShadowProperty(), animatable: true);
		AddLonghand(PropertyNames.BoxDecorationBreak, () => new CssBoxDecorationBreak());
		AddLonghand(PropertyNames.BreakAfter, () => new CssBreakAfterProperty());
		AddLonghand(PropertyNames.BreakBefore, () => new CssBreakBeforeProperty());
		AddLonghand(PropertyNames.BreakInside, () => new CssBreakInsideProperty());
		AddLonghand(PropertyNames.BackfaceVisibility, () => new CssBackfaceVisibilityProperty());
		AddShorthand(PropertyNames.BorderRadius, () => new CssBorderRadiusProperty(), PropertyNames.BorderTopLeftRadius, PropertyNames.BorderTopRightRadius, PropertyNames.BorderBottomRightRadius, PropertyNames.BorderBottomLeftRadius);
		AddLonghand(PropertyNames.BorderTopLeftRadius, () => new CssBorderTopLeftRadiusProperty(), animatable: true);
		AddLonghand(PropertyNames.BorderTopRightRadius, () => new CssBorderTopRightRadiusProperty(), animatable: true);
		AddLonghand(PropertyNames.BorderBottomLeftRadius, () => new CssBorderBottomLeftRadiusProperty(), animatable: true);
		AddLonghand(PropertyNames.BorderBottomRightRadius, () => new CssBorderBottomRightRadiusProperty(), animatable: true);
		AddShorthand(PropertyNames.BorderImage, () => new CssBorderImageProperty(), PropertyNames.BorderImageOutset, PropertyNames.BorderImageRepeat, PropertyNames.BorderImageSlice, PropertyNames.BorderImageSource, PropertyNames.BorderImageWidth);
		AddLonghand(PropertyNames.BorderImageOutset, () => new CssBorderImageOutsetProperty());
		AddLonghand(PropertyNames.BorderImageRepeat, () => new CssBorderImageRepeatProperty());
		AddLonghand(PropertyNames.BorderImageSource, () => new CssBorderImageSourceProperty());
		AddLonghand(PropertyNames.BorderImageSlice, () => new CssBorderImageSliceProperty());
		AddLonghand(PropertyNames.BorderImageWidth, () => new CssBorderImageWidthProperty());
		AddShorthand(PropertyNames.BorderColor, () => new CssBorderColorProperty(), PropertyNames.BorderTopColor, PropertyNames.BorderRightColor, PropertyNames.BorderBottomColor, PropertyNames.BorderLeftColor);
		AddShorthand(PropertyNames.BorderStyle, () => new CssBorderStyleProperty(), PropertyNames.BorderTopStyle, PropertyNames.BorderRightStyle, PropertyNames.BorderBottomStyle, PropertyNames.BorderLeftStyle);
		AddShorthand(PropertyNames.BorderWidth, () => new CssBorderWidthProperty(), PropertyNames.BorderTopWidth, PropertyNames.BorderRightWidth, PropertyNames.BorderBottomWidth, PropertyNames.BorderLeftWidth);
		AddShorthand(PropertyNames.BorderTop, () => new CssBorderTopProperty(), PropertyNames.BorderTopWidth, PropertyNames.BorderTopStyle, PropertyNames.BorderTopColor);
		AddShorthand(PropertyNames.BorderRight, () => new CssBorderRightProperty(), PropertyNames.BorderRightWidth, PropertyNames.BorderRightStyle, PropertyNames.BorderRightColor);
		AddShorthand(PropertyNames.BorderBottom, () => new CssBorderBottomProperty(), PropertyNames.BorderBottomWidth, PropertyNames.BorderBottomStyle, PropertyNames.BorderBottomColor);
		AddShorthand(PropertyNames.BorderLeft, () => new CssBorderLeftProperty(), PropertyNames.BorderLeftWidth, PropertyNames.BorderLeftStyle, PropertyNames.BorderLeftColor);
		AddShorthand(PropertyNames.Border, () => new CssBorderProperty(), PropertyNames.BorderTopWidth, PropertyNames.BorderTopStyle, PropertyNames.BorderTopColor, PropertyNames.BorderRightWidth, PropertyNames.BorderRightStyle, PropertyNames.BorderRightColor, PropertyNames.BorderBottomWidth, PropertyNames.BorderBottomStyle, PropertyNames.BorderBottomColor, PropertyNames.BorderLeftWidth, PropertyNames.BorderLeftStyle, PropertyNames.BorderLeftColor);
		AddLonghand(PropertyNames.BorderTopColor, () => new CssBorderTopColorProperty(), animatable: true);
		AddLonghand(PropertyNames.BorderLeftColor, () => new CssBorderLeftColorProperty(), animatable: true);
		AddLonghand(PropertyNames.BorderRightColor, () => new CssBorderRightColorProperty(), animatable: true);
		AddLonghand(PropertyNames.BorderBottomColor, () => new CssBorderBottomColorProperty(), animatable: true);
		AddLonghand(PropertyNames.BorderTopStyle, () => new CssBorderTopStyleProperty());
		AddLonghand(PropertyNames.BorderLeftStyle, () => new CssBorderLeftStyleProperty());
		AddLonghand(PropertyNames.BorderRightStyle, () => new CssBorderRightStyleProperty());
		AddLonghand(PropertyNames.BorderBottomStyle, () => new CssBorderBottomStyleProperty());
		AddLonghand(PropertyNames.BorderTopWidth, () => new CssBorderTopWidthProperty(), animatable: true);
		AddLonghand(PropertyNames.BorderLeftWidth, () => new CssBorderLeftWidthProperty(), animatable: true);
		AddLonghand(PropertyNames.BorderRightWidth, () => new CssBorderRightWidthProperty(), animatable: true);
		AddLonghand(PropertyNames.BorderBottomWidth, () => new CssBorderBottomWidthProperty(), animatable: true);
		AddLonghand(PropertyNames.Bottom, () => new CssBottomProperty(), animatable: true);
		AddShorthand(PropertyNames.Columns, () => new CssColumnsProperty(), PropertyNames.ColumnWidth, PropertyNames.ColumnCount);
		AddLonghand(PropertyNames.ColumnCount, () => new CssColumnCountProperty(), animatable: true);
		AddLonghand(PropertyNames.ColumnWidth, () => new CssColumnWidthProperty(), animatable: true);
		AddLonghand(PropertyNames.ColumnFill, () => new CssColumnFillProperty());
		AddLonghand(PropertyNames.ColumnGap, () => new CssColumnGapProperty(), animatable: true);
		AddLonghand(PropertyNames.ColumnSpan, () => new CssColumnSpanProperty());
		AddShorthand(PropertyNames.ColumnRule, () => new CssColumnRuleProperty(), PropertyNames.ColumnRuleWidth, PropertyNames.ColumnRuleStyle, PropertyNames.ColumnRuleColor);
		AddLonghand(PropertyNames.ColumnRuleColor, () => new CssColumnRuleColorProperty(), animatable: true);
		AddLonghand(PropertyNames.ColumnRuleStyle, () => new CssColumnRuleStyleProperty());
		AddLonghand(PropertyNames.ColumnRuleWidth, () => new CssColumnRuleWidthProperty(), animatable: true);
		AddLonghand(PropertyNames.CaptionSide, () => new CssCaptionSideProperty());
		AddLonghand(PropertyNames.Clear, () => new CssClearProperty());
		AddLonghand(PropertyNames.Clip, () => new CssClipProperty(), animatable: true);
		AddLonghand(PropertyNames.Color, () => new CssColorProperty(), animatable: true);
		AddLonghand(PropertyNames.Content, () => new CssContentProperty());
		AddLonghand(PropertyNames.CounterIncrement, () => new CssCounterIncrementProperty());
		AddLonghand(PropertyNames.CounterReset, () => new CssCounterResetProperty());
		AddLonghand(PropertyNames.Cursor, () => new CssCursorProperty());
		AddLonghand(PropertyNames.Direction, () => new CssDirectionProperty());
		AddLonghand(PropertyNames.Display, () => new CssDisplayProperty());
		AddLonghand(PropertyNames.EmptyCells, () => new CssEmptyCellsProperty());
		AddLonghand(PropertyNames.Float, () => new CssFloatProperty());
		AddShorthand(PropertyNames.Font, () => new CssFontProperty(), PropertyNames.FontFamily, PropertyNames.FontSize, PropertyNames.FontStretch, PropertyNames.FontStyle, PropertyNames.FontVariant, PropertyNames.FontWeight, PropertyNames.LineHeight);
		AddLonghand(PropertyNames.FontFamily, () => new CssFontFamilyProperty(), animatable: false, font: true);
		AddLonghand(PropertyNames.FontSize, () => new CssFontSizeProperty(), animatable: true);
		AddLonghand(PropertyNames.FontSizeAdjust, () => new CssFontSizeAdjustProperty(), animatable: true);
		AddLonghand(PropertyNames.FontStyle, () => new CssFontStyleProperty(), animatable: false, font: true);
		AddLonghand(PropertyNames.FontVariant, () => new CssFontVariantProperty(), animatable: false, font: true);
		AddLonghand(PropertyNames.FontWeight, () => new CssFontWeightProperty(), animatable: true, font: true);
		AddLonghand(PropertyNames.FontStretch, () => new CssFontStretchProperty(), animatable: true, font: true);
		AddLonghand(PropertyNames.LineHeight, () => new CssLineHeightProperty(), animatable: true);
		AddLonghand(PropertyNames.Height, () => new CssHeightProperty(), animatable: true);
		AddLonghand(PropertyNames.Left, () => new CssLeftProperty(), animatable: true);
		AddLonghand(PropertyNames.LetterSpacing, () => new CssLetterSpacingProperty());
		AddShorthand(PropertyNames.ListStyle, () => new CssListStyleProperty(), PropertyNames.ListStyleType, PropertyNames.ListStyleImage, PropertyNames.ListStylePosition);
		AddLonghand(PropertyNames.ListStyleImage, () => new CssListStyleImageProperty());
		AddLonghand(PropertyNames.ListStylePosition, () => new CssListStylePositionProperty());
		AddLonghand(PropertyNames.ListStyleType, () => new CssListStyleTypeProperty());
		AddShorthand(PropertyNames.Margin, () => new CssMarginProperty(), PropertyNames.MarginTop, PropertyNames.MarginRight, PropertyNames.MarginBottom, PropertyNames.MarginLeft);
		AddLonghand(PropertyNames.MarginRight, () => new CssMarginRightProperty(), animatable: true);
		AddLonghand(PropertyNames.MarginLeft, () => new CssMarginLeftProperty(), animatable: true);
		AddLonghand(PropertyNames.MarginTop, () => new CssMarginTopProperty(), animatable: true);
		AddLonghand(PropertyNames.MarginBottom, () => new CssMarginBottomProperty(), animatable: true);
		AddLonghand(PropertyNames.MaxHeight, () => new CssMaxHeightProperty(), animatable: true);
		AddLonghand(PropertyNames.MaxWidth, () => new CssMaxWidthProperty(), animatable: true);
		AddLonghand(PropertyNames.MinHeight, () => new CssMinHeightProperty(), animatable: true);
		AddLonghand(PropertyNames.MinWidth, () => new CssMinWidthProperty(), animatable: true);
		AddLonghand(PropertyNames.Opacity, () => new CssOpacityProperty(), animatable: true);
		AddLonghand(PropertyNames.Orphans, () => new CssOrphansProperty());
		AddShorthand(PropertyNames.Outline, () => new CssOutlineProperty(), PropertyNames.OutlineWidth, PropertyNames.OutlineStyle, PropertyNames.OutlineColor);
		AddLonghand(PropertyNames.OutlineColor, () => new CssOutlineColorProperty(), animatable: true);
		AddLonghand(PropertyNames.OutlineStyle, () => new CssOutlineStyleProperty());
		AddLonghand(PropertyNames.OutlineWidth, () => new CssOutlineWidthProperty(), animatable: true);
		AddLonghand(PropertyNames.Overflow, () => new CssOverflowProperty());
		AddShorthand(PropertyNames.Padding, () => new CssPaddingProperty(), PropertyNames.PaddingTop, PropertyNames.PaddingRight, PropertyNames.PaddingBottom, PropertyNames.PaddingLeft);
		AddLonghand(PropertyNames.PaddingTop, () => new CssPaddingTopProperty(), animatable: true);
		AddLonghand(PropertyNames.PaddingRight, () => new CssPaddingRightProperty(), animatable: true);
		AddLonghand(PropertyNames.PaddingLeft, () => new CssPaddingLeftProperty(), animatable: true);
		AddLonghand(PropertyNames.PaddingBottom, () => new CssPaddingBottomProperty(), animatable: true);
		AddLonghand(PropertyNames.PageBreakAfter, () => new CssPageBreakAfterProperty());
		AddLonghand(PropertyNames.PageBreakBefore, () => new CssPageBreakBeforeProperty());
		AddLonghand(PropertyNames.PageBreakInside, () => new CssPageBreakInsideProperty());
		AddLonghand(PropertyNames.Perspective, () => new CssPerspectiveProperty(), animatable: true);
		AddLonghand(PropertyNames.PerspectiveOrigin, () => new CssPerspectiveOriginProperty(), animatable: true);
		AddLonghand(PropertyNames.Position, () => new CssPositionProperty());
		AddLonghand(PropertyNames.Quotes, () => new CssQuotesProperty());
		AddLonghand(PropertyNames.Right, () => new CssRightProperty(), animatable: true);
		AddLonghand(PropertyNames.TableLayout, () => new CssTableLayoutProperty());
		AddLonghand(PropertyNames.TextAlign, () => new CssTextAlignProperty());
		AddShorthand(PropertyNames.TextDecoration, () => new CssTextDecorationProperty(), PropertyNames.TextDecorationLine, PropertyNames.TextDecorationStyle, PropertyNames.TextDecorationColor);
		AddLonghand(PropertyNames.TextDecorationStyle, () => new CssTextDecorationStyleProperty());
		AddLonghand(PropertyNames.TextDecorationLine, () => new CssTextDecorationLineProperty());
		AddLonghand(PropertyNames.TextDecorationColor, () => new CssTextDecorationColorProperty(), animatable: true);
		AddLonghand(PropertyNames.TextIndent, () => new CssTextIndentProperty(), animatable: true);
		AddLonghand(PropertyNames.TextTransform, () => new CssTextTransformProperty());
		AddLonghand(PropertyNames.TextShadow, () => new CssTextShadowProperty(), animatable: true);
		AddLonghand(PropertyNames.Transform, () => new CssTransformProperty(), animatable: true);
		AddLonghand(PropertyNames.TransformOrigin, () => new CssTransformOriginProperty(), animatable: true);
		AddLonghand(PropertyNames.TransformStyle, () => new CssTransformStyleProperty());
		AddShorthand(PropertyNames.Transition, () => new CssTransitionProperty(), PropertyNames.TransitionProperty, PropertyNames.TransitionDuration, PropertyNames.TransitionTimingFunction, PropertyNames.TransitionDelay);
		AddLonghand(PropertyNames.TransitionDelay, () => new CssTransitionDelayProperty());
		AddLonghand(PropertyNames.TransitionDuration, () => new CssTransitionDurationProperty());
		AddLonghand(PropertyNames.TransitionTimingFunction, () => new CssTransitionTimingFunctionProperty());
		AddLonghand(PropertyNames.TransitionProperty, () => new CssTransitionPropertyProperty());
		AddLonghand(PropertyNames.Top, () => new CssTopProperty(), animatable: true);
		AddLonghand(PropertyNames.UnicodeBidi, () => new CssUnicodeBidiProperty());
		AddLonghand(PropertyNames.VerticalAlign, () => new CssVerticalAlignProperty(), animatable: true);
		AddLonghand(PropertyNames.Visibility, () => new CssVisibilityProperty(), animatable: true);
		AddLonghand(PropertyNames.WhiteSpace, () => new CssWhiteSpaceProperty());
		AddLonghand(PropertyNames.Widows, () => new CssWidowsProperty());
		AddLonghand(PropertyNames.Width, () => new CssWidthProperty(), animatable: true);
		AddLonghand(PropertyNames.WordSpacing, () => new CssWordSpacingProperty(), animatable: true);
		AddLonghand(PropertyNames.ZIndex, () => new CssZIndexProperty(), animatable: true);
		AddLonghand(PropertyNames.ObjectFit, () => new CssObjectFitProperty());
		AddLonghand(PropertyNames.ObjectPosition, () => new CssObjectPositionProperty(), animatable: true);
		fonts.Add(PropertyNames.Src, () => new CssSrcProperty());
		fonts.Add(PropertyNames.UnicodeRange, () => new CssUnicodeRangeProperty());
	}

	private void AddShorthand(string name, ShorthandCreator creator, params string[] longhands)
	{
		shorthands.Add(name, creator);
		mappings.Add(name, longhands);
	}

	private void AddLonghand(string name, LonghandCreator creator, bool animatable = false, bool font = false)
	{
		longhands.Add(name, creator);
		if (animatable)
		{
			animatables.Add(name);
		}
		if (font)
		{
			fonts.Add(name, creator);
		}
	}

	public CssProperty Create(string name)
	{
		return CreateLonghand(name) ?? CreateShorthand(name);
	}

	public CssProperty CreateFont(string name)
	{
		LonghandCreator value = null;
		if (fonts.TryGetValue(name, out value))
		{
			return value();
		}
		return null;
	}

	public CssProperty CreateViewport(string name)
	{
		MediaFeature mediaFeature = Factory.MediaFeatures.Create(name);
		if (mediaFeature == null)
		{
			return null;
		}
		return new CssFeatureProperty(mediaFeature);
	}

	public CssProperty CreateLonghand(string name)
	{
		LonghandCreator value = null;
		if (longhands.TryGetValue(name, out value))
		{
			return value();
		}
		return null;
	}

	public CssShorthandProperty CreateShorthand(string name)
	{
		ShorthandCreator value = null;
		if (shorthands.TryGetValue(name, out value))
		{
			return value();
		}
		return null;
	}

	public CssProperty[] CreateLonghandsFor(string name)
	{
		string[] array = GetLonghands(name);
		List<CssProperty> list = new List<CssProperty>();
		string[] array2 = array;
		foreach (string name2 in array2)
		{
			list.Add(CreateLonghand(name2));
		}
		return list.ToArray();
	}

	public bool IsLonghand(string name)
	{
		return longhands.ContainsKey(name);
	}

	public bool IsShorthand(string name)
	{
		return shorthands.ContainsKey(name);
	}

	public bool IsAnimatable(string name)
	{
		if (IsLonghand(name))
		{
			return animatables.Contains(name);
		}
		string[] array = GetLonghands(name);
		for (int i = 0; i < array.Length; i++)
		{
			_ = array[i];
			if (animatables.Contains(name))
			{
				return true;
			}
		}
		return false;
	}

	public string[] GetLonghands(string name)
	{
		if (mappings.ContainsKey(name))
		{
			return mappings[name];
		}
		return new string[0];
	}

	public IEnumerable<string> GetShorthands(string name)
	{
		foreach (KeyValuePair<string, string[]> mapping in mappings)
		{
			if (mapping.Value.Contains(name, StringComparison.OrdinalIgnoreCase))
			{
				yield return mapping.Key;
			}
		}
	}
}
