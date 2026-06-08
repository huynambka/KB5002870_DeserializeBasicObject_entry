using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class CssControlStateStylesVisitor : AspxDepthFirstWalkingVisitor
{
	private ConverterLog _converterLog;

	private CssStyleSheet _styleSheet;

	private Browser _browser;

	internal CssControlStateStylesVisitor(ConverterLog converterLog, Browser browser)
	{
		_converterLog = converterLog;
		_browser = browser;
	}

	internal override void VisitDocument(AspxDocument document)
	{
		_styleSheet = document.CssStyleSheet;
		base.VisitDocument(document);
	}

	internal static bool IsControlContainsCustomBackgroundColor(AspxInfoPathControl infoPathControl)
	{
		int num = 0;
		if (infoPathControl.CssClasses.ClassReferences[CssClassType.Normal] != null && (num = infoPathControl.CssClasses.ClassReferences[CssClassType.Normal].Count) > 0)
		{
			for (int i = 0; i < num; i++)
			{
				RuleSet ruleSet = infoPathControl.CssClasses.ClassReferences[CssClassType.Normal][i];
				if (ruleSet.Style.FContainsCustomBackgroundColor())
				{
					return true;
				}
			}
		}
		return false;
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl infoPathControl)
	{
		List<RuleSet> list = infoPathControl.CssClasses.ClassReferences[CssClassType.Normal];
		if ((list == null || list.Count == 0 || HasOnlySingleTextAlign(list)) && infoPathControl.Control.ControlManifest != null && infoPathControl.Control.ControlManifest.HasInDocUI == "true")
		{
			RuleSet item = new RuleSet(_converterLog, ".InfoPath_Generated_Css_{BORDER:0px;MARGIN:0px}");
			infoPathControl.CssClasses.ClassReferences[CssClassType.Normal].Add(item);
			_styleSheet.RuleSets[RuleSetType.StyleElementDefined].Add(item);
		}
		if (list != null && list.Count > 0 && !HasOnlySingleTextAlign(list))
		{
			AddStateSpecificStyleInfo(infoPathControl, infoPathControl.Control.ControlManifest.CssClassDefault, -1.0, "default", CssClassType.Normal, RuleSetType.StyleAttributeDefined, important: false);
			if (infoPathControl.Control.ControlManifest.HasInDocUI == "true")
			{
				ControlManifest controlManifest = infoPathControl.Control.ControlManifest;
				AddStateSpecificStyleInfo(infoPathControl, controlManifest.CssClassHover, 1.0, "hover", CssClassType.Hover, RuleSetType.Hover, important: false);
				AddStateSpecificStyleInfo(infoPathControl, controlManifest.CssClassSelected, 1.0, "selection", CssClassType.Selection, RuleSetType.Selection, important: false);
				AddStateSpecificStyleInfo(infoPathControl, controlManifest.CssClassError, 1.0, "error", CssClassType.Error, RuleSetType.Error, important: true);
			}
			string extraStyles = (IsControlContainsCustomBackgroundColor(infoPathControl) ? "border:none;" : "border:none;background-color:transparent !important;");
			AddStateSpecificStyleInfo(infoPathControl, extraStyles, 0.0, "printPreviewDisplay", CssClassType.PrintPreview, RuleSetType.PrintPreview, important: false);
		}
		if (_browser.Type == BrowserType.None && (infoPathControl.Control.SnippetElement.Type == SnippetEntryType.Repeating || infoPathControl.Control.SnippetElement.Type == SnippetEntryType.VirtualCollection || infoPathControl.Control.SnippetElement.Type == SnippetEntryType.SingleCollection))
		{
			Length length = (Length)infoPathControl.GetStyleProperty("padding-left", CssStyleSearchOptions.SearchAncestors);
			if (length != null)
			{
				ConvertToPixels(length, infoPathControl, "padding-left");
				((CollectionControl)infoPathControl.Control).ContainerControl.PaddingLeft = Convert.ToInt32(length.Value);
			}
			Length length2 = (Length)infoPathControl.GetStyleProperty("padding-top", CssStyleSearchOptions.SearchAncestors);
			if (length2 != null)
			{
				ConvertToPixels(length2, infoPathControl, "padding-top");
				((CollectionControl)infoPathControl.Control).ContainerControl.PaddingTop = Convert.ToInt32(length2.Value);
			}
		}
		base.VisitInfoPathControl(infoPathControl);
	}

	internal static bool HasOnlySingleTextAlign(List<RuleSet> ruleSets)
	{
		if (ruleSets == null)
		{
			return false;
		}
		if (ruleSets.Count == 1)
		{
			RuleSet ruleSet = ruleSets[0];
			return HasOnlySingleTextAlign(ruleSet);
		}
		return false;
	}

	internal static bool HasOnlySingleTextAlign(RuleSet ruleSet)
	{
		if (ruleSet.Initialized && ruleSet.Style.Declarations.Count == 1 && ruleSet.Style.Declarations.TryGetValue("text-align", out var _))
		{
			return true;
		}
		return false;
	}

	private void AddStateSpecificStyleInfo(AspxInfoPathControl control, string extraStyles, double requestedBorderWidth, string className, CssClassType cssClassType, RuleSetType ruleSetType, bool important)
	{
		RuleSet stateSpecificStyle = GetStateSpecificStyle(control, extraStyles, requestedBorderWidth, className, important);
		control.CssClasses.ClassReferences[cssClassType].Add(stateSpecificStyle);
		_styleSheet.RuleSets[ruleSetType].Add(stateSpecificStyle);
	}

	private RuleSet GetStateSpecificStyle(AspxInfoPathControl control, string extraStyles, double requestedBorderWidth, string className, bool important)
	{
		CssStyle cssStyle = new CssStyle();
		if (extraStyles != null && extraStyles.Length != 0)
		{
			CssScanner scanner = new CssScanner(_converterLog, ConverterLogLocation.NoInformation(), extraStyles);
			cssStyle.Parse(scanner);
		}
		if (control.Control.ControlManifest.AutomaticBorderWidthFixup == "true")
		{
			FixupBordersAndMarginsHelper(control, cssStyle, requestedBorderWidth);
		}
		RuleSet ruleSet;
		using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
		{
			cssStyle.Render(stringWriter);
			stringWriter.Flush();
			ruleSet = new RuleSet(_converterLog, string.Format(CultureInfo.InvariantCulture, ".{0}{{{1}}}", new object[2]
			{
				className,
				stringWriter.ToString()
			}));
		}
		if (important)
		{
			ruleSet.Style.Border.Important = true;
		}
		return ruleSet;
	}

	private void FixupBordersAndMarginsHelper(AspxInfoPathControl control, CssStyle cssStyle, double requestedBorderWidth)
	{
		Length fixedBorder = null;
		Length fixedMargin = null;
		Length requestedBorder = new Length(requestedBorderWidth, Length.LengthType.Pixel);
		BorderStyle borderStyle = (BorderStyle)control.GetStyleProperty("border-left-style", CssStyleSearchOptions.Default);
		Length border = ((borderStyle != null && borderStyle.Initialized && borderStyle.Type != BorderStyle.StyleType.Hidden && borderStyle.Type != BorderStyle.StyleType.Uninitialized) ? ((Length)control.GetStyleProperty("border-left-width", CssStyleSearchOptions.Default)) : new Length(0.0, Length.LengthType.Pixel));
		Length margin = (Length)control.GetStyleProperty("margin-left", CssStyleSearchOptions.Default);
		ComputeBorderWidthAndMargin(border, "border-left-width", margin, "margin-left", requestedBorder, control, ref fixedBorder, ref fixedMargin);
		cssStyle.Border.Width.Left = fixedBorder;
		cssStyle.Margin.Left = fixedMargin;
		borderStyle = (BorderStyle)control.GetStyleProperty("border-right-style", CssStyleSearchOptions.Default);
		border = ((borderStyle != null && borderStyle.Initialized && borderStyle.Type != BorderStyle.StyleType.Hidden && borderStyle.Type != BorderStyle.StyleType.Uninitialized) ? ((Length)control.GetStyleProperty("border-right-width", CssStyleSearchOptions.Default)) : new Length(0.0, Length.LengthType.Pixel));
		margin = (Length)control.GetStyleProperty("margin-right", CssStyleSearchOptions.Default);
		ComputeBorderWidthAndMargin(border, "border-right-width", margin, "margin-right", requestedBorder, control, ref fixedBorder, ref fixedMargin);
		cssStyle.Border.Width.Right = fixedBorder;
		cssStyle.Margin.Right = fixedMargin;
		borderStyle = (BorderStyle)control.GetStyleProperty("border-top-style", CssStyleSearchOptions.Default);
		border = ((borderStyle != null && borderStyle.Initialized && borderStyle.Type != BorderStyle.StyleType.Hidden && borderStyle.Type != BorderStyle.StyleType.Uninitialized) ? ((Length)control.GetStyleProperty("border-top-width", CssStyleSearchOptions.Default)) : new Length(0.0, Length.LengthType.Pixel));
		margin = (Length)control.GetStyleProperty("margin-top", CssStyleSearchOptions.Default);
		ComputeBorderWidthAndMargin(border, "border-top-width", margin, "margin-top", requestedBorder, control, ref fixedBorder, ref fixedMargin);
		cssStyle.Border.Width.Top = fixedBorder;
		cssStyle.Margin.Top = fixedMargin;
		borderStyle = (BorderStyle)control.GetStyleProperty("border-bottom-style", CssStyleSearchOptions.Default);
		border = ((borderStyle != null && borderStyle.Initialized && borderStyle.Type != BorderStyle.StyleType.Hidden && borderStyle.Type != BorderStyle.StyleType.Uninitialized) ? ((Length)control.GetStyleProperty("border-bottom-width", CssStyleSearchOptions.Default)) : new Length(0.0, Length.LengthType.Pixel));
		margin = (Length)control.GetStyleProperty("margin-bottom", CssStyleSearchOptions.Default);
		ComputeBorderWidthAndMargin(border, "border-bottom-width", margin, "margin-bottom", requestedBorder, control, ref fixedBorder, ref fixedMargin);
		cssStyle.Border.Width.Bottom = fixedBorder;
		cssStyle.Margin.Bottom = fixedMargin;
		cssStyle.Border.Width.Initialized = true;
		cssStyle.Margin.Initialized = true;
		if (!cssStyle.Border.Color.Initialized)
		{
			cssStyle.Border.Color.Left = (Color)control.GetStyleProperty("border-left-color", CssStyleSearchOptions.Default);
			cssStyle.Border.Color.Right = (Color)control.GetStyleProperty("border-right-color", CssStyleSearchOptions.Default);
			cssStyle.Border.Color.Top = (Color)control.GetStyleProperty("border-top-color", CssStyleSearchOptions.Default);
			cssStyle.Border.Color.Bottom = (Color)control.GetStyleProperty("border-bottom-color", CssStyleSearchOptions.Default);
			cssStyle.Border.Color.Initialized = true;
		}
		if (!cssStyle.Border.Style.Initialized)
		{
			cssStyle.Border.Style.Left = (BorderStyle)control.GetStyleProperty("border-left-style", CssStyleSearchOptions.Default);
			cssStyle.Border.Style.Right = (BorderStyle)control.GetStyleProperty("border-right-style", CssStyleSearchOptions.Default);
			cssStyle.Border.Style.Top = (BorderStyle)control.GetStyleProperty("border-top-style", CssStyleSearchOptions.Default);
			cssStyle.Border.Style.Bottom = (BorderStyle)control.GetStyleProperty("border-bottom-style", CssStyleSearchOptions.Default);
			cssStyle.Border.Style.Initialized = true;
		}
	}

	private void ComputeBorderWidthAndMargin(Length border, string cssBorderName, Length margin, string cssMarginName, Length requestedBorder, AspxInfoPathControl control, ref Length fixedBorder, ref Length fixedMargin)
	{
		double num = 1.0;
		if (border == null)
		{
			border = new Length(1.0, Length.LengthType.Pixel);
		}
		else
		{
			ConvertToPixels(border, control, cssBorderName);
		}
		if (margin == null)
		{
			margin = new Length(1.0, Length.LengthType.Pixel);
		}
		else
		{
			ConvertToPixels(margin, control, cssMarginName);
		}
		fixedBorder = new Length(border);
		fixedMargin = new Length(margin);
		double num2 = Math.Max(border.Value + margin.Value, num);
		if (num2 < num)
		{
			_converterLog.Add(ConverterLogId.ConverterFixupTooRestrictiveBorderMargin, ConverterLogLocation.Create(control.Control));
		}
		fixedBorder.Value = Math.Max(border.Value, requestedBorder.Value);
		fixedMargin.Value = num2 - fixedBorder.Value;
	}

	internal static void ConvertToPixels(Length length, BaseControl control, string cssStyleName, BrowserType browserType, ConverterLog converterLog)
	{
		double num = 0.0;
		switch (length.Type)
		{
		case Length.LengthType.Pixel:
			num = 1.0;
			break;
		case Length.LengthType.Point:
			num = 1.3333333333333333;
			break;
		case Length.LengthType.Inch:
			num = 96.0;
			break;
		case Length.LengthType.Cm:
			num = 37.79527559055118;
			break;
		case Length.LengthType.Mm:
			num = 3.7795275590551185;
			break;
		case Length.LengthType.Pica:
			num = 16.0;
			break;
		default:
			if (browserType == BrowserType.None)
			{
				if (control.GetAspxControl(BrowserType.None) != null)
				{
					converterLog.Add(ConverterLogId.ConverterFixupUnsupportedUnitInMarginBorder, ConverterLogLocation.Create(control), length.Render(), cssStyleName);
				}
				else
				{
					ULS.SendTraceTag(1831887211u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Unsuccessful conversion of the length to pixels.");
				}
			}
			num = 1.0;
			break;
		}
		if (length.Value != 0.0)
		{
			length.Value = Math.Round(Math.Max(1.0, length.Value * num));
		}
		length.Type = Length.LengthType.Pixel;
	}

	private void ConvertToPixels(Length length, AspxInfoPathControl control, string cssStyleName)
	{
		ConvertToPixels(length, control.Control, cssStyleName, _browser.Type, _converterLog);
	}
}
