using System;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class PostCssNormalizationVisitor : AspxDepthFirstWalkingVisitor
{
	private AspxDocument _document;

	private Browser _browser;

	private Microsoft.Office.InfoPath.Server.SolutionLifetime.View _view;

	private CssStyleSheet _styleSheet;

	private ConverterLog _log;

	private StackEx<string> _alignStack;

	private StackEx<Direction> _directionStack;

	internal PostCssNormalizationVisitor(ConverterLog log, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		_log = log;
		_document = document;
		_browser = browser;
		_view = view;
		_alignStack = new StackEx<string>();
		_directionStack = new StackEx<Direction>();
	}

	internal override void VisitDocument(AspxDocument document)
	{
		_styleSheet = document.CssStyleSheet;
		_directionStack.Push(_view.ViewControl.Direction);
		base.VisitDocument(document);
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		FixAlignStart(control, out var fAlignAdded, out var fDirectionAdded);
		if (_browser.IsStandard)
		{
			control.Control.ProcessNormalizedCssStandards(control, _document, _browser, _view);
		}
		else
		{
			control.Control.ProcessNormalizedCssQuirks(control, _document, _browser, _view);
		}
		base.VisitInfoPathControl(control);
		FixAlignFinish(fAlignAdded, fDirectionAdded);
	}

	internal override void VisitHtmlControl(AspxHtmlControl control)
	{
		FixAlignStart(control, out var fAlignAdded, out var fDirectionAdded);
		base.VisitHtmlControl(control);
		FixAlignFinish(fAlignAdded, fDirectionAdded);
	}

	internal static void ReplaceHeightWithMinHeightStandards(AspxInfoPathControl aspxInfoPathControl, ConverterLog converterLog, AspxDocument document)
	{
		string styleProperty = aspxInfoPathControl.GetStyleProperty("height");
		if (!string.IsNullOrEmpty(styleProperty))
		{
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, converterLog, "height", "auto");
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, converterLog, "min-height", styleProperty);
		}
	}

	internal static void ReplaceHeightWithMinHeightQuirks(AspxInfoPathControl aspxInfoPathControl, ConverterLog converterLog, AspxDocument document, Browser browser)
	{
		if (browser.RootBrowserType != BrowserType.IE)
		{
			string styleProperty = aspxInfoPathControl.GetStyleProperty("height");
			if (!string.IsNullOrEmpty(styleProperty))
			{
				aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, converterLog, "height", "auto");
				aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, converterLog, "min-height", styleProperty);
			}
		}
	}

	private void FixAlignFinish(bool fAlignAdded, bool fDirectionAdded)
	{
		if (fAlignAdded)
		{
			_alignStack.Pop();
		}
		if (fDirectionAdded)
		{
			_directionStack.Pop();
		}
	}

	private void FixAlignStart(AspxControl control, out bool fAlignAdded, out bool fDirectionAdded)
	{
		fAlignAdded = false;
		fDirectionAdded = false;
		string text;
		if (control.Name != "table")
		{
			fDirectionAdded = PushDirection(control);
			text = ComputeAndPushAlign(control, out fAlignAdded);
			control.AddStyleDeclaration(_styleSheet, _log, "text-align", text);
		}
		else
		{
			text = PeekInheritedAlign();
			AlignControlUsingMargins(control, text);
			fDirectionAdded = PushDirection(control);
			text = GetControlAlign(control);
			if (text.Length == 0)
			{
				text = GetAlignBasedOnDirections(control);
			}
			fAlignAdded = PushAlign(text);
		}
		if (_browser.Type == BrowserType.None && control is AspxInfoPathControl aspxInfoPathControl)
		{
			aspxInfoPathControl.Control.TextAlign = text;
		}
		if (control.Attributes.ContainsKey("align"))
		{
			control.RemoveAttribute("align");
		}
	}

	private string ComputeAndPushAlign(AspxControl control, out bool fAlignAdded)
	{
		fAlignAdded = false;
		string text = GetControlAlign(control);
		string text2 = ((!DescendantAlignAccordinglyToDirection(control)) ? text : GetAlignBasedOnDirections(control));
		if (!string.IsNullOrEmpty(text2))
		{
			fAlignAdded = PushAlign(text2);
		}
		if (text.Length == 0)
		{
			text = PeekInheritedAlign();
		}
		return text;
	}

	private static bool DescendantAlignAccordinglyToDirection(AspxControl control)
	{
		if (control is AspxInfoPathControl { Control: CollectionControl control2 })
		{
			return control2.DescendantAlignBasedOnDirection();
		}
		return false;
	}

	private string PeekInheritedAlign()
	{
		if (_alignStack.Count > 0)
		{
			return _alignStack.Peek();
		}
		return GetAlign(_directionStack.Peek());
	}

	private bool PushDirection(AspxControl control)
	{
		Direction controlDirection = GetControlDirection(control);
		if (controlDirection != Direction.Inherit)
		{
			_directionStack.Push(controlDirection);
			return true;
		}
		return false;
	}

	private static Direction GetControlDirection(AspxControl control)
	{
		string styleProperty = control.GetStyleProperty("direction");
		return GetDirection(styleProperty);
	}

	private bool PushAlign(string align)
	{
		_alignStack.Push(align);
		return true;
	}

	private string GetAlignBasedOnDirections(AspxControl control)
	{
		Direction direction = GetControlDirection(control);
		if (direction == Direction.Inherit)
		{
			direction = _directionStack.Peek();
		}
		return GetAlign(direction);
	}

	private static string GetAlign(Direction direction)
	{
		if (direction == Direction.RTL)
		{
			return "right";
		}
		return "left";
	}

	private static Direction GetDirection(string direction)
	{
		if (string.Equals(direction, "rtl", StringComparison.OrdinalIgnoreCase))
		{
			return Direction.RTL;
		}
		if (string.Equals(direction, "ltr", StringComparison.OrdinalIgnoreCase))
		{
			return Direction.LTR;
		}
		return Direction.Inherit;
	}

	private static string GetControlAlign(AspxControl control)
	{
		string value = control.GetStyleProperty("text-align", CssStyleSearchOptions.LocalOnly) as string;
		if (string.IsNullOrEmpty(value))
		{
			foreach (RuleSet item in control.CssClasses.ClassReferences[CssClassType.Normal])
			{
				if (item.Style.Declarations.ContainsKey("text-align"))
				{
					value = item.Style.Declarations["text-align"];
				}
			}
			if (string.IsNullOrEmpty(value) && !control.Attributes.TryGetValue("align", out value))
			{
				value = string.Empty;
			}
		}
		return value;
	}

	private static void AlignControlUsingMargins(AspxControl control, string align)
	{
		if (string.Equals(align, "left", StringComparison.OrdinalIgnoreCase))
		{
			control.AddToStyleAttribute("margin-right", "auto");
		}
		else if (string.Equals(align, "right", StringComparison.OrdinalIgnoreCase))
		{
			control.AddToStyleAttribute("margin-left", "auto");
		}
		else if (string.Equals(align, "center", StringComparison.OrdinalIgnoreCase))
		{
			control.AddToStyleAttribute("margin-left", "auto");
			control.AddToStyleAttribute("margin-right", "auto");
		}
	}

	internal static string GetAlignStyleUsingMargins(string align)
	{
		string result = string.Empty;
		if (string.Equals(align, "left", StringComparison.OrdinalIgnoreCase))
		{
			result = "margin-right:auto;";
		}
		else if (string.Equals(align, "right", StringComparison.OrdinalIgnoreCase))
		{
			result = "margin-left:auto;";
		}
		else if (string.Equals(align, "center", StringComparison.OrdinalIgnoreCase))
		{
			result = "margin-left:auto;margin-right:auto";
		}
		return result;
	}
}
