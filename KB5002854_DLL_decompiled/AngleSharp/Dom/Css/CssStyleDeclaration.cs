using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AngleSharp.Css;
using AngleSharp.Extensions;
using AngleSharp.Parser.Css;

namespace AngleSharp.Dom.Css;

internal sealed class CssStyleDeclaration : CssNode, ICssStyleDeclaration, ICssProperties, IEnumerable<ICssProperty>, IEnumerable, ICssNode, IStyleFormattable, IBindable
{
	private readonly CssRule _parent;

	private readonly CssParser _parser;

	public string this[int index] => Declarations.GetItemByIndex(index).Name;

	public string this[string name] => GetPropertyValue(name);

	public IEnumerable<CssProperty> Declarations => base.Children.OfType<CssProperty>();

	public bool IsStrictMode
	{
		get
		{
			if (!IsReadOnly)
			{
				return !_parser.Options.IsIncludingUnknownDeclarations;
			}
			return true;
		}
	}

	public string CssText
	{
		get
		{
			return this.ToCss();
		}
		set
		{
			Update(value);
			RaiseChanged();
		}
	}

	public bool IsReadOnly => _parser == null;

	public int Length => Declarations.Count();

	public ICssRule Parent => _parent;

	string ICssStyleDeclaration.AlignContent
	{
		get
		{
			return GetPropertyValue(PropertyNames.AlignContent);
		}
		set
		{
			SetProperty(PropertyNames.AlignContent, value);
		}
	}

	string ICssStyleDeclaration.AlignItems
	{
		get
		{
			return GetPropertyValue(PropertyNames.AlignItems);
		}
		set
		{
			SetProperty(PropertyNames.AlignItems, value);
		}
	}

	string ICssStyleDeclaration.AlignSelf
	{
		get
		{
			return GetPropertyValue(PropertyNames.AlignSelf);
		}
		set
		{
			SetProperty(PropertyNames.AlignSelf, value);
		}
	}

	string ICssStyleDeclaration.Accelerator
	{
		get
		{
			return GetPropertyValue(PropertyNames.Accelerator);
		}
		set
		{
			SetProperty(PropertyNames.Accelerator, value);
		}
	}

	string ICssStyleDeclaration.AlignmentBaseline
	{
		get
		{
			return GetPropertyValue(PropertyNames.AlignBaseline);
		}
		set
		{
			SetProperty(PropertyNames.AlignBaseline, value);
		}
	}

	string ICssStyleDeclaration.Animation
	{
		get
		{
			return GetPropertyValue(PropertyNames.Animation);
		}
		set
		{
			SetProperty(PropertyNames.Animation, value);
		}
	}

	string ICssStyleDeclaration.AnimationDelay
	{
		get
		{
			return GetPropertyValue(PropertyNames.AnimationDelay);
		}
		set
		{
			SetProperty(PropertyNames.AnimationDelay, value);
		}
	}

	string ICssStyleDeclaration.AnimationDirection
	{
		get
		{
			return GetPropertyValue(PropertyNames.AnimationDirection);
		}
		set
		{
			SetProperty(PropertyNames.AnimationDirection, value);
		}
	}

	string ICssStyleDeclaration.AnimationDuration
	{
		get
		{
			return GetPropertyValue(PropertyNames.AnimationDuration);
		}
		set
		{
			SetProperty(PropertyNames.AnimationDuration, value);
		}
	}

	string ICssStyleDeclaration.AnimationFillMode
	{
		get
		{
			return GetPropertyValue(PropertyNames.AnimationFillMode);
		}
		set
		{
			SetProperty(PropertyNames.AnimationFillMode, value);
		}
	}

	string ICssStyleDeclaration.AnimationIterationCount
	{
		get
		{
			return GetPropertyValue(PropertyNames.AnimationIterationCount);
		}
		set
		{
			SetProperty(PropertyNames.AnimationIterationCount, value);
		}
	}

	string ICssStyleDeclaration.AnimationName
	{
		get
		{
			return GetPropertyValue(PropertyNames.AnimationName);
		}
		set
		{
			SetProperty(PropertyNames.AnimationName, value);
		}
	}

	string ICssStyleDeclaration.AnimationPlayState
	{
		get
		{
			return GetPropertyValue(PropertyNames.AnimationPlayState);
		}
		set
		{
			SetProperty(PropertyNames.AnimationPlayState, value);
		}
	}

	string ICssStyleDeclaration.AnimationTimingFunction
	{
		get
		{
			return GetPropertyValue(PropertyNames.AnimationTimingFunction);
		}
		set
		{
			SetProperty(PropertyNames.AnimationTimingFunction, value);
		}
	}

	string ICssStyleDeclaration.BackfaceVisibility
	{
		get
		{
			return GetPropertyValue(PropertyNames.BackfaceVisibility);
		}
		set
		{
			SetProperty(PropertyNames.BackfaceVisibility, value);
		}
	}

	string ICssStyleDeclaration.Background
	{
		get
		{
			return GetPropertyValue(PropertyNames.Background);
		}
		set
		{
			SetProperty(PropertyNames.Background, value);
		}
	}

	string ICssStyleDeclaration.BackgroundAttachment
	{
		get
		{
			return GetPropertyValue(PropertyNames.BackgroundAttachment);
		}
		set
		{
			SetProperty(PropertyNames.BackgroundAttachment, value);
		}
	}

	string ICssStyleDeclaration.BackgroundClip
	{
		get
		{
			return GetPropertyValue(PropertyNames.BackgroundClip);
		}
		set
		{
			SetProperty(PropertyNames.BackgroundClip, value);
		}
	}

	string ICssStyleDeclaration.BackgroundColor
	{
		get
		{
			return GetPropertyValue(PropertyNames.BackgroundColor);
		}
		set
		{
			SetProperty(PropertyNames.BackgroundColor, value);
		}
	}

	string ICssStyleDeclaration.BackgroundImage
	{
		get
		{
			return GetPropertyValue(PropertyNames.BackgroundImage);
		}
		set
		{
			SetProperty(PropertyNames.BackgroundImage, value);
		}
	}

	string ICssStyleDeclaration.BackgroundOrigin
	{
		get
		{
			return GetPropertyValue(PropertyNames.BackgroundOrigin);
		}
		set
		{
			SetProperty(PropertyNames.BackgroundOrigin, value);
		}
	}

	string ICssStyleDeclaration.BackgroundPosition
	{
		get
		{
			return GetPropertyValue(PropertyNames.BackgroundPosition);
		}
		set
		{
			SetProperty(PropertyNames.BackgroundPosition, value);
		}
	}

	string ICssStyleDeclaration.BackgroundPositionX
	{
		get
		{
			return GetPropertyValue(PropertyNames.BackgroundPositionX);
		}
		set
		{
			SetProperty(PropertyNames.BackgroundPositionX, value);
		}
	}

	string ICssStyleDeclaration.BackgroundPositionY
	{
		get
		{
			return GetPropertyValue(PropertyNames.BackgroundPositionY);
		}
		set
		{
			SetProperty(PropertyNames.BackgroundPositionY, value);
		}
	}

	string ICssStyleDeclaration.BackgroundRepeat
	{
		get
		{
			return GetPropertyValue(PropertyNames.BackgroundRepeat);
		}
		set
		{
			SetProperty(PropertyNames.BackgroundRepeat, value);
		}
	}

	string ICssStyleDeclaration.BackgroundSize
	{
		get
		{
			return GetPropertyValue(PropertyNames.BackgroundSize);
		}
		set
		{
			SetProperty(PropertyNames.BackgroundSize, value);
		}
	}

	string ICssStyleDeclaration.BaselineShift
	{
		get
		{
			return GetPropertyValue(PropertyNames.BaselineShift);
		}
		set
		{
			SetProperty(PropertyNames.BaselineShift, value);
		}
	}

	string ICssStyleDeclaration.Behavior
	{
		get
		{
			return GetPropertyValue(PropertyNames.Behavior);
		}
		set
		{
			SetProperty(PropertyNames.Behavior, value);
		}
	}

	string ICssStyleDeclaration.Bottom
	{
		get
		{
			return GetPropertyValue(PropertyNames.Bottom);
		}
		set
		{
			SetProperty(PropertyNames.Bottom, value);
		}
	}

	string ICssStyleDeclaration.Border
	{
		get
		{
			return GetPropertyValue(PropertyNames.Border);
		}
		set
		{
			SetProperty(PropertyNames.Border, value);
		}
	}

	string ICssStyleDeclaration.BorderBottom
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderBottom);
		}
		set
		{
			SetProperty(PropertyNames.BorderBottom, value);
		}
	}

	string ICssStyleDeclaration.BorderBottomColor
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderBottomColor);
		}
		set
		{
			SetProperty(PropertyNames.BorderBottomColor, value);
		}
	}

	string ICssStyleDeclaration.BorderBottomLeftRadius
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderBottomLeftRadius);
		}
		set
		{
			SetProperty(PropertyNames.BorderBottomLeftRadius, value);
		}
	}

	string ICssStyleDeclaration.BorderBottomRightRadius
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderBottomRightRadius);
		}
		set
		{
			SetProperty(PropertyNames.BorderBottomRightRadius, value);
		}
	}

	string ICssStyleDeclaration.BorderBottomStyle
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderBottomStyle);
		}
		set
		{
			SetProperty(PropertyNames.BorderBottomStyle, value);
		}
	}

	string ICssStyleDeclaration.BorderBottomWidth
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderBottomWidth);
		}
		set
		{
			SetProperty(PropertyNames.BorderBottomWidth, value);
		}
	}

	string ICssStyleDeclaration.BorderCollapse
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderCollapse);
		}
		set
		{
			SetProperty(PropertyNames.BorderCollapse, value);
		}
	}

	string ICssStyleDeclaration.BorderColor
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderColor);
		}
		set
		{
			SetProperty(PropertyNames.BorderColor, value);
		}
	}

	string ICssStyleDeclaration.BorderImage
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderImage);
		}
		set
		{
			SetProperty(PropertyNames.BorderImage, value);
		}
	}

	string ICssStyleDeclaration.BorderImageOutset
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderImageOutset);
		}
		set
		{
			SetProperty(PropertyNames.BorderImageOutset, value);
		}
	}

	string ICssStyleDeclaration.BorderImageRepeat
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderImageRepeat);
		}
		set
		{
			SetProperty(PropertyNames.BorderImageRepeat, value);
		}
	}

	string ICssStyleDeclaration.BorderImageSlice
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderImageSlice);
		}
		set
		{
			SetProperty(PropertyNames.BorderImageSlice, value);
		}
	}

	string ICssStyleDeclaration.BorderImageSource
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderImageSource);
		}
		set
		{
			SetProperty(PropertyNames.BorderImageSource, value);
		}
	}

	string ICssStyleDeclaration.BorderImageWidth
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderImageWidth);
		}
		set
		{
			SetProperty(PropertyNames.BorderImageWidth, value);
		}
	}

	string ICssStyleDeclaration.BorderLeft
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderLeft);
		}
		set
		{
			SetProperty(PropertyNames.BorderLeft, value);
		}
	}

	string ICssStyleDeclaration.BorderLeftColor
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderLeftColor);
		}
		set
		{
			SetProperty(PropertyNames.BorderLeftColor, value);
		}
	}

	string ICssStyleDeclaration.BorderLeftStyle
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderLeftStyle);
		}
		set
		{
			SetProperty(PropertyNames.BorderLeftStyle, value);
		}
	}

	string ICssStyleDeclaration.BorderLeftWidth
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderLeftWidth);
		}
		set
		{
			SetProperty(PropertyNames.BorderLeftWidth, value);
		}
	}

	string ICssStyleDeclaration.BorderRadius
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderRadius);
		}
		set
		{
			SetProperty(PropertyNames.BorderRadius, value);
		}
	}

	string ICssStyleDeclaration.BorderRight
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderRight);
		}
		set
		{
			SetProperty(PropertyNames.BorderRight, value);
		}
	}

	string ICssStyleDeclaration.BorderRightColor
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderRightColor);
		}
		set
		{
			SetProperty(PropertyNames.BorderRightColor, value);
		}
	}

	string ICssStyleDeclaration.BorderRightStyle
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderRightStyle);
		}
		set
		{
			SetProperty(PropertyNames.BorderRightStyle, value);
		}
	}

	string ICssStyleDeclaration.BorderRightWidth
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderRightWidth);
		}
		set
		{
			SetProperty(PropertyNames.BorderRightWidth, value);
		}
	}

	string ICssStyleDeclaration.BorderSpacing
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderSpacing);
		}
		set
		{
			SetProperty(PropertyNames.BorderSpacing, value);
		}
	}

	string ICssStyleDeclaration.BorderStyle
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderStyle);
		}
		set
		{
			SetProperty(PropertyNames.BorderStyle, value);
		}
	}

	string ICssStyleDeclaration.BorderTop
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderTop);
		}
		set
		{
			SetProperty(PropertyNames.BorderTop, value);
		}
	}

	string ICssStyleDeclaration.BorderTopColor
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderTopColor);
		}
		set
		{
			SetProperty(PropertyNames.BorderTopColor, value);
		}
	}

	string ICssStyleDeclaration.BorderTopLeftRadius
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderTopLeftRadius);
		}
		set
		{
			SetProperty(PropertyNames.BorderTopLeftRadius, value);
		}
	}

	string ICssStyleDeclaration.BorderTopRightRadius
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderTopRightRadius);
		}
		set
		{
			SetProperty(PropertyNames.BorderTopRightRadius, value);
		}
	}

	string ICssStyleDeclaration.BorderTopStyle
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderTopStyle);
		}
		set
		{
			SetProperty(PropertyNames.BorderTopStyle, value);
		}
	}

	string ICssStyleDeclaration.BorderTopWidth
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderTopWidth);
		}
		set
		{
			SetProperty(PropertyNames.BorderTopWidth, value);
		}
	}

	string ICssStyleDeclaration.BorderWidth
	{
		get
		{
			return GetPropertyValue(PropertyNames.BorderWidth);
		}
		set
		{
			SetProperty(PropertyNames.BorderWidth, value);
		}
	}

	string ICssStyleDeclaration.BoxShadow
	{
		get
		{
			return GetPropertyValue(PropertyNames.BoxShadow);
		}
		set
		{
			SetProperty(PropertyNames.BoxShadow, value);
		}
	}

	string ICssStyleDeclaration.BoxSizing
	{
		get
		{
			return GetPropertyValue(PropertyNames.BoxSizing);
		}
		set
		{
			SetProperty(PropertyNames.BoxSizing, value);
		}
	}

	string ICssStyleDeclaration.BreakAfter
	{
		get
		{
			return GetPropertyValue(PropertyNames.BreakAfter);
		}
		set
		{
			SetProperty(PropertyNames.BreakAfter, value);
		}
	}

	string ICssStyleDeclaration.BreakBefore
	{
		get
		{
			return GetPropertyValue(PropertyNames.BreakBefore);
		}
		set
		{
			SetProperty(PropertyNames.BreakBefore, value);
		}
	}

	string ICssStyleDeclaration.BreakInside
	{
		get
		{
			return GetPropertyValue(PropertyNames.BreakInside);
		}
		set
		{
			SetProperty(PropertyNames.BreakInside, value);
		}
	}

	string ICssStyleDeclaration.CaptionSide
	{
		get
		{
			return GetPropertyValue(PropertyNames.CaptionSide);
		}
		set
		{
			SetProperty(PropertyNames.CaptionSide, value);
		}
	}

	string ICssStyleDeclaration.Clear
	{
		get
		{
			return GetPropertyValue(PropertyNames.Clear);
		}
		set
		{
			SetProperty(PropertyNames.Clear, value);
		}
	}

	string ICssStyleDeclaration.Clip
	{
		get
		{
			return GetPropertyValue(PropertyNames.Clip);
		}
		set
		{
			SetProperty(PropertyNames.Clip, value);
		}
	}

	string ICssStyleDeclaration.ClipBottom
	{
		get
		{
			return GetPropertyValue(PropertyNames.ClipBottom);
		}
		set
		{
			SetProperty(PropertyNames.ClipBottom, value);
		}
	}

	string ICssStyleDeclaration.ClipLeft
	{
		get
		{
			return GetPropertyValue(PropertyNames.ClipLeft);
		}
		set
		{
			SetProperty(PropertyNames.ClipLeft, value);
		}
	}

	string ICssStyleDeclaration.ClipPath
	{
		get
		{
			return GetPropertyValue(PropertyNames.ClipPath);
		}
		set
		{
			SetProperty(PropertyNames.ClipPath, value);
		}
	}

	string ICssStyleDeclaration.ClipRight
	{
		get
		{
			return GetPropertyValue(PropertyNames.ClipRight);
		}
		set
		{
			SetProperty(PropertyNames.ClipRight, value);
		}
	}

	string ICssStyleDeclaration.ClipRule
	{
		get
		{
			return GetPropertyValue(PropertyNames.ClipRule);
		}
		set
		{
			SetProperty(PropertyNames.ClipRule, value);
		}
	}

	string ICssStyleDeclaration.ClipTop
	{
		get
		{
			return GetPropertyValue(PropertyNames.ClipTop);
		}
		set
		{
			SetProperty(PropertyNames.ClipTop, value);
		}
	}

	string ICssStyleDeclaration.Color
	{
		get
		{
			return GetPropertyValue(PropertyNames.Color);
		}
		set
		{
			SetProperty(PropertyNames.Color, value);
		}
	}

	string ICssStyleDeclaration.ColorInterpolationFilters
	{
		get
		{
			return GetPropertyValue(PropertyNames.ColorInterpolationFilters);
		}
		set
		{
			SetProperty(PropertyNames.ColorInterpolationFilters, value);
		}
	}

	string ICssStyleDeclaration.ColumnCount
	{
		get
		{
			return GetPropertyValue(PropertyNames.ColumnCount);
		}
		set
		{
			SetProperty(PropertyNames.ColumnCount, value);
		}
	}

	string ICssStyleDeclaration.ColumnFill
	{
		get
		{
			return GetPropertyValue(PropertyNames.ColumnFill);
		}
		set
		{
			SetProperty(PropertyNames.ColumnFill, value);
		}
	}

	string ICssStyleDeclaration.ColumnGap
	{
		get
		{
			return GetPropertyValue(PropertyNames.ColumnGap);
		}
		set
		{
			SetProperty(PropertyNames.ColumnGap, value);
		}
	}

	string ICssStyleDeclaration.ColumnRule
	{
		get
		{
			return GetPropertyValue(PropertyNames.ColumnRule);
		}
		set
		{
			SetProperty(PropertyNames.ColumnRule, value);
		}
	}

	string ICssStyleDeclaration.ColumnRuleColor
	{
		get
		{
			return GetPropertyValue(PropertyNames.ColumnRuleColor);
		}
		set
		{
			SetProperty(PropertyNames.ColumnRuleColor, value);
		}
	}

	string ICssStyleDeclaration.ColumnRuleStyle
	{
		get
		{
			return GetPropertyValue(PropertyNames.ColumnRuleStyle);
		}
		set
		{
			SetProperty(PropertyNames.ColumnRuleStyle, value);
		}
	}

	string ICssStyleDeclaration.ColumnRuleWidth
	{
		get
		{
			return GetPropertyValue(PropertyNames.ColumnRuleWidth);
		}
		set
		{
			SetProperty(PropertyNames.ColumnRuleWidth, value);
		}
	}

	string ICssStyleDeclaration.Columns
	{
		get
		{
			return GetPropertyValue(PropertyNames.Columns);
		}
		set
		{
			SetProperty(PropertyNames.Columns, value);
		}
	}

	string ICssStyleDeclaration.ColumnSpan
	{
		get
		{
			return GetPropertyValue(PropertyNames.ColumnSpan);
		}
		set
		{
			SetProperty(PropertyNames.ColumnSpan, value);
		}
	}

	string ICssStyleDeclaration.ColumnWidth
	{
		get
		{
			return GetPropertyValue(PropertyNames.ColumnWidth);
		}
		set
		{
			SetProperty(PropertyNames.ColumnWidth, value);
		}
	}

	string ICssStyleDeclaration.Content
	{
		get
		{
			return GetPropertyValue(PropertyNames.Content);
		}
		set
		{
			SetProperty(PropertyNames.Content, value);
		}
	}

	string ICssStyleDeclaration.CounterIncrement
	{
		get
		{
			return GetPropertyValue(PropertyNames.CounterIncrement);
		}
		set
		{
			SetProperty(PropertyNames.CounterIncrement, value);
		}
	}

	string ICssStyleDeclaration.CounterReset
	{
		get
		{
			return GetPropertyValue(PropertyNames.CounterReset);
		}
		set
		{
			SetProperty(PropertyNames.CounterReset, value);
		}
	}

	string ICssStyleDeclaration.Float
	{
		get
		{
			return GetPropertyValue(PropertyNames.Float);
		}
		set
		{
			SetProperty(PropertyNames.Float, value);
		}
	}

	string ICssStyleDeclaration.Cursor
	{
		get
		{
			return GetPropertyValue(PropertyNames.Cursor);
		}
		set
		{
			SetProperty(PropertyNames.Cursor, value);
		}
	}

	string ICssStyleDeclaration.Direction
	{
		get
		{
			return GetPropertyValue(PropertyNames.Direction);
		}
		set
		{
			SetProperty(PropertyNames.Direction, value);
		}
	}

	string ICssStyleDeclaration.Display
	{
		get
		{
			return GetPropertyValue(PropertyNames.Display);
		}
		set
		{
			SetProperty(PropertyNames.Display, value);
		}
	}

	string ICssStyleDeclaration.DominantBaseline
	{
		get
		{
			return GetPropertyValue(PropertyNames.DominantBaseline);
		}
		set
		{
			SetProperty(PropertyNames.DominantBaseline, value);
		}
	}

	string ICssStyleDeclaration.EmptyCells
	{
		get
		{
			return GetPropertyValue(PropertyNames.EmptyCells);
		}
		set
		{
			SetProperty(PropertyNames.EmptyCells, value);
		}
	}

	string ICssStyleDeclaration.EnableBackground
	{
		get
		{
			return GetPropertyValue(PropertyNames.EnableBackground);
		}
		set
		{
			SetProperty(PropertyNames.EnableBackground, value);
		}
	}

	string ICssStyleDeclaration.Fill
	{
		get
		{
			return GetPropertyValue(PropertyNames.Fill);
		}
		set
		{
			SetProperty(PropertyNames.Fill, value);
		}
	}

	string ICssStyleDeclaration.FillOpacity
	{
		get
		{
			return GetPropertyValue(PropertyNames.FillOpacity);
		}
		set
		{
			SetProperty(PropertyNames.FillOpacity, value);
		}
	}

	string ICssStyleDeclaration.FillRule
	{
		get
		{
			return GetPropertyValue(PropertyNames.FillRule);
		}
		set
		{
			SetProperty(PropertyNames.FillRule, value);
		}
	}

	string ICssStyleDeclaration.Filter
	{
		get
		{
			return GetPropertyValue(PropertyNames.Filter);
		}
		set
		{
			SetProperty(PropertyNames.Filter, value);
		}
	}

	string ICssStyleDeclaration.Flex
	{
		get
		{
			return GetPropertyValue(PropertyNames.Flex);
		}
		set
		{
			SetProperty(PropertyNames.Flex, value);
		}
	}

	string ICssStyleDeclaration.FlexBasis
	{
		get
		{
			return GetPropertyValue(PropertyNames.FlexBasis);
		}
		set
		{
			SetProperty(PropertyNames.FlexBasis, value);
		}
	}

	string ICssStyleDeclaration.FlexDirection
	{
		get
		{
			return GetPropertyValue(PropertyNames.FlexDirection);
		}
		set
		{
			SetProperty(PropertyNames.FlexDirection, value);
		}
	}

	string ICssStyleDeclaration.FlexFlow
	{
		get
		{
			return GetPropertyValue(PropertyNames.FlexFlow);
		}
		set
		{
			SetProperty(PropertyNames.FlexFlow, value);
		}
	}

	string ICssStyleDeclaration.FlexGrow
	{
		get
		{
			return GetPropertyValue(PropertyNames.FlexGrow);
		}
		set
		{
			SetProperty(PropertyNames.FlexGrow, value);
		}
	}

	string ICssStyleDeclaration.FlexShrink
	{
		get
		{
			return GetPropertyValue(PropertyNames.FlexShrink);
		}
		set
		{
			SetProperty(PropertyNames.FlexShrink, value);
		}
	}

	string ICssStyleDeclaration.FlexWrap
	{
		get
		{
			return GetPropertyValue(PropertyNames.FlexWrap);
		}
		set
		{
			SetProperty(PropertyNames.FlexWrap, value);
		}
	}

	string ICssStyleDeclaration.Font
	{
		get
		{
			return GetPropertyValue(PropertyNames.Font);
		}
		set
		{
			SetProperty(PropertyNames.Font, value);
		}
	}

	string ICssStyleDeclaration.FontFamily
	{
		get
		{
			return GetPropertyValue(PropertyNames.FontFamily);
		}
		set
		{
			SetProperty(PropertyNames.FontFamily, value);
		}
	}

	string ICssStyleDeclaration.FontFeatureSettings
	{
		get
		{
			return GetPropertyValue(PropertyNames.FontFeatureSettings);
		}
		set
		{
			SetProperty(PropertyNames.FontFeatureSettings, value);
		}
	}

	string ICssStyleDeclaration.FontSize
	{
		get
		{
			return GetPropertyValue(PropertyNames.FontSize);
		}
		set
		{
			SetProperty(PropertyNames.FontSize, value);
		}
	}

	string ICssStyleDeclaration.FontSizeAdjust
	{
		get
		{
			return GetPropertyValue(PropertyNames.FontSizeAdjust);
		}
		set
		{
			SetProperty(PropertyNames.FontSizeAdjust, value);
		}
	}

	string ICssStyleDeclaration.FontStretch
	{
		get
		{
			return GetPropertyValue(PropertyNames.FontStretch);
		}
		set
		{
			SetProperty(PropertyNames.FontStretch, value);
		}
	}

	string ICssStyleDeclaration.FontStyle
	{
		get
		{
			return GetPropertyValue(PropertyNames.FontStyle);
		}
		set
		{
			SetProperty(PropertyNames.FontStyle, value);
		}
	}

	string ICssStyleDeclaration.FontVariant
	{
		get
		{
			return GetPropertyValue(PropertyNames.FontVariant);
		}
		set
		{
			SetProperty(PropertyNames.FontVariant, value);
		}
	}

	string ICssStyleDeclaration.FontWeight
	{
		get
		{
			return GetPropertyValue(PropertyNames.FontWeight);
		}
		set
		{
			SetProperty(PropertyNames.FontWeight, value);
		}
	}

	string ICssStyleDeclaration.GlyphOrientationHorizontal
	{
		get
		{
			return GetPropertyValue(PropertyNames.GlyphOrientationHorizontal);
		}
		set
		{
			SetProperty(PropertyNames.GlyphOrientationHorizontal, value);
		}
	}

	string ICssStyleDeclaration.GlyphOrientationVertical
	{
		get
		{
			return GetPropertyValue(PropertyNames.GlyphOrientationVertical);
		}
		set
		{
			SetProperty(PropertyNames.GlyphOrientationVertical, value);
		}
	}

	string ICssStyleDeclaration.Height
	{
		get
		{
			return GetPropertyValue(PropertyNames.Height);
		}
		set
		{
			SetProperty(PropertyNames.Height, value);
		}
	}

	string ICssStyleDeclaration.ImeMode
	{
		get
		{
			return GetPropertyValue(PropertyNames.ImeMode);
		}
		set
		{
			SetProperty(PropertyNames.ImeMode, value);
		}
	}

	string ICssStyleDeclaration.JustifyContent
	{
		get
		{
			return GetPropertyValue(PropertyNames.JustifyContent);
		}
		set
		{
			SetProperty(PropertyNames.JustifyContent, value);
		}
	}

	string ICssStyleDeclaration.LayoutGrid
	{
		get
		{
			return GetPropertyValue(PropertyNames.LayoutGrid);
		}
		set
		{
			SetProperty(PropertyNames.LayoutGrid, value);
		}
	}

	string ICssStyleDeclaration.LayoutGridChar
	{
		get
		{
			return GetPropertyValue(PropertyNames.LayoutGridChar);
		}
		set
		{
			SetProperty(PropertyNames.LayoutGridChar, value);
		}
	}

	string ICssStyleDeclaration.LayoutGridLine
	{
		get
		{
			return GetPropertyValue(PropertyNames.LayoutGridLine);
		}
		set
		{
			SetProperty(PropertyNames.LayoutGridLine, value);
		}
	}

	string ICssStyleDeclaration.LayoutGridMode
	{
		get
		{
			return GetPropertyValue(PropertyNames.LayoutGridMode);
		}
		set
		{
			SetProperty(PropertyNames.LayoutGridMode, value);
		}
	}

	string ICssStyleDeclaration.LayoutGridType
	{
		get
		{
			return GetPropertyValue(PropertyNames.LayoutGridType);
		}
		set
		{
			SetProperty(PropertyNames.LayoutGridType, value);
		}
	}

	string ICssStyleDeclaration.Left
	{
		get
		{
			return GetPropertyValue(PropertyNames.Left);
		}
		set
		{
			SetProperty(PropertyNames.Left, value);
		}
	}

	string ICssStyleDeclaration.LetterSpacing
	{
		get
		{
			return GetPropertyValue(PropertyNames.LetterSpacing);
		}
		set
		{
			SetProperty(PropertyNames.LetterSpacing, value);
		}
	}

	string ICssStyleDeclaration.LineHeight
	{
		get
		{
			return GetPropertyValue(PropertyNames.LineHeight);
		}
		set
		{
			SetProperty(PropertyNames.LineHeight, value);
		}
	}

	string ICssStyleDeclaration.ListStyle
	{
		get
		{
			return GetPropertyValue(PropertyNames.ListStyle);
		}
		set
		{
			SetProperty(PropertyNames.ListStyle, value);
		}
	}

	string ICssStyleDeclaration.ListStyleImage
	{
		get
		{
			return GetPropertyValue(PropertyNames.ListStyleImage);
		}
		set
		{
			SetProperty(PropertyNames.ListStyleImage, value);
		}
	}

	string ICssStyleDeclaration.ListStylePosition
	{
		get
		{
			return GetPropertyValue(PropertyNames.ListStylePosition);
		}
		set
		{
			SetProperty(PropertyNames.ListStylePosition, value);
		}
	}

	string ICssStyleDeclaration.ListStyleType
	{
		get
		{
			return GetPropertyValue(PropertyNames.ListStyleType);
		}
		set
		{
			SetProperty(PropertyNames.ListStyleType, value);
		}
	}

	string ICssStyleDeclaration.Margin
	{
		get
		{
			return GetPropertyValue(PropertyNames.Margin);
		}
		set
		{
			SetProperty(PropertyNames.Margin, value);
		}
	}

	string ICssStyleDeclaration.MarginBottom
	{
		get
		{
			return GetPropertyValue(PropertyNames.MarginBottom);
		}
		set
		{
			SetProperty(PropertyNames.MarginBottom, value);
		}
	}

	string ICssStyleDeclaration.MarginLeft
	{
		get
		{
			return GetPropertyValue(PropertyNames.MarginLeft);
		}
		set
		{
			SetProperty(PropertyNames.MarginLeft, value);
		}
	}

	string ICssStyleDeclaration.MarginRight
	{
		get
		{
			return GetPropertyValue(PropertyNames.MarginRight);
		}
		set
		{
			SetProperty(PropertyNames.MarginRight, value);
		}
	}

	string ICssStyleDeclaration.MarginTop
	{
		get
		{
			return GetPropertyValue(PropertyNames.MarginTop);
		}
		set
		{
			SetProperty(PropertyNames.MarginTop, value);
		}
	}

	string ICssStyleDeclaration.Marker
	{
		get
		{
			return GetPropertyValue(PropertyNames.Marker);
		}
		set
		{
			SetProperty(PropertyNames.Marker, value);
		}
	}

	string ICssStyleDeclaration.MarkerEnd
	{
		get
		{
			return GetPropertyValue(PropertyNames.MarkerEnd);
		}
		set
		{
			SetProperty(PropertyNames.MarkerEnd, value);
		}
	}

	string ICssStyleDeclaration.MarkerMid
	{
		get
		{
			return GetPropertyValue(PropertyNames.MarkerMid);
		}
		set
		{
			SetProperty(PropertyNames.MarkerMid, value);
		}
	}

	string ICssStyleDeclaration.MarkerStart
	{
		get
		{
			return GetPropertyValue(PropertyNames.MarkerStart);
		}
		set
		{
			SetProperty(PropertyNames.MarkerStart, value);
		}
	}

	string ICssStyleDeclaration.Mask
	{
		get
		{
			return GetPropertyValue(PropertyNames.Mask);
		}
		set
		{
			SetProperty(PropertyNames.Mask, value);
		}
	}

	string ICssStyleDeclaration.MaxHeight
	{
		get
		{
			return GetPropertyValue(PropertyNames.MaxHeight);
		}
		set
		{
			SetProperty(PropertyNames.MaxHeight, value);
		}
	}

	string ICssStyleDeclaration.MaxWidth
	{
		get
		{
			return GetPropertyValue(PropertyNames.MaxWidth);
		}
		set
		{
			SetProperty(PropertyNames.MaxWidth, value);
		}
	}

	string ICssStyleDeclaration.MinHeight
	{
		get
		{
			return GetPropertyValue(PropertyNames.MinHeight);
		}
		set
		{
			SetProperty(PropertyNames.MinHeight, value);
		}
	}

	string ICssStyleDeclaration.MinWidth
	{
		get
		{
			return GetPropertyValue(PropertyNames.MinWidth);
		}
		set
		{
			SetProperty(PropertyNames.MinWidth, value);
		}
	}

	string ICssStyleDeclaration.Opacity
	{
		get
		{
			return GetPropertyValue(PropertyNames.Opacity);
		}
		set
		{
			SetProperty(PropertyNames.Opacity, value);
		}
	}

	string ICssStyleDeclaration.Order
	{
		get
		{
			return GetPropertyValue(PropertyNames.Order);
		}
		set
		{
			SetProperty(PropertyNames.Order, value);
		}
	}

	string ICssStyleDeclaration.Orphans
	{
		get
		{
			return GetPropertyValue(PropertyNames.Orphans);
		}
		set
		{
			SetProperty(PropertyNames.Orphans, value);
		}
	}

	string ICssStyleDeclaration.Outline
	{
		get
		{
			return GetPropertyValue(PropertyNames.Outline);
		}
		set
		{
			SetProperty(PropertyNames.Outline, value);
		}
	}

	string ICssStyleDeclaration.OutlineColor
	{
		get
		{
			return GetPropertyValue(PropertyNames.OutlineColor);
		}
		set
		{
			SetProperty(PropertyNames.OutlineColor, value);
		}
	}

	string ICssStyleDeclaration.OutlineStyle
	{
		get
		{
			return GetPropertyValue(PropertyNames.OutlineStyle);
		}
		set
		{
			SetProperty(PropertyNames.OutlineStyle, value);
		}
	}

	string ICssStyleDeclaration.OutlineWidth
	{
		get
		{
			return GetPropertyValue(PropertyNames.OutlineWidth);
		}
		set
		{
			SetProperty(PropertyNames.OutlineWidth, value);
		}
	}

	string ICssStyleDeclaration.Overflow
	{
		get
		{
			return GetPropertyValue(PropertyNames.Overflow);
		}
		set
		{
			SetProperty(PropertyNames.Overflow, value);
		}
	}

	string ICssStyleDeclaration.OverflowX
	{
		get
		{
			return GetPropertyValue(PropertyNames.OverflowX);
		}
		set
		{
			SetProperty(PropertyNames.OverflowX, value);
		}
	}

	string ICssStyleDeclaration.OverflowY
	{
		get
		{
			return GetPropertyValue(PropertyNames.OverflowY);
		}
		set
		{
			SetProperty(PropertyNames.OverflowY, value);
		}
	}

	string ICssStyleDeclaration.Padding
	{
		get
		{
			return GetPropertyValue(PropertyNames.Padding);
		}
		set
		{
			SetProperty(PropertyNames.Padding, value);
		}
	}

	string ICssStyleDeclaration.PaddingBottom
	{
		get
		{
			return GetPropertyValue(PropertyNames.PaddingBottom);
		}
		set
		{
			SetProperty(PropertyNames.PaddingBottom, value);
		}
	}

	string ICssStyleDeclaration.PaddingLeft
	{
		get
		{
			return GetPropertyValue(PropertyNames.PaddingLeft);
		}
		set
		{
			SetProperty(PropertyNames.PaddingLeft, value);
		}
	}

	string ICssStyleDeclaration.PaddingRight
	{
		get
		{
			return GetPropertyValue(PropertyNames.PaddingRight);
		}
		set
		{
			SetProperty(PropertyNames.PaddingRight, value);
		}
	}

	string ICssStyleDeclaration.PaddingTop
	{
		get
		{
			return GetPropertyValue(PropertyNames.PaddingTop);
		}
		set
		{
			SetProperty(PropertyNames.PaddingTop, value);
		}
	}

	string ICssStyleDeclaration.PageBreakAfter
	{
		get
		{
			return GetPropertyValue(PropertyNames.PageBreakAfter);
		}
		set
		{
			SetProperty(PropertyNames.PageBreakAfter, value);
		}
	}

	string ICssStyleDeclaration.PageBreakBefore
	{
		get
		{
			return GetPropertyValue(PropertyNames.PageBreakBefore);
		}
		set
		{
			SetProperty(PropertyNames.PageBreakBefore, value);
		}
	}

	string ICssStyleDeclaration.PageBreakInside
	{
		get
		{
			return GetPropertyValue(PropertyNames.PageBreakInside);
		}
		set
		{
			SetProperty(PropertyNames.PageBreakInside, value);
		}
	}

	string ICssStyleDeclaration.Perspective
	{
		get
		{
			return GetPropertyValue(PropertyNames.Perspective);
		}
		set
		{
			SetProperty(PropertyNames.Perspective, value);
		}
	}

	string ICssStyleDeclaration.PerspectiveOrigin
	{
		get
		{
			return GetPropertyValue(PropertyNames.PerspectiveOrigin);
		}
		set
		{
			SetProperty(PropertyNames.PerspectiveOrigin, value);
		}
	}

	string ICssStyleDeclaration.PointerEvents
	{
		get
		{
			return GetPropertyValue(PropertyNames.PointerEvents);
		}
		set
		{
			SetProperty(PropertyNames.PointerEvents, value);
		}
	}

	string ICssStyleDeclaration.Quotes
	{
		get
		{
			return GetPropertyValue(PropertyNames.Quotes);
		}
		set
		{
			SetProperty(PropertyNames.Quotes, value);
		}
	}

	string ICssStyleDeclaration.Position
	{
		get
		{
			return GetPropertyValue(PropertyNames.Position);
		}
		set
		{
			SetProperty(PropertyNames.Position, value);
		}
	}

	string ICssStyleDeclaration.Right
	{
		get
		{
			return GetPropertyValue(PropertyNames.Right);
		}
		set
		{
			SetProperty(PropertyNames.Right, value);
		}
	}

	string ICssStyleDeclaration.RubyAlign
	{
		get
		{
			return GetPropertyValue(PropertyNames.RubyAlign);
		}
		set
		{
			SetProperty(PropertyNames.RubyAlign, value);
		}
	}

	string ICssStyleDeclaration.RubyOverhang
	{
		get
		{
			return GetPropertyValue(PropertyNames.RubyOverhang);
		}
		set
		{
			SetProperty(PropertyNames.RubyOverhang, value);
		}
	}

	string ICssStyleDeclaration.RubyPosition
	{
		get
		{
			return GetPropertyValue(PropertyNames.RubyPosition);
		}
		set
		{
			SetProperty(PropertyNames.RubyPosition, value);
		}
	}

	string ICssStyleDeclaration.Scrollbar3dLightColor
	{
		get
		{
			return GetPropertyValue(PropertyNames.Scrollbar3dLightColor);
		}
		set
		{
			SetProperty(PropertyNames.Scrollbar3dLightColor, value);
		}
	}

	string ICssStyleDeclaration.ScrollbarArrowColor
	{
		get
		{
			return GetPropertyValue(PropertyNames.ScrollbarArrowColor);
		}
		set
		{
			SetProperty(PropertyNames.ScrollbarArrowColor, value);
		}
	}

	string ICssStyleDeclaration.ScrollbarDarkShadowColor
	{
		get
		{
			return GetPropertyValue(PropertyNames.ScrollbarDarkShadowColor);
		}
		set
		{
			SetProperty(PropertyNames.ScrollbarDarkShadowColor, value);
		}
	}

	string ICssStyleDeclaration.ScrollbarFaceColor
	{
		get
		{
			return GetPropertyValue(PropertyNames.ScrollbarFaceColor);
		}
		set
		{
			SetProperty(PropertyNames.ScrollbarFaceColor, value);
		}
	}

	string ICssStyleDeclaration.ScrollbarHighlightColor
	{
		get
		{
			return GetPropertyValue(PropertyNames.ScrollbarHighlightColor);
		}
		set
		{
			SetProperty(PropertyNames.ScrollbarHighlightColor, value);
		}
	}

	string ICssStyleDeclaration.ScrollbarShadowColor
	{
		get
		{
			return GetPropertyValue(PropertyNames.ScrollbarShadowColor);
		}
		set
		{
			SetProperty(PropertyNames.ScrollbarShadowColor, value);
		}
	}

	string ICssStyleDeclaration.ScrollbarTrackColor
	{
		get
		{
			return GetPropertyValue(PropertyNames.ScrollbarTrackColor);
		}
		set
		{
			SetProperty(PropertyNames.ScrollbarTrackColor, value);
		}
	}

	string ICssStyleDeclaration.Stroke
	{
		get
		{
			return GetPropertyValue(PropertyNames.Stroke);
		}
		set
		{
			SetProperty(PropertyNames.Stroke, value);
		}
	}

	string ICssStyleDeclaration.StrokeDasharray
	{
		get
		{
			return GetPropertyValue(PropertyNames.StrokeDasharray);
		}
		set
		{
			SetProperty(PropertyNames.StrokeDasharray, value);
		}
	}

	string ICssStyleDeclaration.StrokeDashoffset
	{
		get
		{
			return GetPropertyValue(PropertyNames.StrokeDashoffset);
		}
		set
		{
			SetProperty(PropertyNames.StrokeDashoffset, value);
		}
	}

	string ICssStyleDeclaration.StrokeLinecap
	{
		get
		{
			return GetPropertyValue(PropertyNames.StrokeLinecap);
		}
		set
		{
			SetProperty(PropertyNames.StrokeLinecap, value);
		}
	}

	string ICssStyleDeclaration.StrokeLinejoin
	{
		get
		{
			return GetPropertyValue(PropertyNames.StrokeLinejoin);
		}
		set
		{
			SetProperty(PropertyNames.StrokeLinejoin, value);
		}
	}

	string ICssStyleDeclaration.StrokeMiterlimit
	{
		get
		{
			return GetPropertyValue(PropertyNames.StrokeMiterlimit);
		}
		set
		{
			SetProperty(PropertyNames.StrokeMiterlimit, value);
		}
	}

	string ICssStyleDeclaration.StrokeOpacity
	{
		get
		{
			return GetPropertyValue(PropertyNames.StrokeOpacity);
		}
		set
		{
			SetProperty(PropertyNames.StrokeOpacity, value);
		}
	}

	string ICssStyleDeclaration.StrokeWidth
	{
		get
		{
			return GetPropertyValue(PropertyNames.StrokeWidth);
		}
		set
		{
			SetProperty(PropertyNames.StrokeWidth, value);
		}
	}

	string ICssStyleDeclaration.TableLayout
	{
		get
		{
			return GetPropertyValue(PropertyNames.TableLayout);
		}
		set
		{
			SetProperty(PropertyNames.TableLayout, value);
		}
	}

	string ICssStyleDeclaration.TextAlign
	{
		get
		{
			return GetPropertyValue(PropertyNames.TextAlign);
		}
		set
		{
			SetProperty(PropertyNames.TextAlign, value);
		}
	}

	string ICssStyleDeclaration.TextAlignLast
	{
		get
		{
			return GetPropertyValue(PropertyNames.TextAlignLast);
		}
		set
		{
			SetProperty(PropertyNames.TextAlignLast, value);
		}
	}

	string ICssStyleDeclaration.TextAnchor
	{
		get
		{
			return GetPropertyValue(PropertyNames.TextAnchor);
		}
		set
		{
			SetProperty(PropertyNames.TextAnchor, value);
		}
	}

	string ICssStyleDeclaration.TextAutospace
	{
		get
		{
			return GetPropertyValue(PropertyNames.TextAutospace);
		}
		set
		{
			SetProperty(PropertyNames.TextAutospace, value);
		}
	}

	string ICssStyleDeclaration.TextDecoration
	{
		get
		{
			return GetPropertyValue(PropertyNames.TextDecoration);
		}
		set
		{
			SetProperty(PropertyNames.TextDecoration, value);
		}
	}

	string ICssStyleDeclaration.TextIndent
	{
		get
		{
			return GetPropertyValue(PropertyNames.TextIndent);
		}
		set
		{
			SetProperty(PropertyNames.TextIndent, value);
		}
	}

	string ICssStyleDeclaration.TextJustify
	{
		get
		{
			return GetPropertyValue(PropertyNames.TextJustify);
		}
		set
		{
			SetProperty(PropertyNames.TextJustify, value);
		}
	}

	string ICssStyleDeclaration.TextOverflow
	{
		get
		{
			return GetPropertyValue(PropertyNames.TextOverflow);
		}
		set
		{
			SetProperty(PropertyNames.TextOverflow, value);
		}
	}

	string ICssStyleDeclaration.TextShadow
	{
		get
		{
			return GetPropertyValue(PropertyNames.TextShadow);
		}
		set
		{
			SetProperty(PropertyNames.TextShadow, value);
		}
	}

	string ICssStyleDeclaration.TextTransform
	{
		get
		{
			return GetPropertyValue(PropertyNames.TextTransform);
		}
		set
		{
			SetProperty(PropertyNames.TextTransform, value);
		}
	}

	string ICssStyleDeclaration.TextUnderlinePosition
	{
		get
		{
			return GetPropertyValue(PropertyNames.TextUnderlinePosition);
		}
		set
		{
			SetProperty(PropertyNames.TextUnderlinePosition, value);
		}
	}

	string ICssStyleDeclaration.Top
	{
		get
		{
			return GetPropertyValue(PropertyNames.Top);
		}
		set
		{
			SetProperty(PropertyNames.Top, value);
		}
	}

	string ICssStyleDeclaration.Transform
	{
		get
		{
			return GetPropertyValue(PropertyNames.Transform);
		}
		set
		{
			SetProperty(PropertyNames.Transform, value);
		}
	}

	string ICssStyleDeclaration.TransformOrigin
	{
		get
		{
			return GetPropertyValue(PropertyNames.TransformOrigin);
		}
		set
		{
			SetProperty(PropertyNames.TransformOrigin, value);
		}
	}

	string ICssStyleDeclaration.TransformStyle
	{
		get
		{
			return GetPropertyValue(PropertyNames.TransformStyle);
		}
		set
		{
			SetProperty(PropertyNames.TransformStyle, value);
		}
	}

	string ICssStyleDeclaration.Transition
	{
		get
		{
			return GetPropertyValue(PropertyNames.Transition);
		}
		set
		{
			SetProperty(PropertyNames.Transition, value);
		}
	}

	string ICssStyleDeclaration.TransitionDelay
	{
		get
		{
			return GetPropertyValue(PropertyNames.TransitionDelay);
		}
		set
		{
			SetProperty(PropertyNames.TransitionDelay, value);
		}
	}

	string ICssStyleDeclaration.TransitionDuration
	{
		get
		{
			return GetPropertyValue(PropertyNames.TransitionDuration);
		}
		set
		{
			SetProperty(PropertyNames.TransitionDuration, value);
		}
	}

	string ICssStyleDeclaration.TransitionProperty
	{
		get
		{
			return GetPropertyValue(PropertyNames.TransitionProperty);
		}
		set
		{
			SetProperty(PropertyNames.TransitionProperty, value);
		}
	}

	string ICssStyleDeclaration.TransitionTimingFunction
	{
		get
		{
			return GetPropertyValue(PropertyNames.TransitionTimingFunction);
		}
		set
		{
			SetProperty(PropertyNames.TransitionTimingFunction, value);
		}
	}

	string ICssStyleDeclaration.UnicodeBidi
	{
		get
		{
			return GetPropertyValue(PropertyNames.UnicodeBidi);
		}
		set
		{
			SetProperty(PropertyNames.UnicodeBidi, value);
		}
	}

	string ICssStyleDeclaration.VerticalAlign
	{
		get
		{
			return GetPropertyValue(PropertyNames.VerticalAlign);
		}
		set
		{
			SetProperty(PropertyNames.VerticalAlign, value);
		}
	}

	string ICssStyleDeclaration.Visibility
	{
		get
		{
			return GetPropertyValue(PropertyNames.Visibility);
		}
		set
		{
			SetProperty(PropertyNames.Visibility, value);
		}
	}

	string ICssStyleDeclaration.WhiteSpace
	{
		get
		{
			return GetPropertyValue(PropertyNames.WhiteSpace);
		}
		set
		{
			SetProperty(PropertyNames.WhiteSpace, value);
		}
	}

	string ICssStyleDeclaration.Widows
	{
		get
		{
			return GetPropertyValue(PropertyNames.Widows);
		}
		set
		{
			SetProperty(PropertyNames.Widows, value);
		}
	}

	string ICssStyleDeclaration.Width
	{
		get
		{
			return GetPropertyValue(PropertyNames.Width);
		}
		set
		{
			SetProperty(PropertyNames.Width, value);
		}
	}

	string ICssStyleDeclaration.WordBreak
	{
		get
		{
			return GetPropertyValue(PropertyNames.WordBreak);
		}
		set
		{
			SetProperty(PropertyNames.WordBreak, value);
		}
	}

	string ICssStyleDeclaration.WordSpacing
	{
		get
		{
			return GetPropertyValue(PropertyNames.WordSpacing);
		}
		set
		{
			SetProperty(PropertyNames.WordSpacing, value);
		}
	}

	string ICssStyleDeclaration.WordWrap
	{
		get
		{
			return GetPropertyValue(PropertyNames.WordWrap);
		}
		set
		{
			SetProperty(PropertyNames.WordWrap, value);
		}
	}

	string ICssStyleDeclaration.WritingMode
	{
		get
		{
			return GetPropertyValue(PropertyNames.WritingMode);
		}
		set
		{
			SetProperty(PropertyNames.WritingMode, value);
		}
	}

	string ICssStyleDeclaration.ZIndex
	{
		get
		{
			return GetPropertyValue(PropertyNames.ZIndex);
		}
		set
		{
			SetProperty(PropertyNames.ZIndex, value);
		}
	}

	string ICssStyleDeclaration.Zoom
	{
		get
		{
			return GetPropertyValue(PropertyNames.Zoom);
		}
		set
		{
			SetProperty(PropertyNames.Zoom, value);
		}
	}

	public event Action<string> Changed;

	private CssStyleDeclaration(CssRule parent, CssParser parser)
	{
		_parent = parent;
		_parser = parser;
	}

	internal CssStyleDeclaration(CssParser parser)
		: this(null, parser)
	{
	}

	internal CssStyleDeclaration()
		: this(null, null)
	{
	}

	internal CssStyleDeclaration(CssRule parent)
		: this(parent, parent.Parser)
	{
	}

	public void Update(string value)
	{
		if (IsReadOnly)
		{
			throw new DomException(DomError.NoModificationAllowed);
		}
		Clear();
		if (!string.IsNullOrEmpty(value))
		{
			_parser.AppendDeclarations(this, value);
		}
	}

	public override void ToCss(TextWriter writer, IStyleFormatter formatter)
	{
		List<string> list = new List<string>();
		List<string> serialized = new List<string>();
		foreach (CssProperty declaration in Declarations)
		{
			string name = declaration.Name;
			if (IsStrictMode)
			{
				if (serialized.Contains(name))
				{
					continue;
				}
				IEnumerable<string> shorthands = Factory.Properties.GetShorthands(name);
				if (shorthands.Any())
				{
					List<CssProperty> list2 = Declarations.Where((CssProperty m) => !serialized.Contains(m.Name)).ToList();
					foreach (string item in shorthands.OrderByDescending((string m) => Factory.Properties.GetLonghands(m).Count()))
					{
						CssShorthandProperty cssShorthandProperty = Factory.Properties.CreateShorthand(item);
						string[] properties = Factory.Properties.GetLonghands(item);
						CssProperty[] array = list2.Where((CssProperty m) => properties.Contains(m.Name)).ToArray();
						if (array.Length == 0)
						{
							continue;
						}
						int num = array.Count((CssProperty m) => m.IsImportant);
						if ((num > 0 && num != array.Length) || properties.Length != array.Length)
						{
							continue;
						}
						string value = cssShorthandProperty.Stringify(array);
						if (!string.IsNullOrEmpty(value))
						{
							list.Add(CssStyleFormatter.Instance.Declaration(item, value, num != 0));
							CssProperty[] array2 = array;
							foreach (CssProperty cssProperty in array2)
							{
								serialized.Add(cssProperty.Name);
								list2.Remove(cssProperty);
							}
						}
					}
				}
				if (serialized.Contains(name))
				{
					continue;
				}
				serialized.Add(name);
			}
			list.Add(declaration.ToCss(formatter));
		}
		writer.Write(formatter.Declarations(list));
	}

	public string RemoveProperty(string propertyName)
	{
		if (!IsReadOnly)
		{
			string propertyValue = GetPropertyValue(propertyName);
			RemovePropertyByName(propertyName);
			RaiseChanged();
			return propertyValue;
		}
		throw new DomException(DomError.NoModificationAllowed);
	}

	private void RemovePropertyByName(string propertyName)
	{
		foreach (CssProperty declaration in Declarations)
		{
			if (declaration.Name.Is(propertyName))
			{
				RemoveChild(declaration);
				break;
			}
		}
		if (IsStrictMode && Factory.Properties.IsShorthand(propertyName))
		{
			string[] longhands = Factory.Properties.GetLonghands(propertyName);
			foreach (string propertyName2 in longhands)
			{
				RemovePropertyByName(propertyName2);
			}
		}
	}

	public string GetPropertyPriority(string propertyName)
	{
		CssProperty property = GetProperty(propertyName);
		if (property != null && property.IsImportant)
		{
			return Keywords.Important;
		}
		if (IsStrictMode && Factory.Properties.IsShorthand(propertyName))
		{
			string[] longhands = Factory.Properties.GetLonghands(propertyName);
			foreach (string propertyName2 in longhands)
			{
				if (!GetPropertyPriority(propertyName2).Isi(Keywords.Important))
				{
					return string.Empty;
				}
			}
			return Keywords.Important;
		}
		return string.Empty;
	}

	public string GetPropertyValue(string propertyName)
	{
		CssProperty property = GetProperty(propertyName);
		if (property == null)
		{
			if (IsStrictMode && Factory.Properties.IsShorthand(propertyName))
			{
				CssShorthandProperty cssShorthandProperty = Factory.Properties.CreateShorthand(propertyName);
				string[] longhands = Factory.Properties.GetLonghands(propertyName);
				List<CssProperty> list = new List<CssProperty>();
				string[] array = longhands;
				foreach (string name in array)
				{
					property = GetProperty(name);
					if (property == null)
					{
						return string.Empty;
					}
					list.Add(property);
				}
				return cssShorthandProperty.Stringify(list.ToArray());
			}
			return string.Empty;
		}
		return property.Value;
	}

	public void SetPropertyValue(string propertyName, string propertyValue)
	{
		SetProperty(propertyName, propertyValue);
	}

	public void SetPropertyPriority(string propertyName, string priority)
	{
		if (!IsReadOnly)
		{
			if (!string.IsNullOrEmpty(priority) && !priority.Isi(Keywords.Important))
			{
				return;
			}
			bool isImportant = !string.IsNullOrEmpty(priority);
			IEnumerable<string> enumerable;
			if (!IsStrictMode || !Factory.Properties.IsShorthand(propertyName))
			{
				enumerable = Enumerable.Repeat(propertyName, 1);
			}
			else
			{
				IEnumerable<string> longhands = Factory.Properties.GetLonghands(propertyName);
				enumerable = longhands;
			}
			{
				foreach (string item in enumerable)
				{
					CssProperty property = GetProperty(item);
					if (property != null)
					{
						property.IsImportant = isImportant;
					}
				}
				return;
			}
		}
		throw new DomException(DomError.NoModificationAllowed);
	}

	public void SetProperty(string propertyName, string propertyValue, string priority = null)
	{
		if (IsReadOnly)
		{
			throw new DomException(DomError.NoModificationAllowed);
		}
		if (!string.IsNullOrEmpty(propertyValue))
		{
			if (priority != null && !priority.Isi(Keywords.Important))
			{
				return;
			}
			CssValue cssValue = _parser.ParseValue(propertyValue);
			if (cssValue != null)
			{
				CssProperty cssProperty = CreateProperty(propertyName);
				if (cssProperty != null && cssProperty.TrySetValue(cssValue))
				{
					cssProperty.IsImportant = priority != null;
					SetProperty(cssProperty);
					RaiseChanged();
				}
			}
		}
		else
		{
			RemoveProperty(propertyName);
		}
	}

	internal CssProperty CreateProperty(string propertyName)
	{
		CssProperty property = GetProperty(propertyName);
		if (property != null)
		{
			return property;
		}
		property = Factory.Properties.Create(propertyName);
		if (property != null || IsStrictMode)
		{
			return property;
		}
		return new CssUnknownProperty(propertyName);
	}

	internal CssProperty GetProperty(string name)
	{
		return Declarations.Where((CssProperty m) => m.Name.Isi(name)).FirstOrDefault();
	}

	internal void SetProperty(CssProperty property)
	{
		if (property is CssShorthandProperty)
		{
			SetShorthand((CssShorthandProperty)property);
		}
		else
		{
			SetLonghand(property);
		}
	}

	internal void SetDeclarations(IEnumerable<CssProperty> decls)
	{
		ChangeDeclarations(decls, (CssProperty m) => false, (CssProperty o, CssProperty n) => !o.IsImportant || n.IsImportant);
	}

	internal void UpdateDeclarations(IEnumerable<CssProperty> decls)
	{
		ChangeDeclarations(decls, (CssProperty m) => !m.CanBeInherited, (CssProperty o, CssProperty n) => o.IsInherited);
	}

	private void ChangeDeclarations(IEnumerable<CssProperty> decls, Predicate<CssProperty> defaultSkip, Func<CssProperty, CssProperty, bool> removeExisting)
	{
		List<CssProperty> list = new List<CssProperty>();
		foreach (CssProperty decl in decls)
		{
			bool flag = defaultSkip(decl);
			foreach (CssProperty declaration in Declarations)
			{
				if (declaration.Name.Is(decl.Name))
				{
					if (removeExisting(declaration, decl))
					{
						RemoveChild(declaration);
					}
					else
					{
						flag = true;
					}
					break;
				}
			}
			if (!flag)
			{
				list.Add(decl);
			}
		}
		foreach (CssProperty item in list)
		{
			AppendChild(item);
		}
	}

	private void SetLonghand(CssProperty property)
	{
		foreach (CssProperty declaration in Declarations)
		{
			if (declaration.Name.Is(property.Name))
			{
				RemoveChild(declaration);
				break;
			}
		}
		AppendChild(property);
	}

	private void SetShorthand(CssShorthandProperty shorthand)
	{
		CssProperty[] array = Factory.Properties.CreateLonghandsFor(shorthand.Name);
		shorthand.Export(array);
		CssProperty[] array2 = array;
		foreach (CssProperty longhand in array2)
		{
			SetLonghand(longhand);
		}
	}

	private void RaiseChanged()
	{
		if (this.Changed != null)
		{
			this.Changed(CssText);
		}
	}

	public IEnumerator<ICssProperty> GetEnumerator()
	{
		return Declarations.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
