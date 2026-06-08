using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class CssStandardModeRenderVisitor : AspxDepthFirstWalkingVisitor
{
	private ConverterLog _converterLog;

	private CssStyleSheet _styleSheet;

	private Browser _browser;

	private CssBoxModelUtils _boxModelUtils;

	private Dictionary<AspxControl, double> _tableQuirksWidth;

	private static Dictionary<string, string> _cssIE8PropertiesMap = CreateIE8PropertiesMap();

	internal CssStandardModeRenderVisitor(ConverterLog converterLog, Browser browser)
	{
		_converterLog = converterLog;
		_browser = browser;
		_boxModelUtils = new CssBoxModelUtils(_converterLog, _browser);
		_tableQuirksWidth = new Dictionary<AspxControl, double>();
	}

	internal override void VisitDocument(AspxDocument document)
	{
		_styleSheet = document.CssStyleSheet;
		_boxModelUtils.BoxModelUnit = Length.LengthType.Pixel;
		base.VisitDocument(document);
	}

	internal override void VisitHtmlControl(AspxHtmlControl control)
	{
		RenderInStandardMode(control);
		base.VisitHtmlControl(control);
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		RenderInStandardMode(control);
		base.VisitInfoPathControl(control);
	}

	private void RenderInStandardMode(AspxControl control)
	{
		if (_browser.Type == BrowserType.IE7Strict)
		{
			RemoveEmptySpansWithDivParentsAndFontsLargerThanTheDivFont(control);
			FixCssStylePercentThickness(control);
			FixCssStyleDisplay(control);
			FixCssStyleTableCellPadding(control);
			FixCssStyleHeight(control);
			FixBoxModel(control);
			FixCssBorder0PxHidden(control);
		}
		else if (_browser.Type == BrowserType.IE)
		{
			FixCssStylePropagatedFont(control);
			FixCssStyleDisplay(control);
			FixCssStyleTableCellPadding(control);
			FixCssStyleTableTopMargin(control);
			FixCssVerticalAlign(control);
			FixCssLineHeight(control);
			control.AddStyleDeclaration(_styleSheet, _converterLog, "box-sizing", "border-box");
			FixMSStyles(control);
		}
		else if (_browser.Type == BrowserType.Netscape)
		{
			FixCssStylePropagatedFont(control);
			FixCssStyleDisplay(control);
			FixCssStyleTableCellPadding(control);
			FixCssStyleTableTopMargin(control);
			FixCssVerticalAlign(control);
			FixCssLineHeight(control);
			control.AddStyleDeclaration(_styleSheet, _converterLog, "box-sizing", "border-box");
		}
		else if (_browser.Type == BrowserType.Safari)
		{
			FixCssStylePropagatedFont(control);
			FixCssStyleDisplay(control);
			FixCssStyleTableCellPadding(control);
			FixCssStyleTableTopMargin(control);
			FixCssVerticalAlign(control);
			FixCssLineHeight(control);
			control.AddStyleDeclaration(_styleSheet, _converterLog, "box-sizing", "border-box");
		}
	}

	private void FixCssLineHeight(AspxControl control)
	{
		string styleProperty = control.GetStyleProperty("line-height");
		if (string.IsNullOrEmpty(styleProperty))
		{
			return;
		}
		styleProperty = styleProperty.Trim();
		if (styleProperty.EndsWith("%", StringComparison.Ordinal))
		{
			styleProperty = styleProperty.Remove(styleProperty.Length - 1);
			control.RemoveStyleProperty("line-height");
			if (double.TryParse(styleProperty, NumberStyles.AllowTrailingWhite | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var result))
			{
				result /= 100.0;
				control.AddStyleDeclaration(_styleSheet, _converterLog, "line-height", result.ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				ULS.SendTraceTag(1831887219u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Incorrect value of line-height css style: " + styleProperty + "%");
			}
		}
	}

	private void RemoveEmptySpansWithDivParentsAndFontsLargerThanTheDivFont(AspxControl control)
	{
		if (control.Name == "span" && control.Parent.Name == "div" && control.ChildControls.Count == 0)
		{
			Length fontSizeLength = _boxModelUtils.GetFontSizeLength(control, CssClassType.Normal);
			Length length = _boxModelUtils.GetFontSizeLength(control.Parent, CssClassType.Normal);
			if (length.Initialized)
			{
				length = CssBoxModelUtils.ConvertLengthToBoxModelUnit(length, fontSizeLength.Type);
			}
			if (length.Type != fontSizeLength.Type || length.Value < fontSizeLength.Value)
			{
				control.RemoveFromRendering();
			}
		}
	}

	private static void FixCssBorder0PxHidden(AspxControl control)
	{
		List<RuleSet> list = control.CssClasses.ClassReferences[CssClassType.Normal];
		foreach (RuleSet item in list)
		{
			if (item.Style.Border.Initialized && item.Style.Border.Style != null && item.Style.Border.Width != null)
			{
				if (item.Style.Border.Style.Top != null && item.Style.Border.Style.Top.Initialized && item.Style.Border.Width.Top != null && item.Style.Border.Width.Top.Value == 0.0 && item.Style.Border.Style.Top.Type == BorderStyle.StyleType.Hidden)
				{
					item.Style.Border.Style.Top.Type = BorderStyle.StyleType.Solid;
				}
				if (item.Style.Border.Style.Left != null && item.Style.Border.Style.Left.Initialized && item.Style.Border.Width.Left != null && item.Style.Border.Width.Left.Value == 0.0 && item.Style.Border.Style.Left.Type == BorderStyle.StyleType.Hidden)
				{
					item.Style.Border.Style.Left.Type = BorderStyle.StyleType.Solid;
				}
				if (item.Style.Border.Style.Bottom != null && item.Style.Border.Style.Bottom.Initialized && item.Style.Border.Width.Bottom != null && item.Style.Border.Width.Bottom.Value == 0.0 && item.Style.Border.Style.Bottom.Type == BorderStyle.StyleType.Hidden)
				{
					item.Style.Border.Style.Bottom.Type = BorderStyle.StyleType.Solid;
				}
				if (item.Style.Border.Style.Right != null && item.Style.Border.Style.Right.Initialized && item.Style.Border.Width.Right != null && item.Style.Border.Width.Right.Value == 0.0 && item.Style.Border.Style.Right.Type == BorderStyle.StyleType.Hidden)
				{
					item.Style.Border.Style.Right.Type = BorderStyle.StyleType.Solid;
				}
			}
		}
	}

	private void SetHeightForTableCell(AspxControl control)
	{
		string value = null;
		AspxControl parent = control.Parent;
		if (!(parent.Name == "tr"))
		{
			return;
		}
		List<RuleSet> list = parent.CssClasses.ClassReferences[CssClassType.Normal];
		foreach (RuleSet item in list)
		{
			if (item.Style.Declarations.TryGetValue("height", out var value2) && !value2.Equals("auto"))
			{
				value = value2;
			}
		}
		if (!string.IsNullOrEmpty(value))
		{
			control.AddStyleDeclaration(_styleSheet, _converterLog, "height", value);
		}
	}

	private static void ReplaceHeightWithMinHeight(AspxControl control)
	{
		List<RuleSet> list = control.CssClasses.ClassReferences[CssClassType.Normal];
		if (!(control is AspxInfoPathControl { Control: not null } aspxInfoPathControl) || !aspxInfoPathControl.Control.ControlManifest.ConvertHeightToMinHeight)
		{
			return;
		}
		foreach (RuleSet item in list)
		{
			if (item.Style.Declarations.TryGetValue("height", out var value))
			{
				item.Style.Declarations.Remove("height");
				item.Style.Declarations.Add("min-height", value);
				break;
			}
		}
	}

	private void FixCssStylePropagatedFont(AspxControl control)
	{
		Length fontSizeLength = _boxModelUtils.GetFontSizeLength(control, CssClassType.Normal);
		if (fontSizeLength.Initialized && fontSizeLength.Value > 0.0 && (control.Name == "div" || control.Name == "span" || control.Name == "em") && control.Parent != null && control.Parent.ChildControls.Count == 1 && (control.Parent.Name == "div" || control.Parent.Name == "span" || control.Name == "em"))
		{
			Length length = _boxModelUtils.GetFontSizeLength(control.Parent, CssClassType.Normal);
			if (length.Initialized)
			{
				length = CssBoxModelUtils.ConvertLengthToBoxModelUnit(length, fontSizeLength.Type);
			}
			if (length.Type != fontSizeLength.Type || length.Value >= fontSizeLength.Value)
			{
				control.Parent.AddStyleDeclaration(_styleSheet, _converterLog, "font-size", "0pt");
				control.AddStyleDeclaration(_styleSheet, _converterLog, "font-size", fontSizeLength.Render());
			}
		}
	}

	private static void FixCssStylePercentThickness(AspxControl control)
	{
		foreach (RuleSet item in control.CssClasses.ClassReferences[CssClassType.Normal])
		{
			if (item.Style.Initialized)
			{
				if (item.Style.Margin.Initialized)
				{
					item.Style.Margin = CssBoxModelUtils.ConvertRelativePercentUnit(item.Style.Margin);
				}
				if (item.Style.Border.Initialized && item.Style.Border.Width.Initialized)
				{
					CssBoxModelUtils.ConvertRelativePercentUnit(item.Style.Border.Width);
				}
				if (item.Style.Padding.Initialized)
				{
					CssBoxModelUtils.ConvertRelativePercentUnit(item.Style.Padding);
				}
			}
		}
	}

	private static void FixCssStyleDisplay(AspxControl control)
	{
		if (control.Type != AspxControlType.Html || !(control.Name == "span"))
		{
			return;
		}
		foreach (RuleSet item in control.CssClasses.ClassReferences[CssClassType.Normal])
		{
			if (!item.Style.Initialized || CssControlStateStylesVisitor.HasOnlySingleTextAlign(item) || (item.Style.Declarations.ContainsKey("display") && (!item.Style.Declarations.ContainsKey("display") || !(item.Style.Declarations["display"] == "none"))))
			{
				continue;
			}
			if (control.ChildControls.Count == 1 && control.ChildControls[0].Type == AspxControlType.Text)
			{
				item.Style.Declarations["display"] = "inline";
				continue;
			}
			if (control.ChildControls.Count == 1 && control.ChildControls[0] is AspxInfoPathControl)
			{
				foreach (RuleSet item2 in control.ChildControls[0].CssClasses.ClassReferences[CssClassType.Normal])
				{
					if (item2.Style.Declarations.ContainsKey("width") && item2.Style.Declarations["width"] == "100%")
					{
						item.Style.Declarations["width"] = item2.Style.Declarations["width"];
					}
				}
			}
			item.Style.Declarations["display"] = "inline-block";
		}
	}

	private static Dictionary<string, string> CreateIE8PropertiesMap()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("accelerator", "-ms-accelerator");
		dictionary.Add("background-position-x", "-ms-background-position-x");
		dictionary.Add("background-position-y", "-ms-background-position-y");
		dictionary.Add("behavior", "-ms-behavior");
		dictionary.Add("block-progression", "-ms-block-progression");
		dictionary.Add("filter", "-ms-filter");
		dictionary.Add("ime-mode", "-ms-ime-mode");
		dictionary.Add("layout-grid", "-ms-layout-grid");
		dictionary.Add("layout-grid-char", "-ms-layout-grid-char");
		dictionary.Add("layout-grid-line", "-ms-layout-grid-line");
		dictionary.Add("layout-grid-mode", "-ms-layout-grid-mode");
		dictionary.Add("layout-grid-type", "-ms-layout-grid-type");
		dictionary.Add("line-break", "-ms-line-break");
		dictionary.Add("line-grid-mode", "-ms-line-grid-mode");
		dictionary.Add("interpolation-mode", "-ms-interpolation-mode");
		dictionary.Add("overflow-x", "-ms-overflow-x");
		dictionary.Add("overflow-y", "-ms-overflow-y");
		dictionary.Add("scrollbar-3dlight-color", "-ms-scrollbar-3dlight-color");
		dictionary.Add("scrollbar-arrow-color", "-ms-scrollbar-arrow-color");
		dictionary.Add("scrollbar-base-color", "-ms-scrollbar-base-color");
		dictionary.Add("scrollbar-darkshadow-color", "-ms-scrollbar-darkshadow-color");
		dictionary.Add("scrollbar-face-color", "-ms-scrollbar-face-color");
		dictionary.Add("scrollbar-highlight-color", "-ms-scrollbar-highlight-color");
		dictionary.Add("scrollbar-shadow-color", "-ms-scrollbar-shadow-color");
		dictionary.Add("scrollbar-track-color", "-ms-scrollbar-track-color");
		dictionary.Add("text-align-last", "-ms-text-align-last");
		dictionary.Add("text-autospace", "-ms-text-autospace");
		dictionary.Add("text-justify", "-ms-text-justify");
		dictionary.Add("text-kashida-space", "-ms-text-kashida-space");
		dictionary.Add("text-overflow", "-ms-text-overflow");
		dictionary.Add("text-underline-position", "-ms-text-underline-position");
		dictionary.Add("word-break", "-ms-word-break");
		dictionary.Add("writing-mode", "-ms-writing-mode");
		dictionary.Add("zoom", "-ms-zoom");
		return dictionary;
	}

	private static void FixMSStyles(AspxControl control)
	{
		CssClassType[] cssClassTypes = AspxControlCssClasses.CssClassTypes;
		foreach (CssClassType key in cssClassTypes)
		{
			foreach (RuleSet item in control.CssClasses.ClassReferences[key])
			{
				foreach (KeyValuePair<string, string> item2 in _cssIE8PropertiesMap)
				{
					if (item.Style.Declarations.ContainsKey(item2.Key))
					{
						string value = item.Style.Declarations[item2.Key];
						item.Style.Declarations.Remove(item2.Key);
						if (!item.Style.Declarations.ContainsKey(item2.Value))
						{
							item.Style.Declarations.Add(item2.Value, value);
						}
					}
				}
			}
		}
	}

	private void FixCssStyleTableCellPadding(AspxControl control)
	{
		bool flag = false;
		if (control.Attributes.ContainsKey("xd:name"))
		{
			flag = control.Attributes["xd:name"] == "DatePicker";
		}
		if (!flag && ControlIsTableCell(control))
		{
			CssClassType cssClassType = CssClassType.Normal;
			Thickness sidePaddingThickness = CssBoxModelUtils.GetSidePaddingThickness(control, cssClassType);
			string cssClassDefinition;
			if (sidePaddingThickness.LeftInitialized)
			{
				sidePaddingThickness.Left = _boxModelUtils.ConvertLengthToBoxModelUnit(sidePaddingThickness.Left);
				sidePaddingThickness.Left.Value += 1.0;
			}
			else
			{
				cssClassDefinition = "." + "InfoPath_Generated_Css_" + "{" + "padding-left" + ":1px;}";
				RuleSet item = new RuleSet(_converterLog, cssClassDefinition);
				control.CssClasses.ClassReferences[cssClassType].Add(item);
			}
			if (sidePaddingThickness.TopInitialized)
			{
				sidePaddingThickness.Top = _boxModelUtils.ConvertLengthToBoxModelUnit(sidePaddingThickness.Top);
				sidePaddingThickness.Top.Value += 1.0;
			}
			else
			{
				cssClassDefinition = "." + "InfoPath_Generated_Css_" + "{" + "padding-top" + ":1px;}";
				RuleSet item2 = new RuleSet(_converterLog, cssClassDefinition);
				control.CssClasses.ClassReferences[cssClassType].Add(item2);
			}
			if (sidePaddingThickness.RightInitialized)
			{
				sidePaddingThickness.Right = _boxModelUtils.ConvertLengthToBoxModelUnit(sidePaddingThickness.Right);
				sidePaddingThickness.Right.Value += 1.0;
			}
			else
			{
				cssClassDefinition = "." + "InfoPath_Generated_Css_" + "{" + "padding-right" + ":1px;}";
				RuleSet item3 = new RuleSet(_converterLog, cssClassDefinition);
				control.CssClasses.ClassReferences[cssClassType].Add(item3);
			}
			if (sidePaddingThickness.BottomInitialized)
			{
				sidePaddingThickness.Bottom = _boxModelUtils.ConvertLengthToBoxModelUnit(sidePaddingThickness.Bottom);
				sidePaddingThickness.Bottom.Value += 1.0;
				return;
			}
			cssClassDefinition = "." + "InfoPath_Generated_Css_" + "{" + "padding-bottom" + ":1px;}";
			RuleSet item4 = new RuleSet(_converterLog, cssClassDefinition);
			control.CssClasses.ClassReferences[cssClassType].Add(item4);
		}
	}

	private void FixCssStyleHeight(AspxControl control)
	{
		if (control.Name == "table" || control.Name == "tr" || control.Name == "tbody" || control.Name == "tfoot" || control.Name == "thead" || control.Name == RepeatingTable.RepeatingTableManifest.ControlName)
		{
			BrowserCompatFixupVisitor.FixMinHeightInTables(control);
		}
		else if (ControlIsTableCell(control))
		{
			SetHeightForTableCell(control);
		}
		else
		{
			ReplaceHeightWithMinHeight(control);
		}
	}

	private void FixCssVerticalAlign(AspxControl control)
	{
		if (control is AspxInfoPathControl aspxInfoPathControl)
		{
			if (_browser.Type != BrowserType.Safari)
			{
				control.CssClasses.SetStyle(CssClassType.Normal, "vertical-align", "text-bottom", aspxInfoPathControl.Control.Solution);
			}
			else
			{
				control.CssClasses.SetStyle(CssClassType.Normal, "vertical-align", "bottom", aspxInfoPathControl.Control.Solution);
			}
		}
	}

	private void FixCssStyleTableTopMargin(AspxControl control)
	{
		if (control.Type == AspxControlType.Html && control.Name == "table")
		{
			CssClassType cssClassType = CssClassType.Normal;
			Thickness sideMarginThickness = CssBoxModelUtils.GetSideMarginThickness(control, cssClassType);
			if (sideMarginThickness.TopInitialized)
			{
				sideMarginThickness.Top = _boxModelUtils.ConvertLengthToBoxModelUnit(sideMarginThickness.Top);
				sideMarginThickness.Top.Value += 1.0;
				return;
			}
			string cssClassDefinition = "." + "InfoPath_Generated_Css_" + "{" + "margin-top" + ":1px;}";
			RuleSet item = new RuleSet(_converterLog, cssClassDefinition);
			control.CssClasses.ClassReferences[cssClassType].Add(item);
		}
	}

	private void FixBoxModel(AspxControl control)
	{
		Length length = new Length();
		bool flag = false;
		length = _boxModelUtils.GetHeightLength(control, CssClassType.Normal);
		if (!length.Initialized)
		{
			length = _boxModelUtils.GetMinHeightLength(control, CssClassType.Normal);
			flag = true;
		}
		if (length.Initialized)
		{
			if (length.Type == Length.LengthType.Em || length.Type == Length.LengthType.Ex)
			{
				length = InferLengthFromFontSize(control, length);
			}
			if (length.Type != Length.LengthType.Auto && length.Type != Length.LengthType.Uninitialized)
			{
				Length length2 = _boxModelUtils.ConvertToStandardHeight(control, length);
				if (length2.Initialized)
				{
					control.AddStyleDeclaration(_styleSheet, _converterLog, flag ? "min-height" : "height", length2.Render());
				}
			}
		}
		length = _boxModelUtils.GetWidthLength(control, CssClassType.Normal);
		if (!length.Initialized)
		{
			return;
		}
		if (length.Type == Length.LengthType.Em || length.Type == Length.LengthType.Ex)
		{
			length = InferLengthFromFontSize(control, length);
		}
		if (length.Type == Length.LengthType.Auto || length.Type == Length.LengthType.Uninitialized)
		{
			return;
		}
		Length length3 = _boxModelUtils.ConvertToStandardWidth(control, length);
		if (!length3.Initialized)
		{
			return;
		}
		if (control.Name == "table")
		{
			_tableQuirksWidth.Add(control, length.Value);
		}
		else if ((control.Name == "colgroup" && control.ChildControls.Count == 0) || control.Name == "col")
		{
			AspxControl parentTable = GetParentTable(control);
			if (parentTable != null && _tableQuirksWidth.ContainsKey(parentTable))
			{
				length3.Value = length3.Value / _tableQuirksWidth[parentTable] * 100.0;
				if (length3.Value > 0.0)
				{
					length3.Type = Length.LengthType.Percent;
				}
				else
				{
					length3.Value = 0.0;
					length3.Type = Length.LengthType.Pixel;
				}
			}
		}
		control.AddStyleDeclaration(_styleSheet, _converterLog, "width", length3.Render());
	}

	private static AspxControl GetParentTable(AspxControl control)
	{
		for (AspxControl aspxControl = control; aspxControl != null; aspxControl = aspxControl.Parent)
		{
			if (aspxControl.Name == "table")
			{
				return aspxControl;
			}
		}
		return null;
	}

	private Length InferLengthFromFontSize(AspxControl control, Length cssLength)
	{
		Length length = new Length();
		string text = control.GetStyleProperty("font-size", CssStyleSearchOptions.SearchAncestors) as string;
		if (!string.IsNullOrEmpty(text))
		{
			CssScanner scanner = new CssScanner(_converterLog, control.LogLocation, text);
			length.Parse(scanner);
			if (length.Initialized)
			{
				length = _boxModelUtils.ConvertFontBasedLengthToBoxModelUnit(cssLength, length);
			}
		}
		return length;
	}

	internal static bool ControlIsTableCell(AspxControl control)
	{
		if (control != null && control.Type == AspxControlType.Html)
		{
			if (!(control.Name == "td") && !(control.Name == "th"))
			{
				return control.Name == "tf";
			}
			return true;
		}
		return false;
	}
}
