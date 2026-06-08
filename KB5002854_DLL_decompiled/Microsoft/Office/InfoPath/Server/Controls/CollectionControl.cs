using System;
using System.Collections.Generic;
using System.Web.UI.MobileControls;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls.Mobile;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal abstract class CollectionControl : BaseControl
{
	protected const string ItemTemplateAspxControlName = "ItemTemplate";

	internal static ControlManifest CollectionControlManifest = ControlManifest.GetControlManifest("CollectionControl");

	private ControlField<string> _templateName;

	private ControlField<string> _title;

	private ControlField<string> _ctrlId;

	private ControlField<ContainerControl> _containerControl;

	private ControlField<int> _rowCounter;

	internal override ControlManifest ControlManifest => CollectionControlManifest;

	private string TemplateName => _templateName.Get();

	private string Title
	{
		get
		{
			return _title.Get();
		}
		set
		{
			_title.Set(value);
		}
	}

	internal string CtrlId
	{
		get
		{
			return _ctrlId.Get();
		}
		private set
		{
			_ctrlId.Set(value);
		}
	}

	internal ContainerControl ContainerControl
	{
		get
		{
			return _containerControl.Get();
		}
		set
		{
			_containerControl.Set(value);
		}
	}

	internal int CurrentRowCount
	{
		get
		{
			return _rowCounter.Get();
		}
		set
		{
			_rowCounter.Set(value);
		}
	}

	internal CollectionControl(Solution solution, XslElement element, string templateName)
		: base(solution, element)
	{
		_templateName = new ControlField<string>();
		_title = new ControlField<string>();
		_ctrlId = new ControlField<string>();
		_containerControl = new ControlField<ContainerControl>();
		_rowCounter = new ControlField<int>();
		_rowCounter.DisableUpdatesControl();
		_templateName.Initialize(templateName);
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.WriteStringOrNull(_templateName.Serialize());
		writer.WriteStringOrNull(_title.Serialize());
		writer.WriteStringOrNull(_ctrlId.Serialize());
		writer.Write(ContainerControl.ControlManifest.ControlName);
		_containerControl.Serialize().Serialize(writer);
	}

	public override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		_templateName.Deserialize(reader.ReadStringOrNull());
		_title.Deserialize(reader.ReadStringOrNull());
		_ctrlId.Deserialize(reader.ReadStringOrNull());
		string typeName = reader.ReadString();
		_containerControl.Deserialize(ControlsManifest.CreateControlByName(base.Solution, typeName) as ContainerControl);
		ContainerControl.Deserialize(reader, view);
	}

	protected virtual void RenderClientSnippetCollectionContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteLiteralValue(ScriptWriter.Literal.Null);
	}

	protected override void RenderClientSnippetDataInformationContent(ScriptWriter writer)
	{
		writer.WriteStartArray();
		writer.WriteEndArray();
	}

	protected override void RenderClientViewDataContent(XPathNavigator context, IRenderContext renderContext, ScriptWriter writer, bool renderData)
	{
		bool flag = true;
		List<int> list = new List<int>();
		bool flag2 = !(context is IInfoPathNodeMetadata);
		writer.WriteStartArray();
		writer.WriteStartArray();
		XPathNodeIterator boundXmlNodesIterator = GetBoundXmlNodesIterator(context, renderContext);
		if (boundXmlNodesIterator != null)
		{
			if (this is HiddenCollection)
			{
				ParsedXPath parsedXPath = base.SnippetElement.ItemBindingXPath;
				if (parsedXPath == null)
				{
					parsedXPath = base.SnippetElement.BindingXPath;
				}
				if (parsedXPath != null)
				{
					string domName = parsedXPath.DomName;
					if (!string.IsNullOrEmpty(domName) && renderContext.DataAdapters.ContainsKey(domName))
					{
						renderData &= renderContext.DataAdapters[domName].DataChangedThisPostback;
					}
				}
			}
			CurrentRowCount = 0;
			while (boundXmlNodesIterator.MoveNext())
			{
				if (flag)
				{
					flag = flag && InfoPathNodeMetadata.GetIsSigned(boundXmlNodesIterator.Current);
				}
				if (!flag2 && base.SnippetElement.Type == SnippetEntryType.Repeating)
				{
					list.Add(renderContext.GetStableId(boundXmlNodesIterator.Current));
				}
				else
				{
					list.Add(list.Count + 1);
				}
				if (renderData || renderContext.IsPostBack)
				{
					ContainerControl.RenderClientViewData(boundXmlNodesIterator.Current, renderContext, writer);
				}
				CurrentRowCount++;
			}
			CurrentRowCount = 0;
		}
		writer.WriteEndArray();
		RenderIsSigned(context, flag, writer);
		RenderClientViewDataCollectionContent(context, renderContext, writer);
		writer.WriteStartArray();
		if (renderData)
		{
			foreach (int item in list)
			{
				writer.WriteValue(item);
			}
		}
		writer.WriteEndArray();
		RenderDisabledDueToMissingBoundXmlNode(writer, context);
		writer.WriteEndArray();
	}

	protected XPathNodeIterator GetBoundXmlNodesIterator(XPathNavigator context, IRenderContext renderContext)
	{
		XPathNodeIterator result = null;
		if (this is View)
		{
			if (renderContext.CurrentSessionTerminated)
			{
				result = null;
			}
			else if (base.SnippetElement.BindingXPath != null)
			{
				result = context.Select(base.SnippetElement.BindingXPath.ExpressionClone);
			}
		}
		else if (base.SnippetElement.Type == SnippetEntryType.VirtualCollection)
		{
			result = context.Select(".");
		}
		else if (base.SnippetElement.ItemBindingXPath != null)
		{
			result = context.Select(base.SnippetElement.ItemBindingXPath.ExpressionClone);
		}
		return result;
	}

	protected virtual void RenderIsSigned(XPathNavigator context, bool allNodesSigned, ScriptWriter writer)
	{
		bool flag = false;
		XPathNavigator xPathNavigator = null;
		if (base.SnippetElement != null && base.SnippetElement.ItemBindingXPath != null)
		{
			xPathNavigator = context.SelectSingleNode(base.SnippetElement.ItemBindingXPath.ExpressionClone);
		}
		flag = ((xPathNavigator == null) ? InfoPathNodeMetadata.GetIsSigned(context) : InfoPathNodeMetadata.GetIsSigned(xPathNavigator));
		writer.WriteValue(flag && allNodesSigned);
	}

	protected virtual void RenderClientViewDataCollectionContent(XPathNavigator context, IRenderContext renderContext, ScriptWriter writer)
	{
		writer.WriteValue(0);
	}

	protected virtual void RenderDisabledDueToMissingBoundXmlNode(ScriptWriter writer, XPathNavigator context)
	{
		writer.WriteValue(value: false);
	}

	protected override bool RenderMobileClientViewDataContent(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl mobileControl, int appliedConditionalFormatting)
	{
		if (sender.CollectionDepth >= 1)
		{
			return false;
		}
		string text = BaseControl.BuildMobileControlId(currentViewPosition, base.SnippetElement.Id);
		if (!BaseControl.IsMobileControlRendered(viewPosition, text))
		{
			return false;
		}
		XPathNodeIterator xPathNodeIterator = null;
		if (base.SnippetElement.ItemBindingXPath != null)
		{
			xPathNodeIterator = context.Select(base.SnippetElement.ItemBindingXPath.ExpressionClone);
		}
		if (xPathNodeIterator == null)
		{
			return false;
		}
		XPathNodeIterator xPathNodeIterator2 = xPathNodeIterator.Clone();
		int num = 1;
		int num2 = -1;
		while (xPathNodeIterator2.MoveNext())
		{
			num = renderContext.GetStableId(xPathNodeIterator2.Current);
			SnippetElement snippetElement = base.SnippetElement.ChildSnippetElements[0];
			string value = BaseControl.BuildMobileControlId(text, snippetElement.Id, num);
			if (viewPosition.StartsWith(value, StringComparison.Ordinal))
			{
				num2 = num;
				break;
			}
		}
		Table table = new Table();
		table.BreakAfter = true;
		mobileControl.Controls.Add(table);
		int num3 = 1;
		sender.CollectionDepth++;
		while (xPathNodeIterator.MoveNext())
		{
			MobileViewGenerationVisitor.ContextFrame contextFrame = new MobileViewGenerationVisitor.ContextFrame(xPathNodeIterator.Current, (num2 != -1) ? mobileControl : table, text, renderContext.GetStableId(xPathNodeIterator.Current), num2 == -1);
			contextFrame.ItemPositionInCollection = num3;
			using (new MobileViewGenerationVisitor.Context(sender, contextFrame))
			{
				foreach (AspxControl childControl in aspxControl.ChildControls)
				{
					sender.VisitControl(childControl);
				}
			}
			num3++;
		}
		sender.CollectionDepth--;
		if (num2 == -1 && base.SnippetElement.Type == SnippetEntryType.Repeating)
		{
			string text2 = string.Empty;
			if (base.SnippetElement.XmlToEdit.Length > 0)
			{
				foreach (StructuralEditingContextMenu structuralEditingContextMenu in base.SnippetElement.XmlToEdit[0].StructuralEditingContextMenus)
				{
					if (structuralEditingContextMenu.ButtonAction == StructuralEditingContextMenu.Action.xCollectionInsert)
					{
						text2 = structuralEditingContextMenu.Caption;
						break;
					}
					if (structuralEditingContextMenu.ButtonAction == StructuralEditingContextMenu.Action.xCollectionInsertAfter || structuralEditingContextMenu.ButtonAction == StructuralEditingContextMenu.Action.xCollectionInsertBefore)
					{
						text2 = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AddItemButtonText);
					}
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				TableRow tableRow = new TableRow();
				table.Controls.Add(tableRow);
				TableColumn tableColumn = new TableColumn();
				tableRow.Controls.Add(tableColumn);
				tableColumn.HtmlStyle.EnsureStyle("colsp an", "2");
				Command command = new Command();
				command.Text = text2;
				command.ID = "Add_Item_" + text;
				command.Click += hostingForm.OnAddItem;
				tableColumn.Controls.Add(command);
			}
		}
		return false;
	}

	internal override bool ContainsErrors(XPathNavigator context, IRenderContext renderContext)
	{
		XPathNodeIterator xPathNodeIterator = null;
		if (!(this is View) && base.SnippetElement.ItemBindingXPath != null)
		{
			xPathNodeIterator = context.Select(base.SnippetElement.ItemBindingXPath.ExpressionClone);
		}
		if (xPathNodeIterator != null)
		{
			while (xPathNodeIterator.MoveNext())
			{
				if (ContainerControl.ContainsErrors(xPathNodeIterator.Current, renderContext))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal virtual bool GetIsWrappingHtmlElementBlock()
	{
		return true;
	}

	internal static void VerifyCollectionControlXslAttributes(XslElement element, Solution solution)
	{
		XslAttribute attribute = element.GetAttribute("linkedToMaster", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlMasterDetail, ConverterLogLocation.Create(element));
		}
	}

	protected static void ParseCollectionControlAttributes(XslElement element, CollectionControl control)
	{
		XslAttribute attribute = element.GetAttribute(HtmlAttribute.Title);
		if (attribute == null)
		{
			control.Title = null;
		}
		else
		{
			control.Title = attribute.GetValue();
		}
		XslAttribute attribute2 = element.GetAttribute("CtrlId", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute2 == null)
		{
			control.CtrlId = null;
		}
		else
		{
			control.CtrlId = attribute2.GetValue();
		}
	}

	protected virtual ContainerControl CreateContainerControl(Solution solution, XslElement element)
	{
		return new ContainerControl(solution, element);
	}

	internal virtual bool DescendantAlignBasedOnDirection()
	{
		return false;
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		if (scriptRepository.ContainsKnownVariable(TemplateName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(TemplateName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		if (string.Compare(ControlManifest.XctName, "RepeatingSection", StringComparison.OrdinalIgnoreCase) == 0)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.UL);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "list-style:none;margin:0px;padding:0px;");
		}
		else if (GetIsWrappingHtmlElementBlock())
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
		}
		else
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		}
		HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Align, 7);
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

	internal static void CheckIfTopLevelSectionQuirks(Browser browser, Solution solution, AspxInfoPathControl control)
	{
		if (browser.Type == BrowserType.None)
		{
			AspxInfoPathControl aspxInfoPathControl = ConverterUtils.FindParentInfoPathControl(control);
			if (aspxInfoPathControl.Control is ViewContainer && (control.Control.ControlManifest.SnippetEntryType != SnippetEntryType.SingleCollection || control.Control.SnippetElement.XmlToEdit.Length > 0))
			{
				solution.PostViewConversionSqm.IncrementTopLevelSection();
			}
		}
	}

	internal void HookupContainerControlQuirks(AspxInfoPathControl itemTemplateControl, Browser browser, CollectionControl collectionControl, Solution solution, XslElement element)
	{
		if (browser.Type == BrowserType.None)
		{
			collectionControl.ContainerControl = CreateContainerControl(solution, element);
			if (collectionControl.SnippetElement.BindingXPath != null || collectionControl.SnippetElement.ItemBindingXPath != null)
			{
				collectionControl.ContainerControl.SnippetElement.SetUnsafeBindingXPath(solution.XPathManager.CreateXPath(XPathManager.StaticXPath.Self));
			}
			collectionControl.SnippetElement.CopyRoundtripModelToContainer(collectionControl.ContainerControl.SnippetElement);
		}
		itemTemplateControl.RegisterControl(browser, collectionControl.ContainerControl);
		if (string.IsNullOrEmpty(itemTemplateControl.LogLocation.ControlId))
		{
			itemTemplateControl.LogLocation.ControlId = CtrlId;
		}
	}

	protected override void RenderClientSnippetContentQuirks(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		RenderClientSnippetContentHelperQuirks(writer, renderContext);
		writer.WriteEndArray();
	}

	internal void RenderClientSnippetContentHelperQuirks(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		if (base.SnippetElement.XmlToEdit.Length == 1)
		{
			List<Fragment> fragments = base.SnippetElement.XmlToEdit[0].Fragments;
			if (fragments.Count > 0)
			{
				XPathNavigator innerFragmentXmlNode = fragments[0].InnerFragmentXmlNode;
				if (fragments.Count > 1)
				{
					base.Solution.ConverterLog.Add(ConverterLogId.ConverterOneFragmentSupportedFatal, ConverterLogLocation.Create(this));
				}
				ContainerControl.RenderClientViewData(innerFragmentXmlNode, renderContext, writer);
			}
		}
		if (base.SnippetElement.XmlToEdit.Length == 1 && base.SnippetElement.XmlToEdit[0].Component == XmlToEdit.ComponentType.TextList)
		{
			XmlDocument xmlDocument = new XmlDocument(base.SnippetElement.XmlToEdit[0].ItemXPath.NamespaceManager.NameTable);
			List<AstNode> xPathSteps = ParsedXPath.GetXPathSteps(base.SnippetElement.XmlToEdit[0].ItemXPath.ParseTree, includeFilters: false);
			XmlElement xmlElement = xmlDocument.CreateElement(((Axis)xPathSteps[0]).Prefix, ((Axis)xPathSteps[0]).Name, base.SnippetElement.XmlToEdit[0].ItemXPath.NamespaceManager.LookupNamespace(((Axis)xPathSteps[0]).Prefix));
			XPathNavigator context = xmlElement.CreateNavigator();
			ContainerControl.RenderClientViewData(context, renderContext, writer);
		}
		writer.WriteEndArray();
		writer.WriteVariableReference(ContainerControl.GetHtmlTemplateVariable(renderContext.Browser.Type));
		writer.WriteStartArray();
		if (base.SnippetElement.XmlToEdit.Length == 1 && (base.SnippetElement.XmlToEdit[0].Component != XmlToEdit.ComponentType.TextList || (ContainerControl.SnippetElement.SchemaType != null && ContainerControl.SnippetElement.SchemaType.MaxOccurs > 1m)))
		{
			writer.WriteValue(base.SnippetElement.XmlToEdit[0].Name);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteEndArray();
		ContainerControl.RenderClientSnippetQuirks(writer, renderContext);
		RenderClientSnippetCollectionContent(writer, renderContext);
		writer.WriteValue(Title);
		AspxControl parent = GetAspxControl(renderContext.Browser.Type).Parent;
		if (parent != null)
		{
			writer.WriteValue(parent.GetStyleProperty("text-align"));
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		EffectiveXmlSchemaStructure.Cardinality cardinality = ((GetType() == typeof(Section)) ? ((!(ContainerControl.GetType() == typeof(OptionalContainer))) ? EffectiveXmlSchemaStructure.CardinalityOfOne : EffectiveXmlSchemaStructure.CardinalityOfZeroOne) : ((base.SnippetElement.XmlToEdit.Length == 1 && base.SnippetElement.XmlToEdit[0].Component == XmlToEdit.ComponentType.TextList) ? new EffectiveXmlSchemaStructure.Cardinality(EffectiveXmlSchemaStructure.OccurrenceCount.CreateNumericCount(0), EffectiveXmlSchemaStructure.OccurrenceCount.CreateUnboundedCount()) : ((!(this is ChoiceSection)) ? EffectiveXmlSchemaStructure.CalculateCardinality(base.Solution, base.SnippetElement, ContainerControl.SnippetElement) : EffectiveXmlSchemaStructure.CardinalityOfZeroOne)));
		cardinality.MinOccurs.WriteClientSideValue(writer);
		cardinality.MaxOccurs.WriteClientSideValue(writer);
	}

	internal override void FixUp100PercentageWidthQuirks(Browser browser, AspxInfoPathControl control, CssStyleSheet cssStyleSheet)
	{
		if (base.Has100PercentWidth)
		{
			CssBoxModelUtils.Remove100PercentWidth(cssStyleSheet, control, control.CssClasses);
			control.CssClasses.SetStyle(CssClassType.Normal, "display", "block", base.Solution);
		}
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		if (scriptRepository.ContainsKnownVariable(TemplateName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(TemplateName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		if (string.Compare(ControlManifest.XctName, "RepeatingSection", StringComparison.OrdinalIgnoreCase) == 0)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.UL);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "list-style:none;margin:0px;padding:0px;");
		}
		else if (GetIsWrappingHtmlElementBlock())
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
		}
		else
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		}
		HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Align, 7);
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

	internal void HookupContainerControlStandards(AspxInfoPathControl itemTemplateControl, Browser browser, CollectionControl collectionControl)
	{
		itemTemplateControl.RegisterControl(browser, collectionControl.ContainerControl);
		if (string.IsNullOrEmpty(itemTemplateControl.LogLocation.ControlId))
		{
			itemTemplateControl.LogLocation.ControlId = CtrlId;
		}
	}

	protected override void RenderClientSnippetContentStandards(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		RenderClientSnippetContentHelperStandards(writer, renderContext);
		writer.WriteEndArray();
	}

	internal void RenderClientSnippetContentHelperStandards(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		if (base.SnippetElement.XmlToEdit.Length == 1)
		{
			List<Fragment> fragments = base.SnippetElement.XmlToEdit[0].Fragments;
			if (fragments.Count > 0)
			{
				XPathNavigator innerFragmentXmlNode = fragments[0].InnerFragmentXmlNode;
				if (fragments.Count > 1)
				{
					base.Solution.ConverterLog.Add(ConverterLogId.ConverterOneFragmentSupportedFatal, ConverterLogLocation.Create(this));
				}
				ContainerControl.RenderClientViewData(innerFragmentXmlNode, renderContext, writer);
			}
		}
		if (base.SnippetElement.XmlToEdit.Length == 1 && base.SnippetElement.XmlToEdit[0].Component == XmlToEdit.ComponentType.TextList)
		{
			XmlDocument xmlDocument = new XmlDocument(base.SnippetElement.XmlToEdit[0].ItemXPath.NamespaceManager.NameTable);
			List<AstNode> xPathSteps = ParsedXPath.GetXPathSteps(base.SnippetElement.XmlToEdit[0].ItemXPath.ParseTree, includeFilters: false);
			XmlElement xmlElement = xmlDocument.CreateElement(((Axis)xPathSteps[0]).Prefix, ((Axis)xPathSteps[0]).Name, base.SnippetElement.XmlToEdit[0].ItemXPath.NamespaceManager.LookupNamespace(((Axis)xPathSteps[0]).Prefix));
			XPathNavigator context = xmlElement.CreateNavigator();
			ContainerControl.RenderClientViewData(context, renderContext, writer);
		}
		writer.WriteEndArray();
		writer.WriteVariableReference(ContainerControl.GetHtmlTemplateVariable(renderContext.Browser.Type));
		writer.WriteStartArray();
		if (base.SnippetElement.XmlToEdit.Length == 1 && (base.SnippetElement.XmlToEdit[0].Component != XmlToEdit.ComponentType.TextList || (ContainerControl.SnippetElement.SchemaType != null && ContainerControl.SnippetElement.SchemaType.MaxOccurs > 1m)))
		{
			writer.WriteValue(base.SnippetElement.XmlToEdit[0].Name);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteEndArray();
		ContainerControl.RenderClientSnippetStandards(writer, renderContext);
		RenderClientSnippetCollectionContent(writer, renderContext);
		writer.WriteValue(Title);
		AspxControl parent = GetAspxControl(renderContext.Browser.Type).Parent;
		if (parent != null)
		{
			writer.WriteValue(parent.GetStyleProperty("text-align"));
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		EffectiveXmlSchemaStructure.Cardinality cardinality = ((GetType() == typeof(Section)) ? ((!(ContainerControl.GetType() == typeof(OptionalContainer))) ? EffectiveXmlSchemaStructure.CardinalityOfOne : EffectiveXmlSchemaStructure.CardinalityOfZeroOne) : ((base.SnippetElement.XmlToEdit.Length == 1 && base.SnippetElement.XmlToEdit[0].Component == XmlToEdit.ComponentType.TextList) ? new EffectiveXmlSchemaStructure.Cardinality(EffectiveXmlSchemaStructure.OccurrenceCount.CreateNumericCount(0), EffectiveXmlSchemaStructure.OccurrenceCount.CreateUnboundedCount()) : ((!(this is ChoiceSection)) ? EffectiveXmlSchemaStructure.CalculateCardinality(base.Solution, base.SnippetElement, ContainerControl.SnippetElement) : EffectiveXmlSchemaStructure.CardinalityOfZeroOne)));
		cardinality.MinOccurs.WriteClientSideValue(writer);
		cardinality.MaxOccurs.WriteClientSideValue(writer);
	}

	internal override void FixUp100PercentageWidthStandards(AspxInfoPathControl control, CssStyleSheet cssStyleSheet)
	{
		if (base.Has100PercentWidth)
		{
			CssBoxModelUtils.Remove100PercentWidth(cssStyleSheet, control, control.CssClasses);
			control.CssClasses.SetStyle(CssClassType.Normal, "display", "block", base.Solution);
		}
	}
}
