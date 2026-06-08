using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class CssBoxModelUtils
{
	private static List<Length.LengthType> unitConversionOrder = new List<Length.LengthType>
	{
		Length.LengthType.Pica,
		Length.LengthType.Point,
		Length.LengthType.Pixel,
		Length.LengthType.Inch,
		Length.LengthType.Cm,
		Length.LengthType.Mm
	};

	private Length.LengthType _boxModelUnit;

	private Browser _browser;

	private ConverterLog _converterLog;

	private List<string> _controlsWhichDoNotSupportBoxModelConversion = InitializeUnsupportedControlsList();

	public Length.LengthType BoxModelUnit
	{
		get
		{
			return _boxModelUnit;
		}
		set
		{
			_boxModelUnit = value;
		}
	}

	internal CssBoxModelUtils(ConverterLog converterLog, Browser browser)
	{
		_boxModelUnit = Length.LengthType.Uninitialized;
		_browser = browser;
		_converterLog = converterLog;
	}

	private Length GetStyleLength(AspxControl control, string cssStyle, CssClassType cssClassType, bool searchAncestors, bool convertToBoxModelUnit)
	{
		Length length = new Length();
		string text = null;
		if (control.CssClasses.ClassReferences.ContainsKey(cssClassType))
		{
			foreach (RuleSet item in control.CssClasses.ClassReferences[cssClassType])
			{
				if (item.Style.Declarations.ContainsKey(cssStyle))
				{
					text = item.Style.Declarations[cssStyle];
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = control.GetStyleProperty(cssStyle, CssStyleSearchOptions.Default) as string;
		}
		if (string.IsNullOrEmpty(text) && searchAncestors)
		{
			text = control.GetStyleProperty(cssStyle, CssStyleSearchOptions.SearchAncestors) as string;
		}
		if (!string.IsNullOrEmpty(text))
		{
			CssScanner scanner = new CssScanner(_converterLog, control.LogLocation, text);
			length.Parse(scanner);
		}
		if (convertToBoxModelUnit && length.Initialized)
		{
			length = ConvertLengthToBoxModelUnit(length);
		}
		return length;
	}

	internal Length GetWidthLength(AspxControl control, CssClassType cssClassType)
	{
		return GetStyleLength(control, "width", cssClassType, searchAncestors: false, convertToBoxModelUnit: true);
	}

	internal Length GetHeightLength(AspxControl control, CssClassType cssClassType)
	{
		return GetStyleLength(control, "height", cssClassType, searchAncestors: false, convertToBoxModelUnit: true);
	}

	internal Length GetMinHeightLength(AspxControl control, CssClassType cssClassType)
	{
		return GetStyleLength(control, "min-height", cssClassType, searchAncestors: false, convertToBoxModelUnit: true);
	}

	internal Length GetFontSizeLength(AspxControl control, CssClassType cssClassType)
	{
		return GetStyleLength(control, "font-size", cssClassType, searchAncestors: true, convertToBoxModelUnit: false);
	}

	internal static Thickness GetSideMarginThickness(AspxControl control, CssClassType cssClassType)
	{
		Thickness result = new Thickness();
		if (control.CssClasses.ClassReferences.ContainsKey(cssClassType))
		{
			foreach (RuleSet item in control.CssClasses.ClassReferences[cssClassType])
			{
				if (item.Style.Margin.Initialized)
				{
					result = item.Style.Margin;
				}
			}
		}
		return result;
	}

	internal Length GetSideMarginProperty(AspxControl control, string property)
	{
		Length length = new Length(0.0, _boxModelUnit);
		Thickness sideMarginThickness = GetSideMarginThickness(control, CssClassType.Normal);
		if (sideMarginThickness.Initialized)
		{
			switch (property)
			{
			case "margin-left":
				if (sideMarginThickness.LeftInitialized)
				{
					length = sideMarginThickness.Left;
				}
				break;
			case "margin-top":
				if (sideMarginThickness.TopInitialized)
				{
					length = sideMarginThickness.Top;
				}
				break;
			case "margin-right":
				if (sideMarginThickness.RightInitialized)
				{
					length = sideMarginThickness.Right;
				}
				break;
			case "margin-bottom":
				if (sideMarginThickness.BottomInitialized)
				{
					length = sideMarginThickness.Bottom;
				}
				break;
			}
			length = ConvertLengthToBoxModelUnit(length);
		}
		return length;
	}

	internal static Thickness GetSidePaddingThickness(AspxControl control, CssClassType cssClassType)
	{
		Thickness thickness = new Thickness();
		if (control.CssClasses.ClassReferences.ContainsKey(cssClassType))
		{
			foreach (RuleSet item in control.CssClasses.ClassReferences[cssClassType])
			{
				if (item.Style.Padding.AllValuesInitialized)
				{
					thickness = item.Style.Padding.Clone();
					continue;
				}
				if (item.Style.Padding.LeftInitialized)
				{
					thickness.Left = item.Style.Padding.Left;
				}
				if (item.Style.Padding.RightInitialized)
				{
					thickness.Right = item.Style.Padding.Right;
				}
				if (item.Style.Padding.TopInitialized)
				{
					thickness.Top = item.Style.Padding.Top;
				}
				if (item.Style.Padding.BottomInitialized)
				{
					thickness.Bottom = item.Style.Padding.Bottom;
				}
			}
		}
		if (thickness.LeftInitialized || thickness.RightInitialized || thickness.TopInitialized || thickness.BottomInitialized)
		{
			thickness.Initialized = true;
		}
		return thickness;
	}

	internal Length GetSidePaddingProperty(AspxControl control, string property)
	{
		Length length = new Length(0.0, _boxModelUnit);
		Thickness sidePaddingThickness = GetSidePaddingThickness(control, CssClassType.Normal);
		if (sidePaddingThickness.Initialized)
		{
			switch (property)
			{
			case "padding-left":
				if (sidePaddingThickness.LeftInitialized)
				{
					length = sidePaddingThickness.Left;
				}
				break;
			case "padding-top":
				if (sidePaddingThickness.TopInitialized)
				{
					length = sidePaddingThickness.Top;
				}
				break;
			case "padding-right":
				if (sidePaddingThickness.RightInitialized)
				{
					length = sidePaddingThickness.Right;
				}
				break;
			case "padding-bottom":
				if (sidePaddingThickness.BottomInitialized)
				{
					length = sidePaddingThickness.Bottom;
				}
				break;
			}
			length = ConvertLengthToBoxModelUnit(length);
		}
		return length;
	}

	internal static Thickness GetSideBorderThickness(AspxControl control, CssClassType cssClassType)
	{
		Thickness thickness = new Thickness();
		if (control.CssClasses.ClassReferences.ContainsKey(cssClassType))
		{
			foreach (RuleSet item in control.CssClasses.ClassReferences[cssClassType])
			{
				if (item.Style.Border.Initialized && item.Style.Border.Width.Initialized)
				{
					if (item.Style.Declarations.ContainsKey("border-style") && item.Style.Declarations["border-style"] == "none")
					{
						thickness = new Thickness();
					}
					if (!item.Style.Border.Style.LeftInitialized || (item.Style.Border.Style.LeftInitialized && item.Style.Border.Style.Left.Type != BorderStyle.StyleType.None))
					{
						thickness.Left = item.Style.Border.Width.Left;
					}
					if (!item.Style.Border.Style.RightInitialized || (item.Style.Border.Style.RightInitialized && item.Style.Border.Style.Right.Type != BorderStyle.StyleType.None))
					{
						thickness.Right = item.Style.Border.Width.Right;
					}
					if (!item.Style.Border.Style.TopInitialized || (item.Style.Border.Style.TopInitialized && item.Style.Border.Style.Top.Type != BorderStyle.StyleType.None))
					{
						thickness.Top = item.Style.Border.Width.Top;
					}
					if (!item.Style.Border.Style.BottomInitialized || (item.Style.Border.Style.BottomInitialized && item.Style.Border.Style.Bottom.Type != BorderStyle.StyleType.None))
					{
						thickness.Bottom = item.Style.Border.Width.Bottom;
					}
				}
			}
		}
		thickness.Initialized = thickness.LeftInitialized || thickness.RightInitialized || thickness.TopInitialized || thickness.BottomInitialized;
		return thickness;
	}

	internal Length GetSideBorderProperty(AspxControl control, string property)
	{
		Length length = new Length(0.0, _boxModelUnit);
		Thickness sideBorderThickness = GetSideBorderThickness(control, CssClassType.Normal);
		switch (property)
		{
		case "border-left":
		case "border-left-width":
			if (sideBorderThickness.LeftInitialized)
			{
				length = sideBorderThickness.Left;
			}
			break;
		case "border-top":
		case "border-top-width":
			if (sideBorderThickness.TopInitialized)
			{
				length = sideBorderThickness.Top;
			}
			break;
		case "border-right":
		case "border-right-width":
			if (sideBorderThickness.RightInitialized)
			{
				length = sideBorderThickness.Right;
			}
			break;
		case "border-bottom":
		case "border-bottom-width":
			if (sideBorderThickness.BottomInitialized)
			{
				length = sideBorderThickness.Bottom;
			}
			break;
		}
		if (length.Initialized)
		{
			length = ConvertRelativeBorderUnit(length);
			length = ConvertLengthToBoxModelUnit(length);
		}
		return length;
	}

	internal Length ConvertToStandardHeight(AspxControl control, Length quirksModeHeight)
	{
		Length length = new Length(quirksModeHeight);
		length = ConvertLengthToBoxModelUnit(length);
		if (!_controlsWhichDoNotSupportBoxModelConversion.Contains(control.Name))
		{
			length.Value -= GetSidePaddingProperty(control, "padding-top").Value;
			length.Value -= GetSidePaddingProperty(control, "padding-bottom").Value;
			length.Value -= GetSideBorderProperty(control, "border-top-width").Value;
			length.Value -= GetSideBorderProperty(control, "border-bottom-width").Value;
			length.Value = Math.Max(0.0, length.Value);
		}
		return length;
	}

	internal Length ConvertToStandardWidth(AspxControl control, Length quirksModeWidth)
	{
		Length length = new Length(quirksModeWidth);
		length = ConvertLengthToBoxModelUnit(length);
		if (!_controlsWhichDoNotSupportBoxModelConversion.Contains(control.Name))
		{
			length.Value -= GetSidePaddingProperty(control, "padding-left").Value;
			length.Value -= GetSidePaddingProperty(control, "padding-right").Value;
			length.Value -= GetSideBorderProperty(control, "border-left-width").Value;
			length.Value -= GetSideBorderProperty(control, "border-right-width").Value;
			length.Value = Math.Max(0.0, length.Value);
		}
		return length;
	}

	internal static string ConvertRelativeFontSizeUnit(string fontSize)
	{
		string text = null;
		if (!string.IsNullOrEmpty(fontSize))
		{
			switch (fontSize)
			{
			case "xx-small":
				text = "7.5pt";
				break;
			case "x-small":
				text = "10pt";
				break;
			case "small":
				text = "12pt";
				break;
			case "medium":
				text = "13.5pt";
				break;
			case "large":
				text = "18pt";
				break;
			case "x-large":
				text = "24pt";
				break;
			case "xx-large":
				text = "36pt";
				break;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = fontSize;
		}
		return text;
	}

	internal Length ConvertRelativeBorderUnit(Length length)
	{
		Length length2 = new Length(length);
		if (_browser.RootBrowserType == BrowserType.IE)
		{
			if (length.Type == Length.LengthType.Thin)
			{
				length2.Value = 2.0;
				length2.Type = Length.LengthType.Pixel;
			}
			else if (length.Type == Length.LengthType.Medium)
			{
				length2.Value = 4.0;
				length2.Type = Length.LengthType.Pixel;
			}
			else if (length.Type == Length.LengthType.Thick)
			{
				length2.Value = 6.0;
				length2.Type = Length.LengthType.Pixel;
			}
		}
		else if (_browser.RootBrowserType == BrowserType.Netscape)
		{
			if (length.Type == Length.LengthType.Thin)
			{
				length2.Value = 1.0;
				length2.Type = Length.LengthType.Pixel;
			}
			else if (length.Type == Length.LengthType.Medium)
			{
				length2.Value = 3.0;
				length2.Type = Length.LengthType.Pixel;
			}
			else if (length.Type == Length.LengthType.Thick)
			{
				length2.Value = 5.0;
				length2.Type = Length.LengthType.Pixel;
			}
		}
		return ConvertLengthToBoxModelUnit(length2);
	}

	internal static Thickness ConvertRelativePercentUnit(Thickness thickness)
	{
		if (thickness.LeftInitialized && thickness.Left.Type == Length.LengthType.Percent)
		{
			thickness.Left.Value = 1.0;
			thickness.Left.Type = Length.LengthType.Pixel;
		}
		if (thickness.TopInitialized && thickness.Top.Type == Length.LengthType.Percent)
		{
			thickness.Top.Value = 1.0;
			thickness.Top.Type = Length.LengthType.Pixel;
		}
		if (thickness.LeftInitialized && thickness.Left.Type == Length.LengthType.Percent)
		{
			thickness.Left.Value = 1.0;
			thickness.Left.Type = Length.LengthType.Pixel;
		}
		if (thickness.LeftInitialized && thickness.Left.Type == Length.LengthType.Percent)
		{
			thickness.Left.Value = 1.0;
			thickness.Left.Type = Length.LengthType.Pixel;
		}
		return thickness;
	}

	internal Length ConvertFontBasedLengthToBoxModelUnit(Length controlLength, Length fontLength)
	{
		Length length = new Length();
		if (controlLength.Initialized && fontLength.Initialized && (controlLength.Type == Length.LengthType.Em || controlLength.Type == Length.LengthType.Ex))
		{
			if (controlLength.Type == Length.LengthType.Em)
			{
				length.Value = fontLength.Value * controlLength.Value;
				length.Value = Math.Round(length.Value);
			}
			else if (controlLength.Type == Length.LengthType.Ex)
			{
				length.Value = fontLength.Value / 2.0 * controlLength.Value;
				length.Value = Math.Round(length.Value);
			}
			length.Type = fontLength.Type;
			length = ConvertLengthToBoxModelUnit(length);
		}
		return length;
	}

	internal Length ConvertLengthToBoxModelUnit(Length length)
	{
		return ConvertLengthToBoxModelUnit(length, _boxModelUnit);
	}

	internal static Length ConvertLengthToBoxModelUnit(Length length, Length.LengthType targetUnit)
	{
		if (length == null)
		{
			length = new Length();
			length.Value = 0.0;
			length.Type = Length.LengthType.Pixel;
		}
		Length length2 = new Length();
		if (unitConversionOrder.Contains(targetUnit) && unitConversionOrder.Contains(length.Type))
		{
			length2.Value = length.Value;
			length2.Type = length.Type;
			bool flag = unitConversionOrder.IndexOf(targetUnit) > unitConversionOrder.IndexOf(length.Type);
			while (length2.Type != targetUnit)
			{
				if (length2.Type == Length.LengthType.Pica)
				{
					if (!flag)
					{
						break;
					}
					length2.Value *= 12.0;
					length2.Type = Length.LengthType.Point;
				}
				else if (length2.Type == Length.LengthType.Point)
				{
					if (flag)
					{
						length2.Value *= 1.3333333333333333;
						length2.Type = Length.LengthType.Pixel;
					}
					else
					{
						length2.Value /= 12.0;
						length2.Type = Length.LengthType.Pica;
					}
				}
				else if (length2.Type == Length.LengthType.Pixel)
				{
					if (flag)
					{
						length2.Value /= 96.0;
						length2.Type = Length.LengthType.Inch;
					}
					else
					{
						length2.Value *= 1.3333333333333333;
						length2.Type = Length.LengthType.Point;
					}
				}
				else if (length2.Type == Length.LengthType.Inch)
				{
					if (flag)
					{
						length2.Value *= 2.54;
						length2.Type = Length.LengthType.Cm;
					}
					else
					{
						length2.Value *= 96.0;
						length2.Type = Length.LengthType.Pixel;
					}
				}
				else if (length2.Type == Length.LengthType.Cm)
				{
					if (flag)
					{
						length2.Value *= 10.0;
						length2.Type = Length.LengthType.Mm;
					}
					else
					{
						length2.Value /= 2.54;
						length2.Type = Length.LengthType.Inch;
					}
				}
				else
				{
					if (length2.Type != Length.LengthType.Mm || flag)
					{
						break;
					}
					length2.Value /= 10.0;
					length2.Type = Length.LengthType.Cm;
				}
			}
		}
		_ = length2.Initialized;
		return length2;
	}

	private static List<string> InitializeUnsupportedControlsList()
	{
		List<string> list = new List<string>();
		list.Add("RadioButton");
		list.Add("CheckBox");
		list.Add("Button");
		list.Add("RichTextCollection");
		return list;
	}

	internal static void Remove100PercentWidth(CssStyleSheet cssStyleSheet, AspxControl control, AspxControlCssClasses controlCssClasses)
	{
		AspxInfoPathControl aspxInfoPathControl = control as AspxInfoPathControl;
		AspxControlCssClasses aspxControlCssClasses = ComputeControlCssClassesWithout100PercentWidth(cssStyleSheet, controlCssClasses);
		if (aspxInfoPathControl != null)
		{
			if (aspxInfoPathControl.WrappedCssClasses == controlCssClasses)
			{
				aspxInfoPathControl.WrappedCssClasses = aspxControlCssClasses;
			}
			else
			{
				aspxInfoPathControl.CssClasses = aspxControlCssClasses;
			}
		}
		else
		{
			control.CssClasses = aspxControlCssClasses;
		}
	}

	private static AspxControlCssClasses ComputeControlCssClassesWithout100PercentWidth(CssStyleSheet cssStyleSheet, AspxControlCssClasses controlCssClasses)
	{
		AspxControlCssClasses aspxControlCssClasses = new AspxControlCssClasses();
		CssClassType[] cssClassTypes = AspxControlCssClasses.CssClassTypes;
		foreach (CssClassType cssClassType in cssClassTypes)
		{
			if (cssClassType == CssClassType.Normal || cssClassType == CssClassType.Error)
			{
				foreach (RuleSet item2 in controlCssClasses.ClassReferences[cssClassType])
				{
					RuleSet item = item2.Remove100PercentWidth();
					aspxControlCssClasses.ClassReferences[cssClassType].Add(item);
					RuleSetType key = cssStyleSheet.FindTypeOfRuleSet(item2);
					cssStyleSheet.RuleSets[key].Add(item);
				}
			}
			else
			{
				aspxControlCssClasses.ClassReferences[cssClassType] = controlCssClasses.ClassReferences[cssClassType];
			}
		}
		return aspxControlCssClasses;
	}

	internal static void FixUpDisplayStyle(AspxControlCssClasses controlClasses, bool has100PercentWidth, Solution solution)
	{
		string styleValue = ((!has100PercentWidth) ? "inline-block" : "block");
		controlClasses.SetStyle(CssClassType.Normal, "display", styleValue, solution);
	}

	internal static void SetDisplayStyleInAncestorUpToControlLevel(AspxInfoPathControl control, string displayStyle, Solution solution)
	{
		AspxControl parent = control.Parent;
		while (!(parent.Name == "div") && !CssStandardModeRenderVisitor.ControlIsTableCell(parent))
		{
			parent.CssClasses?.SetStyle(CssClassType.Normal, "display", displayStyle, solution);
			parent = parent.Parent;
		}
	}

	internal static void MovePadding(AspxControlCssClasses fromCssClasses, AspxControlCssClasses toCssClasses)
	{
		CssClassType[] cssClassTypes = AspxControlCssClasses.CssClassTypes;
		foreach (CssClassType key in cssClassTypes)
		{
			Thickness thickness = null;
			foreach (RuleSet item in fromCssClasses.ClassReferences[key])
			{
				if (item.Style.Padding.Initialized)
				{
					thickness = item.Style.Padding.Clone();
					item.Style.Padding.AllSides = new Length(0.0, Length.LengthType.Pixel);
				}
			}
			if (thickness == null)
			{
				continue;
			}
			if (toCssClasses.ClassReferences[key].Count == 0)
			{
				toCssClasses.ClassReferences[key].Add(new RuleSet());
			}
			foreach (RuleSet item2 in toCssClasses.ClassReferences[key])
			{
				item2.Style.Padding = thickness;
			}
		}
	}

	internal static void MoveBorder(AspxControlCssClasses fromCssClasses, AspxControlCssClasses toCssClasses)
	{
		MoveBorder(fromCssClasses, toCssClasses, BorderStyle.StyleType.None);
	}

	internal static void MoveBorder(AspxControlCssClasses fromCssClasses, AspxControlCssClasses toCssClasses, BorderStyle.StyleType BorderStyleType)
	{
		CssClassType[] cssClassTypes = AspxControlCssClasses.CssClassTypes;
		foreach (CssClassType key in cssClassTypes)
		{
			Border border = null;
			foreach (RuleSet item in fromCssClasses.ClassReferences[key])
			{
				if (item.Style.Border.Initialized)
				{
					border = item.Style.Border.Clone();
					item.Style.Border.Width.AllSides = new Length(0.0, Length.LengthType.Pixel);
					if (BorderStyleType != BorderStyle.StyleType.None)
					{
						item.Style.Border.Style.AllSides = new BorderStyle(BorderStyleType);
					}
				}
			}
			if (border == null)
			{
				continue;
			}
			if (toCssClasses.ClassReferences[key].Count == 0)
			{
				toCssClasses.ClassReferences[key].Add(new RuleSet());
			}
			foreach (RuleSet item2 in toCssClasses.ClassReferences[key])
			{
				item2.Style.Border = border;
			}
		}
	}

	internal static void MoveMargins(AspxControlCssClasses fromCssClasses, AspxControlCssClasses toCssClasses)
	{
		CssClassType[] cssClassTypes = AspxControlCssClasses.CssClassTypes;
		foreach (CssClassType key in cssClassTypes)
		{
			Thickness thickness = null;
			foreach (RuleSet item in fromCssClasses.ClassReferences[key])
			{
				if (item.Style.Margin.Initialized)
				{
					thickness = item.Style.Margin.Clone();
					item.Style.Margin.AllSides = new Length(0.0, Length.LengthType.Pixel);
				}
			}
			if (thickness == null)
			{
				continue;
			}
			if (toCssClasses.ClassReferences[key].Count == 0)
			{
				toCssClasses.ClassReferences[key].Add(new RuleSet());
			}
			foreach (RuleSet item2 in toCssClasses.ClassReferences[key])
			{
				item2.Style.Margin = thickness;
			}
		}
	}

	internal static void CopyStyle(AspxControlCssClasses fromCssClasses, AspxControlCssClasses toCssClasses, string cssStyle)
	{
		CssClassType[] cssClassTypes = AspxControlCssClasses.CssClassTypes;
		foreach (CssClassType cssClassType in cssClassTypes)
		{
			CssStyle effectiveCssStyle = fromCssClasses.GetEffectiveCssStyle(cssClassType, cssStyle);
			if (effectiveCssStyle != null && effectiveCssStyle.Declarations.TryGetValue(cssStyle, out var value))
			{
				int num = toCssClasses.ClassReferences[cssClassType].Count;
				if (num == 0)
				{
					toCssClasses.ClassReferences[cssClassType].Add(new RuleSet());
					num++;
				}
				toCssClasses.ClassReferences[cssClassType][num - 1].Style.Declarations[cssStyle] = value;
			}
		}
	}

	internal static void TurnDefaultBorders(AspxControlCssClasses cssClasses, CssClassType cssClassType)
	{
		foreach (RuleSet item in cssClasses.ClassReferences[cssClassType])
		{
			item.Style.Border = new Border();
		}
	}

	internal static void PreserveDefaultBrowserMargins(AspxControlCssClasses controlClasses)
	{
		CssClassType[] cssClassTypes = AspxControlCssClasses.CssClassTypes;
		foreach (CssClassType key in cssClassTypes)
		{
			foreach (RuleSet item in controlClasses.ClassReferences[key])
			{
				Thickness margin = item.Style.Margin;
				if (margin.AllValuesEqual && margin.Left.Value == 0.0 && margin.Left.Type == Length.LengthType.Pixel)
				{
					margin.Initialized = false;
				}
			}
		}
	}

	internal static void TransformBordersToOutlines(AspxControlCssClasses fromClasses, AspxControlCssClasses toClasses)
	{
		CssClassType[] cssClassTypes = AspxControlCssClasses.CssClassTypes;
		foreach (CssClassType key in cssClassTypes)
		{
			Border border = null;
			foreach (RuleSet item in fromClasses.ClassReferences[key])
			{
				Border border2 = item.Style.Border;
				if (border2.Initialized && (border2.Color.AllValuesEqual || !border2.Color.Initialized) && (border2.Width.AllValuesEqual || !border2.Width.Initialized) && (border2.Style.AllValuesEqual || !border2.Style.Initialized))
				{
					border = border2.Clone();
					item.Style.Border.Width.AllSides = new Length(0.0, Length.LengthType.Pixel);
				}
			}
			if (border == null)
			{
				continue;
			}
			using TextWriter textWriter = new StringWriter(CultureInfo.InvariantCulture);
			if (border.Color.Initialized)
			{
				border.Color.Left.Render(textWriter);
				textWriter.Write(' ');
			}
			if (border.Width.Initialized)
			{
				border.Width.Left.Render(textWriter);
				textWriter.Write(' ');
			}
			if (border.Style.Initialized)
			{
				border.Style.Left.Render(textWriter);
			}
			int num = toClasses.ClassReferences[key].Count;
			if (num == 0)
			{
				toClasses.ClassReferences[key].Add(new RuleSet());
				num++;
			}
			toClasses.ClassReferences[key][num - 1].Style.Declarations["outline"] = textWriter.ToString();
		}
	}

	internal static void FixMarginsAfterTransformationOfBordersToOutline(AspxControlCssClasses controlClasses)
	{
		CssClassType[] cssClassTypes = AspxControlCssClasses.CssClassTypes;
		foreach (CssClassType cssClassType in cssClassTypes)
		{
			if (cssClassType == CssClassType.Normal)
			{
				continue;
			}
			foreach (RuleSet item in controlClasses.ClassReferences[cssClassType])
			{
				item.Style.Margin.Initialized = false;
			}
		}
	}

	internal static void DropBorders(AspxControlCssClasses controlClasses)
	{
		CssClassType[] cssClassTypes = AspxControlCssClasses.CssClassTypes;
		foreach (CssClassType key in cssClassTypes)
		{
			foreach (RuleSet item in controlClasses.ClassReferences[key])
			{
				item.Style.Border = new Border();
			}
		}
	}

	internal static void EnsureThickness(Thickness thickness, int minLength)
	{
		if (thickness.Initialized)
		{
			if (thickness.AllValuesEqual)
			{
				thickness.AllSides = EnsureLength(thickness.Left, minLength);
				return;
			}
			thickness.Left = EnsureLength(thickness.Left, minLength);
			thickness.Right = EnsureLength(thickness.Right, minLength);
			thickness.Top = EnsureLength(thickness.Top, minLength);
			thickness.Bottom = EnsureLength(thickness.Bottom, minLength);
		}
	}

	private static Length EnsureLength(Length length, int minLength)
	{
		if (length == null)
		{
			return new Length(minLength, Length.LengthType.Pixel);
		}
		if (length.Initialized && length.Value < (double)minLength)
		{
			return new Length(minLength, Length.LengthType.Pixel);
		}
		return length;
	}
}
