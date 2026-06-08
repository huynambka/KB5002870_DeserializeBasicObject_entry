using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class HtmlFixupVisitor : AspxDepthFirstWalkingVisitor
{
	private ConverterLog _log;

	private Browser _browser;

	private List<AspxControl> _controlsToRemove;

	internal HtmlFixupVisitor(ConverterLog log, Browser browser)
	{
		_log = log;
		_browser = browser;
		_controlsToRemove = new List<AspxControl>();
	}

	internal override void VisitDocument(AspxDocument document)
	{
		base.VisitDocument(document);
		foreach (AspxControl item in _controlsToRemove)
		{
			item.Name = "div";
		}
	}

	internal override void VisitHtmlControl(AspxHtmlControl control)
	{
		FixDepricatedFont(control);
		FixDepricatedIgnorableControls(control);
		FixDepricatedConvertableControls(control);
		FixDepricatedAttributes(control);
		FixHyperLinksToNewTarget(control);
		FixTHeadBackground(control);
		base.VisitHtmlControl(control);
	}

	private static void FixTHeadBackground(AspxHtmlControl control)
	{
		if (control.Name == "thead")
		{
			if (control.Attributes.ContainsKey("style"))
			{
				control.Attributes["style"] += "background-color:transparent;";
			}
			else
			{
				control.Attributes.Add("style", "background-color:transparent;");
			}
		}
	}

	internal void FixDepricatedFont(AspxHtmlControl control)
	{
		if (!(control.Name == "font"))
		{
			return;
		}
		if (_browser.RenderType == RenderType.Strict && control.ChildControls.Count == 0)
		{
			control.RemoveFromRendering();
			return;
		}
		control.Name = "span";
		if (control.Attributes.TryGetValue("face", out var value))
		{
			control.AddToStyleAttribute("font-family", value);
			control.Attributes.Remove("face");
		}
		if (control.Attributes.TryGetValue("size", out var value2))
		{
			string empty = string.Empty;
			switch (value2)
			{
			case "1":
				empty = "xx-small";
				break;
			case "2":
				empty = "x-small";
				break;
			case "3":
				empty = "small";
				break;
			case "4":
				empty = "medium";
				break;
			case "5":
				empty = "large";
				break;
			case "6":
				empty = "x-large";
				break;
			case "7":
				empty = "xx-large";
				break;
			case "+0":
				empty = null;
				break;
			case "+1":
				empty = "110%";
				break;
			case "+2":
				empty = "150%";
				break;
			case "+3":
				empty = "200%";
				break;
			case "+4":
				empty = "300%";
				break;
			case "-0":
				empty = null;
				break;
			case "-1":
				empty = "80%";
				break;
			case "-2":
				empty = "60%";
				break;
			case "-3":
				empty = "60%";
				break;
			case "-4":
				empty = "60%";
				break;
			default:
				_log.Add(ConverterLogId.ConverterFixupFontSizeFontTag, control.LogLocation, value2);
				empty = null;
				break;
			}
			if (empty != null)
			{
				control.AddToStyleAttribute("font-size", empty);
			}
			control.Attributes.Remove("size");
		}
		control.AddToStyleAttribute("display", "inline");
		if (control.Attributes.TryGetValue("color", out var value3))
		{
			control.AddToStyleAttribute("color", value3);
			control.Attributes.Remove("color");
		}
		foreach (AspxControl childControl in control.ChildControls)
		{
			string value4 = null;
			if ((childControl.Name == "div" && !childControl.Attributes.TryGetValue("display", out value4)) || (childControl.Attributes.ContainsKey("display") && value4 == "block"))
			{
				control.AddToStyleAttribute("display", "block");
				break;
			}
		}
	}

	internal void FixDepricatedIgnorableControls(AspxHtmlControl control)
	{
		switch (control.Name)
		{
		case "area":
		case "bdo":
		case "bgsound":
		case "embed":
		case "fieldset":
		case "frame":
		case "frameset":
		case "iframe":
		case "object":
		case "legend":
		case "marquee":
		case "param":
		case "q":
		case "ruby":
		case "textarea":
		case "applet":
		case "basefont":
		case "dir":
		case "isindex":
		case "menu":
			_log.Add(ConverterLogId.ConverterFixupDeprecatedRemovedTag, control.LogLocation, control.Name);
			_controlsToRemove.Add(control);
			break;
		}
	}

	internal static void FixDepricatedConvertableControls(AspxHtmlControl control)
	{
		if (control.Name == "strike" || control.Name == "s")
		{
			control.Name = "span";
			control.AddToStyleAttribute("text-decoration", "line-through");
			control.AddToStyleAttribute("display", "inline");
		}
		if (control.Name == "u")
		{
			control.Name = "span";
			control.AddToStyleAttribute("text-decoration", "underline");
			control.AddToStyleAttribute("display", "inline");
		}
		if (control.Name == "b" || control.Name == "strong")
		{
			control.Name = "span";
			control.AddToStyleAttribute("font-weight", "700");
			control.AddToStyleAttribute("display", "inline");
		}
		if (control.Name == "center")
		{
			control.Name = "div";
			control.AddToStyleAttribute("text-align", "center");
		}
		if (control.Name == "listing" || control.Name == "plaintext" || control.Name == "xmp")
		{
			control.Name = "pre";
		}
	}

	internal void FixDepricatedAttributes(AspxHtmlControl control)
	{
		Dictionary<string, string> attributes = control.Attributes;
		string name = control.Name;
		if (attributes.TryGetValue("bgcolor", out var value))
		{
			control.AddToStyleAttribute("background-color", value);
			attributes.Remove("bgcolor");
		}
		if (attributes.TryGetValue("background", out value))
		{
			value = "uri(" + value.Replace("'", "&apos;") + ")";
			control.AddToStyleAttribute("background-image", value);
			control.AddToStyleAttribute("background-repeat", "repeat");
			attributes.Remove("background");
		}
		if (name == "body")
		{
			if (attributes.TryGetValue("text", out value))
			{
				control.AddToStyleAttribute("color", value);
				attributes.Remove("text");
			}
			if (attributes.ContainsKey("alink"))
			{
				_log.Add(ConverterLogId.ConverterFixupDeprecatedLinkStyling, control.LogLocation, "alink");
				attributes.Remove("alink");
			}
			if (attributes.ContainsKey("vlink"))
			{
				_log.Add(ConverterLogId.ConverterFixupDeprecatedLinkStyling, control.LogLocation, "vlink");
				attributes.Remove("vlink");
			}
			if (attributes.ContainsKey("link"))
			{
				_log.Add(ConverterLogId.ConverterFixupDeprecatedLinkStyling, control.LogLocation, "link");
				attributes.Remove("link");
			}
		}
		if (control.Attributes.TryGetValue("height", out value) && name != "object" && name != "img")
		{
			control.AddToStyleAttribute("height", value);
			attributes.Remove("height");
		}
		if (control.Attributes.TryGetValue("width", out value))
		{
			switch (name)
			{
			default:
				control.AddToStyleAttribute("width", value);
				attributes.Remove("width");
				break;
			case "object":
			case "img":
			case "table":
			case "colgroup":
			case "col":
				break;
			}
		}
		string[] array = new string[7] { "hspace", "vspace", "nowrap", "language", "clear", "noshade", "compact" };
		string[] array2 = array;
		foreach (string key in array2)
		{
			if (attributes.ContainsKey(key))
			{
				attributes.Remove(key);
			}
		}
		switch (name)
		{
		case "li":
		case "ol":
		case "ul":
		{
			if (!attributes.TryGetValue("type", out var value2))
			{
				break;
			}
			string empty = string.Empty;
			switch (value2)
			{
			case "1":
				empty = "decimal";
				break;
			case "a":
				empty = ((_browser.Type != BrowserType.IE && _browser.Type != BrowserType.IE7Strict) ? "lower-latin" : "lower-alpha");
				break;
			case "A":
				empty = ((_browser.Type != BrowserType.IE && _browser.Type != BrowserType.IE7Strict) ? "upper-latin" : "upper-alpha");
				break;
			case "i":
				empty = "lower-roman";
				break;
			case "I":
				empty = "upper-roman";
				break;
			default:
				switch (value2.ToLowerInvariant())
				{
				case "disc":
				case "square":
				case "circle":
					empty = value2.ToLowerInvariant();
					break;
				default:
					empty = "decimal";
					_log.Add(ConverterLogId.ConverterFixupUnknownListType, control.LogLocation, value2);
					break;
				}
				break;
			}
			control.AddToStyleAttribute("list-style-type", empty);
			attributes.Remove("type");
			break;
		}
		}
		if (name == "link" && attributes.ContainsKey("value"))
		{
			attributes.Remove("value");
		}
		if (name == "table" && attributes.ContainsKey("border"))
		{
			attributes.Remove("border");
		}
	}

	internal static void FixHyperLinksToNewTarget(AspxHtmlControl control)
	{
		if (control.Name == "a")
		{
			if (control.Attributes.ContainsKey("target"))
			{
				control.Attributes["target"] = "_blank";
			}
			else
			{
				control.Attributes.Add("target", "_blank");
			}
		}
	}
}
