using System;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class ListCollection : CollectionControl
{
	private const string TemplateName = "ListCollection_Template";

	internal static ControlManifest ListCollectionManifest = ControlManifest.GetControlManifest("ListCollection");

	private ControlField<string> _listType;

	private ControlField<string> _listStartValue;

	private ControlField<ParsedXPath> _parentXPath;

	private ControlField<string> _prefix;

	private ControlField<string> _localName;

	internal override ControlManifest ControlManifest => ListCollectionManifest;

	internal string ListType
	{
		get
		{
			return _listType.Get();
		}
		private set
		{
			_listType.Set(value);
		}
	}

	internal string ListStartValue
	{
		get
		{
			return _listStartValue.Get();
		}
		private set
		{
			_listStartValue.Set(value);
		}
	}

	internal ParsedXPath ParentXPath
	{
		get
		{
			return _parentXPath.Get();
		}
		private set
		{
			_parentXPath.Set(value);
		}
	}

	internal string Prefix
	{
		get
		{
			return _prefix.Get();
		}
		private set
		{
			_prefix.Set(value);
		}
	}

	internal string LocalName
	{
		get
		{
			return _localName.Get();
		}
		private set
		{
			_localName.Set(value);
		}
	}

	internal ListCollection(Solution solution, XslElement element)
		: base(solution, element, "ListCollection_Template")
	{
		_listType = new ControlField<string>();
		_listStartValue = new ControlField<string>();
		_parentXPath = new ControlField<ParsedXPath>();
		_prefix = new ControlField<string>();
		_localName = new ControlField<string>();
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(_listType.Serialize());
		writer.Write(_listStartValue.Serialize());
		ParsedXPath.SerializationHelper.Serialize(writer, _parentXPath.Serialize());
		writer.Write(_prefix.Serialize());
		writer.Write(_localName.Serialize());
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(base.Solution.XPathManager);
		base.Deserialize(reader, view);
		_listType.Deserialize(reader.ReadString());
		_listStartValue.Deserialize(reader.ReadString());
		_parentXPath.Deserialize(serializationHelper.Deserialize(reader));
		_prefix.Deserialize(reader.ReadString());
		_localName.Deserialize(reader.ReadString());
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if ((ConverterUtils.CompareXctName(element, "PlainList") || ConverterUtils.CompareXctName(element, "NumberedList") || ConverterUtils.CompareXctName(element, "BulletedList")) && base.Solution.Information.MinimalClientToOpen >= ClientVersion.InfoPath14)
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		CollectionControl.VerifyCollectionControlXslAttributes(element, base.Solution);
		ListCollection listCollection = new ListCollection(solution, element);
		listCollection.ListType = ParseListType(element);
		listCollection.ListStartValue = ParseListStartValue(element);
		CollectionControl.ParseCollectionControlAttributes(element, listCollection);
		ConverterUtils.ProcessFilters(element, solution, listCollection, currentView);
		return listCollection;
	}

	protected override bool SpecialCaseStyles()
	{
		return true;
	}

	private static string ParseListType(XslElement element)
	{
		string result = string.Empty;
		if (element.ChildInstructions[0] is XslElement xslElement && xslElement.Name.Name == "ol")
		{
			XslAttribute attribute = xslElement.GetAttribute("style");
			if (attribute != null)
			{
				string value = attribute.GetValue();
				int num = value.IndexOf("LIST-STYLE-TYPE:", StringComparison.OrdinalIgnoreCase) + 17;
				int num2 = value.IndexOf(";", num, StringComparison.OrdinalIgnoreCase);
				if (num2 < 0)
				{
					num2 = value.Length - num;
				}
				result = value.Substring(num, num2);
			}
		}
		return result;
	}

	private static string ParseListStartValue(XslElement element)
	{
		string result = "1";
		if (element.ChildInstructions[0] is XslElement xslElement && xslElement.Name.Name == "ol")
		{
			XslAttribute attribute = xslElement.GetAttribute("start");
			if (attribute != null)
			{
				result = attribute.GetValue();
			}
		}
		return result;
	}

	private static XslForEach ParseListBinding(XslElement element, BaseControl control)
	{
		XslElement xslElement = ((element.ChildInstructions.Count == 1) ? (element.ChildInstructions[0] as XslElement) : null);
		XslForEach xslForEach = null;
		if (xslElement != null && xslElement.Name.Name == "ol")
		{
			xslForEach = xslElement.SelectChild(XslInstructionType.ForEach) as XslForEach;
			if (xslForEach == null && xslElement.SelectChild(XslInstructionType.If) is XslIf xslIf)
			{
				xslForEach = xslIf.SelectChild(XslInstructionType.ForEach) as XslForEach;
			}
		}
		return xslForEach;
	}

	protected override ContainerControl CreateContainerControl(Solution solution, XslElement element)
	{
		return new ListContainer(solution, element);
	}

	protected override void RenderClientSnippetCollectionContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(ListType);
		writer.WriteValue(ListStartValue);
		writer.WriteEndArray();
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		if (!scriptRepository.ContainsKnownVariable("ListCollection_Template"))
		{
			using (ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable("ListCollection_Template"))
			{
				HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
				htmlTemplateWriter.WriteStartTemplate();
				htmlTemplateWriter.WriteStartElement(HtmlElement.OL);
				htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
				htmlTemplateWriter.WriteAttributeValue("margin-top:0px;");
				htmlTemplateWriter.WriteAttributeValue("margin-bottom:0px;");
				htmlTemplateWriter.WriteAttributeValue("LIST-STYLE-TYPE: ");
				htmlTemplateWriter.WriteSpecialAttributeValue(10);
				htmlTemplateWriter.WriteEndAttribute();
				HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Start, 11);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Class, 2);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Id, 1);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.OriginalId, 104);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
				HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Title, 6);
				htmlTemplateWriter.WriteControlPlaceHolder(5);
				htmlTemplateWriter.WriteEndElement();
				htmlTemplateWriter.WriteEndTemplate();
			}
		}
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		CollectionControl.VerifyCollectionControlXslAttributes(element, solution);
		if (browser.RootBrowserType == BrowserType.IE)
		{
			writer.WriteStartElement("span", element.LogLocation);
		}
		else
		{
			writer.WriteStartElement("div", element.LogLocation);
		}
		XslAttribute attribute = element.GetAttribute("style");
		CssStyle cssStyle = new CssStyle();
		string value = "inline-block";
		if (attribute != null)
		{
			CssScanner scanner = new CssScanner(solution.ConverterLog, element.LogLocation, attribute.GetValue());
			cssStyle.Parse(scanner);
			if (cssStyle.Declarations.TryGetValue("display", out var _))
			{
				cssStyle.Declarations.Remove("display");
			}
			if (cssStyle.Declarations.TryGetValue("height", out var value3))
			{
				cssStyle.Declarations.Add("min-height", value3);
				cssStyle.Declarations.Remove("height");
			}
			if (browser.Type != BrowserType.IE && (!cssStyle.Declarations.TryGetValue("width", out var value4) || value4 == "100%"))
			{
				cssStyle.Declarations.Remove("width");
				value = "block";
			}
		}
		cssStyle.Declarations.Add("display", value);
		writer.WriteAttributeString("style", cssStyle.StyleToString());
		attribute = element.GetAttribute("class");
		if (attribute != null)
		{
			writer.WriteAttributeString("class", attribute.GetValue());
		}
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		CollectionControl.CheckIfTopLevelSectionQuirks(browser, solution, aspxInfoPathControl);
		XslForEach xslForEach = ParseListBinding(element, control);
		if (browser.Type == BrowserType.None && xslForEach != null)
		{
			string selectXPath = xslForEach.SelectXPath;
			ParsedXPath parsedXPath = solution.XPathManager.CreateXPath(selectXPath, element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, element.LogLocation);
			control.SnippetElement.SetBindingXPath(parsedXPath, element.LogLocation);
			List<AstNode> xPathSteps = parsedXPath.GetXPathSteps();
			if (control is ListCollection listCollection)
			{
				if (xPathSteps.Count > 1)
				{
					listCollection.ParentXPath = ParsedXPath.ReconstructParsedXPath(xPathSteps[1], parsedXPath.NamespaceManager);
					solution.XPathManager.RegisterXPath(listCollection.ParentXPath);
				}
				else
				{
					listCollection.ParentXPath = solution.XPathManager.CreateXPath(XPathManager.StaticXPath.Self);
				}
				listCollection.Prefix = ((Axis)xPathSteps[0]).Prefix;
				listCollection.LocalName = ((Axis)xPathSteps[0]).Name;
			}
		}
		writer.WriteInfoPathStartControl("ItemTemplate", element.LogLocation);
		HookupContainerControlQuirks((AspxInfoPathControl)writer.CurrentControl, browser, (CollectionControl)control, solution, element);
		if (xslForEach != null)
		{
			if (xslForEach.ChildInstructions.Count > 0 && xslForEach.ChildInstructions[0].ChildInstructions.Count > 0)
			{
				if (xslForEach.ChildInstructions[0].ChildInstructions[0] is XslElement xslElement && xslElement.Name.Name == "span")
				{
					visitor.VisitElement(xslElement);
				}
				else
				{
					control.Solution.ConverterLog.Add(ConverterLogId.ControlBadHtml, control.LogLocation);
				}
			}
			else
			{
				control.Solution.ConverterLog.Add(ConverterLogId.ControlBadHtml, control.LogLocation);
			}
		}
		writer.WriteInfoPathEndControl();
		writer.WriteInfoPathEndControl();
		writer.WriteEndElement();
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		if (scriptRepository.ContainsKnownVariable("ListCollection_Template"))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable("ListCollection_Template");
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.OL);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("margin-right:0px;");
		htmlTemplateWriter.WriteAttributeValue("margin-top:0px;");
		htmlTemplateWriter.WriteAttributeValue("margin-bottom:0px;");
		if (IsRtl(view.ViewControl))
		{
			htmlTemplateWriter.WriteAttributeValue("padding-right: 40px;");
		}
		else
		{
			htmlTemplateWriter.WriteAttributeValue("padding-left: 40px;");
		}
		htmlTemplateWriter.WriteAttributeValue("LIST-STYLE-TYPE: ");
		htmlTemplateWriter.WriteSpecialAttributeValue(10);
		htmlTemplateWriter.WriteEndAttribute();
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Start, 11);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Class, 2);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Id, 1);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.OriginalId, 104);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Title, 6);
		htmlTemplateWriter.WriteControlPlaceHolder(5);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		CollectionControl.VerifyCollectionControlXslAttributes(element, solution);
		writer.WriteStartElement("div", element.LogLocation);
		XslAttribute attribute = element.GetAttribute("style");
		CssStyle cssStyle = new CssStyle();
		string value = "inline-block";
		if (attribute != null)
		{
			CssScanner scanner = new CssScanner(solution.ConverterLog, element.LogLocation, attribute.GetValue());
			cssStyle.Parse(scanner);
			if (cssStyle.Declarations.TryGetValue("display", out var _))
			{
				cssStyle.Declarations.Remove("display");
			}
			if (cssStyle.Declarations.TryGetValue("height", out var value3))
			{
				cssStyle.Declarations.Add("min-height", value3);
				cssStyle.Declarations.Remove("height");
			}
			if (!cssStyle.Declarations.TryGetValue("width", out var value4) || value4 == "100%")
			{
				cssStyle.Declarations.Remove("width");
				value = "block";
			}
		}
		cssStyle.Declarations.Add("display", value);
		writer.WriteAttributeString("style", cssStyle.StyleToString());
		attribute = element.GetAttribute("class");
		if (attribute != null)
		{
			writer.WriteAttributeString("class", attribute.GetValue());
		}
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		XslForEach xslForEach = ParseListBinding(element, control);
		writer.WriteInfoPathStartControl("ItemTemplate", element.LogLocation);
		HookupContainerControlStandards((AspxInfoPathControl)writer.CurrentControl, browser, (CollectionControl)control);
		if (xslForEach != null)
		{
			if (xslForEach.ChildInstructions.Count > 0 && xslForEach.ChildInstructions[0].ChildInstructions.Count > 0)
			{
				if (xslForEach.ChildInstructions[0].ChildInstructions[0] is XslElement xslElement && xslElement.Name.Name == "span")
				{
					visitor.VisitElement(xslElement);
				}
				else
				{
					control.Solution.ConverterLog.Add(ConverterLogId.ControlBadHtml, control.LogLocation);
				}
			}
			else
			{
				control.Solution.ConverterLog.Add(ConverterLogId.ControlBadHtml, control.LogLocation);
			}
		}
		writer.WriteInfoPathEndControl();
		writer.WriteInfoPathEndControl();
		writer.WriteEndElement();
	}
}
