using System;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class RepeatingTableXslVisitor : XslDepthFirstWalkingVisitor
{
	private enum ParserContext
	{
		OutsideTable,
		Table,
		ColGroup,
		TBody,
		TrNoTd,
		TrAndTd
	}

	internal const string HiddingTextIndentValue = "-9999px";

	private const string DefaultTdStyle = "VERTICAL-ALIGN: top; BORDER-RIGHT: 1pt solid; BORDER-TOP: 1pt solid; BORDER-LEFT: 1pt solid; BORDER-BOTTOM: 1pt solid; ";

	private XslToAspxVisitor _baseVisitor;

	private AspxWriter _writer;

	private RepeatingTable _tableControl;

	private Solution _solution;

	private string _itemTemplateAspxControlName;

	private Browser _browser;

	private ParserContext _context;

	private bool _parsedRepeatingTbody;

	private bool _parsingRepeatingTbody;

	private bool _parsingHeaderTbody;

	private bool _borderStyleWarningShown;

	private XslElement _outerTableElement;

	internal RepeatingTableXslVisitor(XslToAspxVisitor baseVisitor, AspxWriter writer, Solution solution, Browser browser, RepeatingTable tableControl, string itemTemplateAspxControlName)
	{
		_baseVisitor = baseVisitor;
		_writer = writer;
		_browser = browser;
		_solution = solution;
		_tableControl = tableControl;
		_itemTemplateAspxControlName = itemTemplateAspxControlName;
		_context = ParserContext.OutsideTable;
	}

	private void ValidateContext(XslElement element)
	{
		bool flag;
		switch (element.Name.Name)
		{
		case "table":
			flag = _context == ParserContext.OutsideTable;
			break;
		case "col":
			flag = _context == ParserContext.ColGroup;
			break;
		case "colgroup":
			flag = _context == ParserContext.Table;
			break;
		case "tbody":
			flag = _context == ParserContext.Table;
			break;
		case "tr":
			flag = _context == ParserContext.TBody;
			break;
		case "td":
			flag = _context == ParserContext.TrAndTd || _context == ParserContext.TrNoTd;
			break;
		case "th":
		case "tf":
		case "thead":
		case "tfoot":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			LogInvalidHtmlError();
		}
	}

	private void LogInvalidHtmlError()
	{
		_solution.ConverterLog.Add(ConverterLogId.RepeatingTableBadHtml, ConverterLogLocation.Create(_outerTableElement));
	}

	internal override void VisitElement(XslElement element)
	{
		ValidateContext(element);
		switch (element.Name.Name)
		{
		case "table":
			_context = ParserContext.Table;
			WriteTableRoot(element);
			_context = ParserContext.OutsideTable;
			break;
		case "colgroup":
			_context = ParserContext.ColGroup;
			WriteColGroup(element);
			_context = ParserContext.Table;
			break;
		case "td":
			WriteTD(element);
			break;
		case "tbody":
			_context = ParserContext.TBody;
			if (ConverterUtils.CompareXctName(element, "repeatingtable"))
			{
				if (_parsedRepeatingTbody)
				{
					LogInvalidHtmlError();
				}
				WriteRepeatingTBody(element);
				_parsedRepeatingTbody = true;
			}
			else
			{
				WriteStaticTbody(element);
			}
			_context = ParserContext.Table;
			break;
		case "tr":
			_context = ParserContext.TrNoTd;
			if (!_parsingRepeatingTbody)
			{
				WriteStaticTr(element);
			}
			else
			{
				WriteRepeatingTr(element);
			}
			_context = ParserContext.TBody;
			break;
		default:
			_baseVisitor.VisitElement(element);
			break;
		}
	}

	private void WriteTableRoot(XslElement element)
	{
		_writer.WriteStartElement("div", element.LogLocation);
		_writer.WriteAttributeString("width", "100%");
		_writer.WriteStartElement(element.Name.Name, element.LogLocation);
		_writer.WriteAttributeString("cellpadding", "0px");
		_writer.WriteAttributeString("cellspacing", "0px");
		ConverterUtils.AddStyleInformation(element, _writer);
		if (element.Attributes.Contains("title", ""))
		{
			_writer.WriteAttributeString("title", element.Attributes["title", ""].GetValue());
			_writer.WriteStartElement("caption", element.LogLocation);
			_writer.WriteAttributeString("style", "font-size:0pt;text-indent:-9999px;");
			_writer.WriteString(element.Attributes["title", ""].GetValue(), element.LogLocation);
			_writer.WriteEndElement();
		}
		_outerTableElement = element;
		VisitChildInstructions(element);
		_writer.WriteEndElement();
		_writer.WriteEndElement();
	}

	private void WriteColGroup(XslElement element)
	{
		_writer.WriteStartElement("colgroup", element.LogLocation);
		_writer.WriteStartElement("col", element.LogLocation);
		if (_browser.Type != BrowserType.IE7Strict)
		{
			_writer.WriteAttributeString("style", "width:0px;");
		}
		else
		{
			_writer.WriteAttributeString("style", "width:0%;");
		}
		_writer.WriteEndElement();
		_baseVisitor.VisitChildInstructions(element);
		_writer.WriteEndElement();
	}

	private void WriteStaticTbody(XslElement element)
	{
		XslAttribute attribute = element.GetAttribute("class");
		if (attribute != null && string.Compare(attribute.GetValue(), "xdTableHeader", StringComparison.OrdinalIgnoreCase) == 0)
		{
			_parsingHeaderTbody = true;
			_writer.WriteStartElement("thead", element.LogLocation);
		}
		else if (attribute != null && string.Compare(attribute.GetValue(), "xdTableFooter", StringComparison.OrdinalIgnoreCase) == 0)
		{
			_writer.WriteStartElement("tfoot", element.LogLocation);
		}
		else
		{
			_writer.WriteStartElement(element.Name.Name, element.LogLocation);
		}
		ConverterUtils.AddStyleInformation(element, _writer);
		_baseVisitor.VisitAttributes(element.Attributes);
		base.VisitElement(element);
		_parsingHeaderTbody = false;
		_writer.WriteEndElement();
	}

	private void WriteStaticTr(XslElement element)
	{
		_writer.WriteStartElement(element.Name.Name, element.LogLocation);
		ConverterUtils.AddStyleInformation(element, _writer);
		_baseVisitor.VisitAttributes(element.Attributes);
		base.VisitElement(element);
		if (_context == ParserContext.TrNoTd)
		{
			_writer.WriteStartElement("td", element.LogLocation);
			_writer.WriteEndElement();
			_context = ParserContext.TrAndTd;
		}
		_writer.WriteEndElement();
	}

	private void WriteRepeatingTr(XslElement element)
	{
		string style = GetStyle(element);
		if (!string.IsNullOrEmpty(style))
		{
			_tableControl.GetAspxControl(_browser.Type).Attributes.Add("style", style);
		}
		base.VisitElement(element);
	}

	private void WriteRepeatingTBody(XslElement element)
	{
		_parsingRepeatingTbody = true;
		CollectionControl.VerifyCollectionControlXslAttributes(element, _solution);
		_writer.WriteInfoPathStartControl(_tableControl.ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)_writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(_browser, _tableControl);
		CollectionControl.CheckIfTopLevelSectionQuirks(_browser, _solution, aspxInfoPathControl);
		_writer.WriteInfoPathStartControl(_itemTemplateAspxControlName, element.LogLocation);
		if (_browser.IsStandard)
		{
			_tableControl.HookupContainerControlStandards((AspxInfoPathControl)_writer.CurrentControl, _browser, _tableControl);
		}
		else
		{
			_tableControl.HookupContainerControlQuirks((AspxInfoPathControl)_writer.CurrentControl, _browser, _tableControl, _solution, element);
		}
		if (_browser.Type == BrowserType.None)
		{
			_tableControl.Direction = ConverterUtils.GetDirectionStyle(element, _solution);
		}
		XslForEach forEachFromTBody = GetForEachFromTBody(element);
		if (forEachFromTBody != null)
		{
			if (_browser.Type == BrowserType.None)
			{
				ConverterLogLocation logLocation = ConverterLogLocation.Create(_outerTableElement);
				if (forEachFromTBody.SelectXPath.Contains("[") && forEachFromTBody.SelectXPath.Contains("]"))
				{
					forEachFromTBody.SelectXPath = forEachFromTBody.SelectXPath.Substring(0, forEachFromTBody.SelectXPath.IndexOf("[", StringComparison.Ordinal)).Trim();
				}
				ParsedXPath xPath = _solution.XPathManager.CreateXPath(forEachFromTBody.SelectXPath, forEachFromTBody.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, logLocation);
				_tableControl.SnippetElement.SetBindingXPath(xPath, logLocation);
				_tableControl.ContainerControl.SnippetElement.SetUnsafeBindingXPath(_solution.XPathManager.CreateXPath(XPathManager.StaticXPath.Self));
			}
			VisitChildInstructions(forEachFromTBody);
		}
		else
		{
			VisitChildInstructions(element.ChildInstructions[0]);
		}
		_context = ParserContext.TrAndTd;
		_writer.WriteInfoPathEndControl();
		_writer.WriteInfoPathEndControl();
		_parsingRepeatingTbody = false;
	}

	private void WriteTD(XslElement element)
	{
		string overrideStyle = null;
		if (_browser.RootBrowserType == BrowserType.IE || _browser.Type == BrowserType.None)
		{
			Border border = null;
			string style = GetStyle(element);
			if (style != null)
			{
				CssScanner scanner = new CssScanner(_solution.ConverterLog, element.LogLocation, GetStyle(element));
				CssStyle cssStyle = new CssStyle();
				cssStyle.Parse(scanner);
				border = cssStyle.Border;
			}
			if (border != null)
			{
				bool flag = false;
				StringBuilder stringBuilder = new StringBuilder();
				TextWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
				if (_context == ParserContext.TrNoTd && border.Width.Left != null && _browser.RenderType != RenderType.Strict)
				{
					border.Width.Left.Value *= 2.0;
				}
				if (border.Style.Left != null)
				{
					BorderStyle.StyleType adjustedBorderStyle = GetAdjustedBorderStyle(border.Style.Left);
					if (border.Style.Left.Type != adjustedBorderStyle)
					{
						border.Style.Left.Type = adjustedBorderStyle;
						flag = true;
					}
				}
				if (border.Style.Right != null)
				{
					BorderStyle.StyleType adjustedBorderStyle = GetAdjustedBorderStyle(border.Style.Right);
					if (border.Style.Right.Type != adjustedBorderStyle)
					{
						border.Style.Right.Type = adjustedBorderStyle;
						flag = true;
					}
				}
				if (border.Style.Top != null)
				{
					BorderStyle.StyleType adjustedBorderStyle = GetAdjustedBorderStyle(border.Style.Top);
					if (border.Style.Top.Type != adjustedBorderStyle)
					{
						border.Style.Top.Type = adjustedBorderStyle;
						flag = true;
					}
				}
				if (border.Style.Bottom != null)
				{
					BorderStyle.StyleType adjustedBorderStyle = GetAdjustedBorderStyle(border.Style.Bottom);
					if (border.Style.Bottom.Type != adjustedBorderStyle)
					{
						border.Style.Bottom.Type = adjustedBorderStyle;
						flag = true;
					}
				}
				if (flag && !_borderStyleWarningShown)
				{
					_solution.ConverterLog.Add(ConverterLogId.RepeatingTableBorderStyleUnsupported, ConverterLogLocation.Create(_outerTableElement));
					_borderStyleWarningShown = true;
				}
				if (_browser.RootBrowserType == BrowserType.IE)
				{
					border.Render(textWriter);
					textWriter.Flush();
					overrideStyle = stringBuilder.ToString();
				}
			}
		}
		if (_context == ParserContext.TrNoTd)
		{
			if (!_parsingRepeatingTbody)
			{
				if (_parsingHeaderTbody)
				{
					_writer.WriteStartElement("th", element.LogLocation);
					_writer.WriteAttributeString("scope", "col");
					_writer.WriteAttributeString("style", "line-height:0px;font-size:0pt;padding:0px;text-indent:-9999px;");
					_writer.WriteString(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.WidgetRepeatingTableHeader), element.LogLocation);
				}
				else
				{
					_writer.WriteStartElement("td", element.LogLocation);
				}
				_writer.WriteEndElement();
			}
			_context = ParserContext.TrAndTd;
		}
		if (_parsingHeaderTbody)
		{
			_writer.WriteStartElement("th", element.LogLocation);
			_writer.WriteAttributeString("scope", "col");
		}
		else
		{
			_writer.WriteStartElement("td", element.LogLocation);
		}
		string styleInformationWithDefault = GetStyleInformationWithDefault(element, "VERTICAL-ALIGN: top; BORDER-RIGHT: 1pt solid; BORDER-TOP: 1pt solid; BORDER-LEFT: 1pt solid; BORDER-BOTTOM: 1pt solid; ", overrideStyle);
		if (styleInformationWithDefault != null)
		{
			_writer.WriteAttributeString("style", styleInformationWithDefault);
		}
		VisitAttributesForTd(element.Attributes, styleInformationWithDefault);
		_baseVisitor.VisitChildInstructions(element);
		_writer.WriteEndElement();
	}

	internal void VisitAttributesForTd(XslAttributes attributes, string overrideStyle)
	{
		foreach (XslAttribute attribute in attributes)
		{
			if (attribute.Name.Name == "style")
			{
				_writer.WriteAttributeString("style", overrideStyle);
			}
			else
			{
				_baseVisitor.VisitAttribute(attribute);
			}
		}
	}

	private static BorderStyle.StyleType GetAdjustedBorderStyle(BorderStyle borderStyle)
	{
		BorderStyle.StyleType styleType = borderStyle.Type;
		if (styleType != BorderStyle.StyleType.Uninitialized && styleType != BorderStyle.StyleType.Solid && styleType != BorderStyle.StyleType.None && styleType != BorderStyle.StyleType.Hidden)
		{
			styleType = BorderStyle.StyleType.Solid;
		}
		return styleType;
	}

	private static string GetStyle(XslElement element)
	{
		return element.GetAttribute("style")?.GetValue();
	}

	private static string GetStyleInformationWithDefault(XslElement element, string defaultStyle, string overrideStyle)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(defaultStyle);
		if (element.Attributes.Count != 0 && element.Attributes.Contains("style", ""))
		{
			stringBuilder.Append(element.Attributes["style", ""].GetValue());
		}
		if (overrideStyle != null)
		{
			stringBuilder.Append(";");
			stringBuilder.Append(overrideStyle);
		}
		return stringBuilder.ToString();
	}

	internal static XslForEach GetForEachFromTBody(XslInstruction tbodyInstruction, out bool foundFilter)
	{
		XslInstruction xslInstruction = null;
		XslElement xslElement = tbodyInstruction as XslElement;
		foundFilter = false;
		if (xslElement == null || !ConverterUtils.CompareXctName(xslElement, "repeatingtable"))
		{
			return null;
		}
		foreach (XslInstruction childInstruction in tbodyInstruction.ChildInstructions)
		{
			xslInstruction = childInstruction as XslForEach;
			if (xslInstruction != null)
			{
				break;
			}
			if (!(childInstruction is XslIf xslIf) || !xslIf.Test.StartsWith("function-available", StringComparison.Ordinal) || childInstruction.ChildInstructions.Count <= 0)
			{
				continue;
			}
			foreach (XslInstruction childInstruction2 in childInstruction.ChildInstructions)
			{
				if (childInstruction2 is XslForEach)
				{
					xslInstruction = (XslForEach)childInstruction2;
					foundFilter = false;
				}
			}
		}
		if (xslInstruction == null && !foundFilter)
		{
			return null;
		}
		return xslInstruction as XslForEach;
	}

	internal static XslForEach GetForEachFromTBody(XslInstruction tbodyInstruction)
	{
		bool foundFilter;
		return GetForEachFromTBody(tbodyInstruction, out foundFilter);
	}
}
