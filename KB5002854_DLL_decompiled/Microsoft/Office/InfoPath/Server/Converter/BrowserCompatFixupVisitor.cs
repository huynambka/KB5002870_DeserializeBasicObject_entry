using System.Collections.Generic;
using System.Text;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class BrowserCompatFixupVisitor : AspxDepthFirstWalkingVisitor
{
	private const string _strMinHeightFixup = "xd:MinHeightFixup";

	private const string _strFixHrAlignment = "xd:FixHrAlignment";

	private const string HrToDivDefaultStyle = "margin-top:7px; margin-bottom:7px; border: 1px #A9A9A9 solid;";

	private AspxDocument _document;

	private ConverterLog _converterLog;

	private CssStyleSheet _styleSheet;

	private Browser _browser;

	internal BrowserCompatFixupVisitor(ConverterLog converterLog, Browser browser)
	{
		_converterLog = converterLog;
		_browser = browser;
	}

	internal override void VisitDocument(AspxDocument document)
	{
		_document = document;
		_styleSheet = document.CssStyleSheet;
		base.VisitDocument(document);
	}

	internal override void VisitHtmlControl(AspxHtmlControl control)
	{
		FixRelativePositioning(control);
		FixFloatingCssAttribute(control);
		FixLineHeight(control);
		FixTables(control);
		FixHrAlignment(control);
		if (_browser.Type != BrowserType.IE)
		{
			FixMinHeightRowProblem(control);
		}
		FixFontSizing(control);
		base.VisitHtmlControl(control);
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		FixRelativePositioning(control);
		FixFontSizing(control);
		base.VisitInfoPathControl(control);
	}

	internal void FixFloatingCssAttribute(AspxHtmlControl control)
	{
		if (control.DefinesStyleProperty("float"))
		{
			control.AddStyleDeclaration(_styleSheet, _converterLog, "text-align", control.GetStyleProperty("float"));
			control.AddStyleDeclaration(_styleSheet, _converterLog, "float", "none");
		}
	}

	internal void FixLineHeight(AspxHtmlControl control)
	{
		if (control.Name == "span" && !control.DefinesStyleProperty("height") && !control.DefinesStyleProperty("line-height") && control.Parent.Name == "div" && control.Parent.DefinesStyleProperty("height"))
		{
			control.AddStyleDeclaration(_styleSheet, _converterLog, "line-height", control.GetStyleProperty("height"));
		}
	}

	internal static void FixTables(AspxHtmlControl control)
	{
		if (control.Name == "table")
		{
			if (!control.Attributes.ContainsKey("cellpadding"))
			{
				control.Attributes.Add("cellpadding", "0px");
			}
			if (!control.Attributes.ContainsKey("cellspacing"))
			{
				control.Attributes.Add("cellspacing", "0px");
			}
		}
	}

	internal void FixHrAlignment(AspxHtmlControl control)
	{
		if (!(control.Name == "hr"))
		{
			return;
		}
		if (_browser.RenderType == RenderType.Quirks)
		{
			if (_browser.RootBrowserType == BrowserType.IE && control.InheritsStyleProperty("background-color"))
			{
				control.Name = "div";
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("margin-top:7px; margin-bottom:7px; border: 1px #A9A9A9 solid;");
				if (control.Attributes.Count != 0 && control.Attributes.TryGetValue("style", out var value))
				{
					stringBuilder.Append(value);
					control.Attributes.Remove("style");
				}
				control.Attributes.Add("style", stringBuilder.ToString());
			}
			else if (control.DefinesStyleProperty("width") && !control.Attributes.ContainsKey("xd:FixHrAlignment"))
			{
				AspxHtmlControl aspxHtmlControl = (AspxHtmlControl)control.Clone(null, _document, _browser);
				aspxHtmlControl.Attributes.Add("xd:FixHrAlignment", "Don't Fixup, Parent already fixed up.");
				control.Attributes.Clear();
				control.ChildControls.Clear();
				control.CssClasses.Clear();
				control.CssClasses.OriginalStyleClassReference = null;
				control.Name = "div";
				control.AddStyleDeclaration(_styleSheet, _converterLog, "width", aspxHtmlControl.GetStyleProperty("width"));
				control.ChildControls.Add(aspxHtmlControl);
			}
			else if (control.Attributes.ContainsKey("xd:FixHrAlignment"))
			{
				control.Attributes.Remove("xd:FixHrAlignment");
			}
		}
		else if (control.Parent != null && control.Parent.Name == "span")
		{
			EnsureWidthExistsDefaultToOneHundredPercent(control.Parent);
		}
	}

	private void EnsureWidthExistsDefaultToOneHundredPercent(AspxControl control)
	{
		if (control.CssClasses.Contains100PercentWidth())
		{
			control.AddStyleDeclaration(_styleSheet, _converterLog, "width", "100%");
		}
	}

	internal static void FixMinHeightInTables(AspxControl control)
	{
		List<RuleSet> list = control.CssClasses.ClassReferences[CssClassType.Normal];
		foreach (RuleSet item in list)
		{
			if (item.Style.Declarations.TryGetValue("min-height", out var value))
			{
				item.Style.Declarations.Remove("min-height");
				item.Style.Declarations.Add("height", value);
			}
		}
	}

	internal static void FixMinHeightRowProblem(AspxHtmlControl control)
	{
		if (control.Name == "tr")
		{
			FixMinHeightInTables(control);
		}
	}

	internal static void FixRelativePositioning(AspxControl control)
	{
		if (control.GetStyleProperty("position", CssStyleSearchOptions.LocalOnly) != null)
		{
			control.RemoveStyleProperty("position");
		}
	}

	internal static void FixFontSizing(AspxControl control)
	{
		foreach (RuleSet item in control.CssClasses.ClassReferences[CssClassType.Normal])
		{
			if (item.Style.Initialized && item.Style.Declarations.ContainsKey("font-size"))
			{
				item.Style.Declarations["font-size"] = CssBoxModelUtils.ConvertRelativeFontSizeUnit(item.Style.Declarations["font-size"]);
			}
		}
	}
}
