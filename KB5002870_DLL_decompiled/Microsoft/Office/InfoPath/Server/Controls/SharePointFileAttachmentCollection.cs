using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class SharePointFileAttachmentCollection : CollectionControl
{
	private const string TemplateName = "SharePointFileAttachmentCollection_Template";

	private const string PrintTemplateName = "SharePointFileAttachmentCollectionPrint_Template";

	private const string TableCellPaddingStyle = "padding-top:5px;padding-bottom:5px;";

	internal static ControlManifest SharePointFileAttachmentCollectionManifest = ControlManifest.GetControlManifest("SharePointFileAttachmentCollection");

	private ControlField<ParsedXPath> _parentXPath;

	private ControlField<string> _prefix;

	private ControlField<string> _localName;

	private ControlField<string> _style;

	private ControlField<string> _accessKey;

	internal override ControlManifest ControlManifest => SharePointFileAttachmentCollectionManifest;

	internal ParsedXPath ParentXPath
	{
		get
		{
			return _parentXPath.Get();
		}
		set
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
		set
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

	private string Style
	{
		get
		{
			return _style.Get();
		}
		set
		{
			_style.Set(value);
		}
	}

	private string AccessKey
	{
		get
		{
			return _accessKey.Get();
		}
		set
		{
			_accessKey.Set(value);
		}
	}

	internal SharePointFileAttachmentCollection(Solution solution, XslElement element)
		: base(solution, element, "SharePointFileAttachmentCollection_Template")
	{
		_parentXPath = new ControlField<ParsedXPath>();
		_prefix = new ControlField<string>();
		_localName = new ControlField<string>();
		_style = new ControlField<string>();
		_accessKey = new ControlField<string>();
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		ParsedXPath.SerializationHelper.Serialize(writer, _parentXPath.Serialize());
		writer.Write(_prefix.Serialize());
		writer.Write(_localName.Serialize());
		writer.WriteStringOrNull(_style.Serialize());
		writer.WriteStringOrNull(_accessKey.Serialize());
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(base.Solution.XPathManager);
		base.Deserialize(reader, view);
		_parentXPath.Deserialize(serializationHelper.Deserialize(reader));
		_prefix.Deserialize(reader.ReadString());
		_localName.Deserialize(reader.ReadString());
		_style.Deserialize(reader.ReadStringOrNull());
		_accessKey.Deserialize(reader.ReadStringOrNull());
	}

	internal static XslForEach GetForEachFromXslElement(XslElement xslElement)
	{
		XslForEach xslForEach = null;
		foreach (XslInstruction childInstruction in xslElement.ChildInstructions)
		{
			if (childInstruction is XslForEach result)
			{
				return result;
			}
			foreach (XslInstruction childInstruction2 in childInstruction.ChildInstructions)
			{
				if (childInstruction2 is XslForEach result2)
				{
					return result2;
				}
			}
		}
		return null;
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "SharePointFileAttachment") && base.Solution.Information.MinimalClientToOpen >= ClientVersion.InfoPath14)
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		CollectionControl.VerifyCollectionControlXslAttributes(element, base.Solution);
		SharePointFileAttachmentCollection sharePointFileAttachmentCollection = new SharePointFileAttachmentCollection(solution, element);
		CollectionControl.ParseCollectionControlAttributes(element, sharePointFileAttachmentCollection);
		XslAttribute attribute = element.GetAttribute(HtmlAttribute.Style);
		if (attribute != null)
		{
			CssScanner scanner = new CssScanner(solution.ConverterLog, element.LogLocation, attribute.GetValue());
			CssStyle cssStyle = new CssStyle();
			cssStyle.Parse(scanner);
			Dictionary<string, string> declarations = cssStyle.Declarations;
			declarations.Remove("width");
			declarations.Remove("height");
			if (!declarations.TryGetValue("color", out var _))
			{
				declarations.Add("color", "black");
			}
			string text = cssStyle.StyleToString();
			if (!cssStyle.Border.Initialized)
			{
				text += "; border: #dcdcdc 1px solid;";
			}
			sharePointFileAttachmentCollection.Style = text;
		}
		else
		{
			sharePointFileAttachmentCollection.Style = null;
		}
		XslAttribute attribute2 = element.GetAttribute(HtmlAttribute.Accesskey);
		if (attribute2 != null)
		{
			sharePointFileAttachmentCollection.AccessKey = attribute2.GetValue();
		}
		return sharePointFileAttachmentCollection;
	}

	private static string ParseBinding(XslForEach forEach)
	{
		if (forEach != null && forEach.SelectXPath != null)
		{
			return forEach.SelectXPath;
		}
		return null;
	}

	protected override ContainerControl CreateContainerControl(Solution solution, XslElement element)
	{
		return new SharePointFileAttachmentContainer(solution, element);
	}

	protected override void RenderClientSnippetCollectionContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(AccessKey);
		writer.WriteValue(Style);
		writer.WriteEndArray();
	}

	protected override void RenderClientViewDataCollectionContent(XPathNavigator context, IRenderContext renderContext, ScriptWriter writer)
	{
		writer.WriteStartArray();
		bool value = false;
		Document document = renderContext as Document;
		IListItemDataProvider listItemDataProvider = null;
		if (document != null && document.Solution != null && document.Solution.DataAdapters != null)
		{
			listItemDataProvider = document.Solution.DataAdapters.MainQueryAdapter as IListItemDataProvider;
		}
		if (listItemDataProvider != null)
		{
			SPContext currentListItemContext = listItemDataProvider.GetCurrentListItemContext(document);
			SPList val = ((currentListItemContext != null) ? currentListItemContext.List : null);
			SPListItem listItem = ((currentListItemContext != null) ? currentListItemContext.ListItem : null);
			if (val != null)
			{
				value = !val.EnableAttachments || !DoesUserHavePermission(listItem, val) || val.ParentWeb.CurrentUser == null;
			}
		}
		writer.WriteValue(value);
		writer.WriteEndArray();
	}

	private static bool DoesUserHavePermission(SPListItem listItem, SPList list)
	{
		if (listItem == null || list == null)
		{
			return true;
		}
		bool flag = true;
		if (((SPItem)listItem).ID <= 0)
		{
			return list.DoesUserHavePermissions((SPBasePermissions)4, true);
		}
		return ((SPSecurableObject)listItem).DoesUserHavePermissions((SPBasePermissions)4);
	}

	internal override bool IsImmutable()
	{
		return false;
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "SharePointFileAttachmentCollection_Template";
			break;
		case TemplateType.Print:
			variableName = "SharePointFileAttachmentCollectionPrint_Template";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		if (templateType == TemplateType.Editing)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "text-decoration:none; display:inline-block; cursor:default;");
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Class, 2);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Id, 1);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.OriginalId, 104);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Title, 6);
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Accesskey, 11);
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			htmlTemplateWriter.WriteStartElement(HtmlElement.Table);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Role, "button");
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Style, 12);
			htmlTemplateWriter.WriteStartElement(HtmlElement.TR);
			htmlTemplateWriter.WriteStartElement(HtmlElement.TD);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "padding-top:5px;padding-bottom:5px;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "display:block;vertical-align:middle;width:7px;height:10px;overflow:hidden;margin-left:4px;margin-right:5px;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "position:relative;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "left:-76px;top:-10px;clip:rect(10px 83px 20px 76px); position:absolute;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Alt, string.Empty);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
			htmlTemplateWriter.WriteSpecialAttributeValue(105);
			htmlTemplateWriter.WriteAttributeValue(UrlManager.GetFilePath(ServerFile.FileAttachmentA, includeLayouts: false));
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "border-style:none;");
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteStartElement(HtmlElement.TD);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "padding-top:5px;padding-bottom:5px;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "padding-right:12px;");
			htmlTemplateWriter.WriteSpecialElementValue(10);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
		}
		htmlTemplateWriter.WriteStartElement(HtmlElement.UL);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "list-style:none;padding:0px;margin:0px;");
		htmlTemplateWriter.WriteControlPlaceHolder(5);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		bool flag = true;
		CollectionControl.VerifyCollectionControlXslAttributes(element, solution);
		writer.WriteStartElement("span", element.LogLocation);
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		CollectionControl.CheckIfTopLevelSectionQuirks(browser, solution, aspxInfoPathControl);
		XslForEach forEachFromXslElement = GetForEachFromXslElement(element);
		if (forEachFromXslElement != null)
		{
			string text = ParseBinding(forEachFromXslElement);
			if (text != null)
			{
				if (browser.Type == BrowserType.None)
				{
					ParsedXPath parsedXPath = solution.XPathManager.CreateXPath(text, element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, element.LogLocation);
					control.SnippetElement.SetBindingXPath(parsedXPath, element.LogLocation);
					List<AstNode> xPathSteps = parsedXPath.GetXPathSteps();
					if (control is SharePointFileAttachmentCollection sharePointFileAttachmentCollection)
					{
						if (xPathSteps.Count > 1)
						{
							sharePointFileAttachmentCollection.ParentXPath = ParsedXPath.ReconstructParsedXPath(xPathSteps[1], parsedXPath.NamespaceManager);
							solution.XPathManager.RegisterXPath(sharePointFileAttachmentCollection.ParentXPath);
						}
						else
						{
							sharePointFileAttachmentCollection.ParentXPath = solution.XPathManager.CreateXPath(XPathManager.StaticXPath.Self);
						}
						sharePointFileAttachmentCollection.Prefix = ((Axis)xPathSteps[0]).Prefix;
						sharePointFileAttachmentCollection.LocalName = ((Axis)xPathSteps[0]).Name;
					}
				}
				writer.WriteInfoPathStartControl("ItemTemplate", element.LogLocation);
				HookupContainerControlQuirks((AspxInfoPathControl)writer.CurrentControl, browser, (CollectionControl)control, solution, element);
				if (forEachFromXslElement.ChildInstructions.Count > 0 && forEachFromXslElement.ChildInstructions[0] is XslElement xslElement && xslElement.Name.Name == "div")
				{
					visitor.VisitElement(xslElement);
					flag = false;
				}
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(1831876659u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Invalid XSL format for SharePointFileAttachment control.");
			base.Solution.ConverterLog.Add(ConverterLogId.ConverterXslParseInvalidXslFormat, ConverterLogLocation.Create(element));
		}
		writer.WriteInfoPathEndControl();
		writer.WriteInfoPathEndControl();
		writer.WriteEndElement();
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "SharePointFileAttachmentCollection_Template";
			break;
		case TemplateType.Print:
			variableName = "SharePointFileAttachmentCollectionPrint_Template";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		if (templateType == TemplateType.Editing)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "text-decoration:none; display:inline-block; cursor:default;");
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Class, 2);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Id, 1);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.OriginalId, 104);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Title, 6);
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Accesskey, 11);
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			htmlTemplateWriter.WriteStartElement(HtmlElement.Table);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Role, "button");
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Style, 12);
			htmlTemplateWriter.WriteStartElement(HtmlElement.TR);
			htmlTemplateWriter.WriteStartElement(HtmlElement.TD);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "padding-top:5px;padding-bottom:5px;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "display:block;vertical-align:middle;width:7px;height:10px;overflow:hidden;margin-left:4px;margin-right:5px;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "position:absolute;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "left:-76px;top:-10px;clip:rect(10px 83px 20px 76px); position:absolute;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Alt, string.Empty);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
			htmlTemplateWriter.WriteSpecialAttributeValue(105);
			htmlTemplateWriter.WriteAttributeValue(UrlManager.GetFilePath(ServerFile.FileAttachmentA, includeLayouts: false));
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "border-style:none;");
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteStartElement(HtmlElement.TD);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "padding-top:5px;padding-bottom:5px;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "padding-right:12px;");
			htmlTemplateWriter.WriteSpecialElementValue(10);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
		}
		htmlTemplateWriter.WriteStartElement(HtmlElement.UL);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "list-style:none;padding:0px;margin:0px;");
		htmlTemplateWriter.WriteControlPlaceHolder(5);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		bool flag = true;
		CollectionControl.VerifyCollectionControlXslAttributes(element, solution);
		writer.WriteStartElement("span", element.LogLocation);
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		XslForEach forEachFromXslElement = GetForEachFromXslElement(element);
		if (forEachFromXslElement != null)
		{
			string text = ParseBinding(forEachFromXslElement);
			if (text != null)
			{
				writer.WriteInfoPathStartControl("ItemTemplate", element.LogLocation);
				HookupContainerControlStandards((AspxInfoPathControl)writer.CurrentControl, browser, (CollectionControl)control);
				if (forEachFromXslElement.ChildInstructions.Count > 0 && forEachFromXslElement.ChildInstructions[0] is XslElement xslElement && xslElement.Name.Name == "div")
				{
					visitor.VisitElement(xslElement);
					flag = false;
				}
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(1831876663u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Invalid XSL format for SharePointFileAttachment control.");
			base.Solution.ConverterLog.Add(ConverterLogId.ConverterXslParseInvalidXslFormat, ConverterLogLocation.Create(element));
		}
		writer.WriteInfoPathEndControl();
		writer.WriteInfoPathEndControl();
		writer.WriteEndElement();
	}
}
