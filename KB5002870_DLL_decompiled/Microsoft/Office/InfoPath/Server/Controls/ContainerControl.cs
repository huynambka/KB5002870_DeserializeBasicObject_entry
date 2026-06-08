using System.Drawing;
using System.Globalization;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls.Mobile;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class ContainerControl : BaseControl
{
	protected const string TemplateNameDefault = "Container_Template";

	private const string PrintTemplateNameDefault = "Container_PrintTemplate";

	private const string WidgetIndexXslAttribute = "widgetIndex";

	internal static ControlManifest ContainerControlManifest = ControlManifest.GetControlManifest("ContainerControl");

	protected BrowserSpecificField<string> _htmlTemplateVariable;

	private ControlField<bool> _widgetTabIndexFound;

	private ControlField<int> _widgetTabIndex;

	private ControlField<int> _paddingLeft;

	private ControlField<int> _paddingTop;

	private ControlField<bool> _isInnerNode;

	private ControlField<string> _templateName;

	private ControlField<string> _printTemplateName;

	internal override ControlManifest ControlManifest => ContainerControlManifest;

	internal int PaddingLeft
	{
		get
		{
			return _paddingLeft.Get();
		}
		set
		{
			_paddingLeft.Set(value);
		}
	}

	internal int PaddingTop
	{
		get
		{
			return _paddingTop.Get();
		}
		set
		{
			_paddingTop.Set(value);
		}
	}

	private bool IsInnerNode
	{
		get
		{
			return _isInnerNode.Get();
		}
		set
		{
			_isInnerNode.Set(value);
		}
	}

	private string TemplateName => _templateName.Get();

	private string PrintTemplateName => _printTemplateName.Get();

	internal override bool CanBeMarkedForPostback => base.SnippetElement.Parent.BaseControl.CanBeMarkedForPostback;

	internal virtual JavaScriptMenuGenerator.RenderStyle RenderStyle => JavaScriptMenuGenerator.RenderStyle.Repeating;

	internal virtual bool HasMenuItems
	{
		get
		{
			SnippetElement parent = base.SnippetElement.Parent;
			if (parent.XmlToEdit != null && parent.XmlToEdit.Length > 0 && parent.XmlToEdit[0].StructuralEditingContextMenus != null)
			{
				return parent.XmlToEdit[0].StructuralEditingContextMenus.Count > 0;
			}
			return false;
		}
	}

	internal int WidgetTabIndex
	{
		get
		{
			if (!_widgetTabIndexFound.Get())
			{
				InitializeWidgetTabIndexFromSnippet();
			}
			return _widgetTabIndex.Get();
		}
	}

	internal virtual bool UseTitleInWrappingElements => true;

	internal string GetHtmlTemplateVariable(BrowserType browserType)
	{
		return _htmlTemplateVariable.Get(browserType);
	}

	protected void SetHtmlTemplateVariable(string value, BrowserType browserType)
	{
		_htmlTemplateVariable.Set(value, browserType);
	}

	internal ContainerControl(Solution solution, XslElement element)
		: this(solution, element, "Container_Template", "Container_PrintTemplate")
	{
	}

	internal ContainerControl(Solution solution, XslElement element, string templateName, string printTemplateName)
		: base(solution, element)
	{
		_htmlTemplateVariable = new BrowserSpecificField<string>();
		_widgetTabIndexFound = new ControlField<bool>();
		_widgetTabIndex = new ControlField<int>();
		_paddingLeft = new ControlField<int>();
		_paddingTop = new ControlField<int>();
		_isInnerNode = new ControlField<bool>();
		_templateName = new ControlField<string>();
		_printTemplateName = new ControlField<string>();
		_templateName.Initialize(templateName);
		_printTemplateName.Initialize(printTemplateName);
		base.TabIndex = -1;
		_widgetTabIndexFound.Initialize(value: false);
		InitializeWidgetTabIndexFromXsl(element);
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(_paddingLeft.Serialize());
		writer.Write(_paddingTop.Serialize());
		writer.Write(_isInnerNode.Serialize());
		writer.Write(_templateName.Serialize());
		writer.Write(_printTemplateName.Serialize());
		foreach (SnippetElement childSnippetElement in base.SnippetElement.ChildSnippetElements)
		{
			writer.Write(childSnippetElement.BaseControl.SerializationTypeName());
			childSnippetElement.BaseControl.Serialize(writer);
		}
		writer.Write(_formattingListIndex.Serialize());
		writer.Write(_formattingDictionaryIndex.Serialize());
	}

	public override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		_paddingLeft.Deserialize(reader.ReadInt32());
		_paddingTop.Deserialize(reader.ReadInt32());
		_isInnerNode.Deserialize(reader.ReadBoolean());
		_templateName.Deserialize(reader.ReadString());
		_printTemplateName.Deserialize(reader.ReadString());
		foreach (SnippetElement childSnippetElement in base.SnippetElement.ChildSnippetElements)
		{
			string typeName = reader.ReadString();
			childSnippetElement.BaseControl = ControlsManifest.CreateControlByName(base.Solution, typeName);
			childSnippetElement.BaseControl.Deserialize(reader, view);
		}
		_formattingListIndex.Deserialize(reader.ReadInt32());
		_formattingDictionaryIndex.Deserialize(reader.ReadInt32());
		if (base.FormattingListIndex < 0)
		{
			return;
		}
		base.ConditionalFormattings = view.ConditionalFormattings.ConditionalFormattingCollection[base.FormattingListIndex];
		foreach (ConditionalFormattingCollection conditionalFormatting in base.ConditionalFormattings)
		{
			conditionalFormatting.BaseControl = this;
		}
	}

	internal override void ProcessPostSnippetInitializations()
	{
		SchemaNavigator schemaType = base.SnippetElement.SchemaType;
		if (schemaType != null)
		{
			IsInnerNode = schemaType.ParseEffectiveDatatype(expectStructuralTypes: true) == null;
		}
		else
		{
			IsInnerNode = true;
		}
	}

	protected override void RenderClientSnippetDataInformationContent(ScriptWriter writer)
	{
		if (base.EffectiveXmlSchemaDatatype != null)
		{
			base.EffectiveXmlSchemaDatatype.RenderAsClientSnippet(writer);
		}
		else
		{
			EffectiveXmlSchemaDatatype.RenderEmptyDatatypeAsClientSnippet(writer);
		}
	}

	protected override void RenderClientViewDataContent(XPathNavigator context, IRenderContext renderContext, ScriptWriter writer, bool renderData)
	{
		writer.WriteStartArray();
		writer.WriteValue(0);
		if (IsInnerNode)
		{
			writer.WriteStartArray();
			writer.WriteValue(string.Empty);
			writer.WriteValue(string.Empty);
			writer.WriteValue(string.Empty);
			writer.WriteValue(-1);
			writer.WriteEndArray();
		}
		else
		{
			ControlViewData controlViewData = GetControlViewData(context, renderContext);
			LeafControl.RenderDatum(writer, renderContext, controlViewData);
		}
		writer.WriteStartArray();
		foreach (SnippetElement childSnippetElement in base.SnippetElement.ChildSnippetElements)
		{
			RuntimeRoundTripModel runtimeRoundTripModel = RuntimeRoundTripModel.NotNeeded;
			if (ControlQualifiesForRunTimeRoundTripOptimization && childSnippetElement.RuntimeRoundTripModel == RuntimeRoundTripModel.MaybeNeeded)
			{
				runtimeRoundTripModel = BaseControl.CalculateRuntimeRoundTripModel(renderContext, childSnippetElement);
			}
			if (runtimeRoundTripModel != RuntimeRoundTripModel.Required)
			{
				childSnippetElement.BaseControl.RenderClientViewData(context, renderContext, writer);
			}
			else
			{
				childSnippetElement.BaseControl.RenderEmptyClientViewData(context, renderContext, writer);
			}
		}
		writer.WriteEndArray();
		bool isSigned = InfoPathNodeMetadata.GetIsSigned(context);
		writer.WriteValue(isSigned);
		RenderClientViewDataContainerContent(context, renderContext, writer);
		writer.WriteEndArray();
	}

	protected virtual void RenderClientViewDataContainerContent(XPathNavigator context, IRenderContext renderContext, ScriptWriter writer)
	{
	}

	protected override bool RenderMobileClientViewDataContent(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl contextControl, int appliedConditionalFormatting)
	{
		if (sender.RenderMininal)
		{
			return RenderMobileMinimal(sender, context, renderContext, currentViewPosition, hostingForm, contextControl);
		}
		return RenderMobileContainerControl(sender, context, viewPosition, currentViewPosition, aspxControl, hostingForm, contextControl);
	}

	private bool RenderMobileContainerControl(MobileViewGenerationVisitor sender, XPathNavigator context, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl contextControl)
	{
		string text = BaseControl.BuildMobileControlId(currentViewPosition, base.SnippetElement.Id, sender.ItemIndex);
		if (BaseControl.IsMobileControlVisible(viewPosition, text))
		{
			Command command = new Command();
			command.Text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OKAndBack);
			command.BreakAfter = false;
			command.ID = "Zoom_Item_" + text;
			command.Click += hostingForm.OnOK;
			contextControl.Controls.Add(command);
			string text2 = string.Empty;
			if (sender.ContextStack.Count > 0 && base.SnippetElement.Parent.BaseControl.SnippetElement.XmlToEdit.Length > 0)
			{
				foreach (StructuralEditingContextMenu structuralEditingContextMenu in base.SnippetElement.Parent.BaseControl.SnippetElement.XmlToEdit[0].StructuralEditingContextMenus)
				{
					if (structuralEditingContextMenu.ButtonAction == StructuralEditingContextMenu.Action.xCollectionRemove)
					{
						text2 = structuralEditingContextMenu.Caption;
						break;
					}
					if (structuralEditingContextMenu.ButtonAction == StructuralEditingContextMenu.Action.xCollectionRemoveAll)
					{
						text2 = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DeleteButtonText);
					}
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				Command command2 = new Command();
				command2.Text = text2;
				command2.BreakAfter = true;
				command2.ID = "Delete_Item_" + text;
				command2.Click += hostingForm.OnDeleteItem;
				contextControl.Controls.Add(command2);
			}
			HorizontalLine horizontalLine = new HorizontalLine();
			horizontalLine.BreakAfter = false;
			contextControl.Controls.Add(horizontalLine);
			MobileViewGenerationVisitor.ContextFrame contextFrame = new MobileViewGenerationVisitor.ContextFrame(context, contextControl, text, 1, renderMininal: false);
			using (new MobileViewGenerationVisitor.Context(sender, contextFrame))
			{
				foreach (AspxControl childControl in aspxControl.ChildControls)
				{
					sender.VisitControl(childControl);
				}
			}
			string text3 = null;
			if (hostingForm.Document != null)
			{
				Microsoft.Office.InfoPath.Server.SolutionLifetime.Toolbar toolbar = hostingForm.Document.Solution.Toolbar;
				if (toolbar.Defined)
				{
					foreach (ToolbarButton button in toolbar.Buttons)
					{
						if (button.Action == ToolbarButtonAction.refresh)
						{
							text3 = button.Caption;
							if (string.IsNullOrEmpty(text3))
							{
								text3 = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.UpdateButtonText);
							}
							break;
						}
					}
				}
			}
			if (!string.IsNullOrEmpty(text3))
			{
				HorizontalLine horizontalLine2 = new HorizontalLine();
				horizontalLine2.BreakAfter = false;
				contextControl.Controls.Add(horizontalLine2);
				Command command3 = new Command();
				command3.Text = text3;
				command3.ID = "Update";
				command3.BreakAfter = false;
				command3.Click += hostingForm.OnUpdate;
				contextControl.Controls.Add(command3);
			}
		}
		else if (BaseControl.IsMobileControlRendered(viewPosition, text))
		{
			MobileViewGenerationVisitor.ContextFrame contextFrame2 = new MobileViewGenerationVisitor.ContextFrame(context, contextControl, text, 1, renderMininal: false);
			using (new MobileViewGenerationVisitor.Context(sender, contextFrame2))
			{
				foreach (SnippetElement childSnippetElement in base.SnippetElement.ChildSnippetElements)
				{
					sender.VisitControl(childSnippetElement.BaseControl.MobileInfoPathControl);
				}
			}
		}
		return false;
	}

	private bool RenderMobileMinimal(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string currentViewPosition, MobileXmlFormView hostingForm, MobileControl contextControl)
	{
		TableRow tableRow = new TableRow();
		contextControl.Controls.Add(tableRow);
		LeafControl leafControl = null;
		bool flag = false;
		foreach (SnippetElement childSnippetElement in base.SnippetElement.ChildSnippetElements)
		{
			if ((childSnippetElement.Type == SnippetEntryType.Single || childSnippetElement.Type == SnippetEntryType.Unbindable) && childSnippetElement.BaseControl is LeafControl leafControl2)
			{
				if (childSnippetElement.Type == SnippetEntryType.Single && !flag)
				{
					flag = leafControl2.IsThereValidationError(context, renderContext);
				}
				if (leafControl == null && (childSnippetElement.BaseControl is TextBox || childSnippetElement.BaseControl is ExpressionBoxControl))
				{
					leafControl = (LeafControl)childSnippetElement.BaseControl;
				}
				if (flag && leafControl != null)
				{
					break;
				}
			}
		}
		string text = string.Empty;
		if (leafControl != null)
		{
			text = leafControl.GetControlViewData(context, renderContext).FormattedValue;
		}
		string text2 = BaseControl.BuildMobileControlId(currentViewPosition, base.SnippetElement.Id, sender.ItemIndex);
		Command command = new Command();
		command.Text = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MobileSectionItemEditButtonText), new object[1] { sender.ItemPositionInCollection.ToString(CultureInfo.InvariantCulture) });
		command.ID = "Zoom_Item_" + text2;
		command.Click += hostingForm.OnSectionZoomIn;
		TableColumn tableColumn = new TableColumn();
		tableRow.Controls.Add(tableColumn);
		tableColumn.Controls.Add(command);
		TableColumn tableColumn2 = new TableColumn();
		tableColumn2.HtmlStyle.EnsureStyle("width", "100%");
		tableRow.Controls.Add(tableColumn2);
		if (flag)
		{
			Label label = new Label();
			label.Text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MobileTopLevelValidationErrorText);
			label.BreakAfter = true;
			label.ForeColor = System.Drawing.Color.Red;
			tableColumn2.Controls.Add(label);
		}
		if (!string.IsNullOrEmpty(text))
		{
			Label label2 = new Label();
			label2.Text = text;
			tableColumn2.Controls.Add(label2);
		}
		return false;
	}

	internal override bool ContainsErrors(XPathNavigator context, IRenderContext renderContext)
	{
		foreach (SnippetElement childSnippetElement in base.SnippetElement.ChildSnippetElements)
		{
			if (childSnippetElement.BaseControl.ContainsErrors(context, renderContext))
			{
				return true;
			}
		}
		return false;
	}

	internal sealed override ControlMatchType DetectControl(XslElement element)
	{
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		return new ContainerControl(solution, element);
	}

	private void InitializeWidgetTabIndexFromXsl(XslElement element)
	{
		_widgetTabIndex.Initialize(-1);
		if (element == null)
		{
			return;
		}
		if (ConverterUtils.CompareXctName(element, "RepeatingTable") && element.ParentNode != null)
		{
			element = element.ParentNode as XslElement;
		}
		XslAttribute attribute = element.GetAttribute("widgetIndex", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			int result = 0;
			if (int.TryParse(attribute.GetValue(), NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
			{
				_widgetTabIndex.Set(result);
				_widgetTabIndexFound.Set(value: true);
			}
		}
	}

	private void InitializeWidgetTabIndexFromSnippet()
	{
		int tabIndex = 0;
		TryGetWidgetTabIndexFromSnippet(out tabIndex);
		_widgetTabIndex.Set(tabIndex);
		_widgetTabIndexFound.Set(value: true);
	}

	internal virtual bool TryGetWidgetTabIndexFromSnippet(out int tabIndex)
	{
		SnippetElement parent = base.SnippetElement.Parent;
		SnippetElement parent2 = parent.Parent;
		if (parent2 != null && parent2.ChildSnippetElements.Count > parent.SiblingIndex + 1)
		{
			BaseControl baseControl = parent2.ChildSnippetElements[parent.SiblingIndex + 1].BaseControl;
			if (baseControl is InDocSign && parent2.ChildSnippetElements.Count > parent.SiblingIndex + 2)
			{
				baseControl = parent2.ChildSnippetElements[parent.SiblingIndex + 2].BaseControl;
			}
			if (baseControl is InDocUI { TabIndex: not null } inDocUI)
			{
				tabIndex = inDocUI.TabIndex.Value;
				return true;
			}
		}
		tabIndex = 0;
		return false;
	}

	internal virtual bool GetIsWrappingHtmlElementBlock()
	{
		return true;
	}

	internal string GetTemplateName(TemplateType templateType)
	{
		string result = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			result = TemplateName;
			break;
		case TemplateType.Print:
			result = PrintTemplateName;
			break;
		}
		return result;
	}

	internal void RegisterContent(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		string variableName;
		using (ScriptWriter scriptWriter = scriptRepository.RegisterVariable(out variableName))
		{
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter, useSafeHtml: true, solution.ConverterLog, view);
			htmlTemplateWriter.WriteStartTemplate();
			HtmlTemplateGenerationVisitor htmlTemplateGenerationVisitor = new HtmlTemplateGenerationVisitor(solution.ConverterLog, htmlTemplateWriter);
			htmlTemplateGenerationVisitor.VisitControl(GetAspxControl(browser.Type));
			htmlTemplateWriter.WriteEndTemplate();
		}
		SetHtmlTemplateVariable(variableName, browser.Type);
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string templateName = GetTemplateName(templateType);
		if (!scriptRepository.ContainsKnownVariable(templateName))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(templateName);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			if (GetIsWrappingHtmlElementBlock())
			{
				htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			}
			else
			{
				htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			}
			RenderInnerHtmlTemplatesQuirks(browser, view, templateType, htmlTemplateWriter);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndTemplate();
		}
		RegisterContent(scriptRepository, browser, solution, view);
	}

	internal sealed override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
	}

	internal void RenderInnerHtmlTemplatesQuirks(Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType, HtmlTemplateWriter templateWriter)
	{
		templateWriter.WriteStartAttribute(HtmlAttribute.Style);
		templateWriter.WriteAttributeValue("direction:");
		templateWriter.WriteSpecialAttributeValue(100);
		templateWriter.WriteAttributeValue(";text-align:");
		templateWriter.WriteSpecialAttributeValue(101);
		templateWriter.WriteAttributeValue((browser.RootBrowserType == BrowserType.Netscape) ? ";outline:none;" : ";");
		templateWriter.WriteEndAttribute();
		templateWriter.WriteAttribute(HtmlAttribute.Tabindex, "-1");
		if (UseTitleInWrappingElements)
		{
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Title, 10);
		}
		else
		{
			templateWriter.WriteAttribute(HtmlAttribute.Title, string.Empty);
		}
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(templateWriter, ControlManifest);
		}
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.ScriptClass, 3);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Class, 2);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Id, 1);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.FormId, 103);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.OriginalId, 104);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.ViewDataNode, 4);
		if (!view.ReadOnly && templateType != TemplateType.Print)
		{
			JavaScriptMenuGenerator.Render(templateWriter, browser, RenderStyle);
		}
		templateWriter.WriteStartElement(HtmlElement.FieldSet);
		templateWriter.WriteStartAttribute(HtmlAttribute.Style);
		if (GetIsWrappingHtmlElementBlock())
		{
			templateWriter.WriteAttributeValue("border-style:none;border-width:0px;padding:0px;margin:0px;");
		}
		else
		{
			templateWriter.WriteAttributeValue("border-style:none;border-width:0px;padding:0px;margin:0px;display:inline;");
		}
		templateWriter.WriteAttributeValue("direction:");
		templateWriter.WriteSpecialAttributeValue(100);
		templateWriter.WriteAttributeValue(";text-align:default");
		templateWriter.WriteAttributeValue((browser.RootBrowserType == BrowserType.Netscape) ? ";outline:none;" : ";");
		templateWriter.WriteEndAttribute();
		templateWriter.WriteAttribute(HtmlAttribute.Tabindex, "-1");
		if (UseTitleInWrappingElements)
		{
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Title, 10);
		}
		else
		{
			templateWriter.WriteAttribute(HtmlAttribute.Title, string.Empty);
		}
		templateWriter.WriteStartElement(HtmlElement.Legend);
		templateWriter.WriteAttribute(HtmlAttribute.Style, "padding:0px;font-size:0pt;text-indent:-9999px;line-height:0px;");
		templateWriter.WriteSpecialElementValue(10);
		templateWriter.WriteEndElement();
		templateWriter.WriteSpecialElementValue(5);
		templateWriter.WriteEndElement();
	}

	protected override void RenderClientSnippetContentQuirks(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteStartArray();
		foreach (SnippetElement childSnippetElement in base.SnippetElement.ChildSnippetElements)
		{
			childSnippetElement.BaseControl.RenderClientSnippetQuirks(writer, renderContext);
		}
		writer.WriteEndArray();
		JavaScriptMenuGenerator.RenderClientSnippetContent(writer, renderContext, RenderStyle, PaddingTop, PaddingLeft, base.Direction, WidgetTabIndex);
		writer.WriteValue(TemplateName);
		writer.WriteValue(PrintTemplateName);
		writer.WriteEndArray();
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string templateName = GetTemplateName(templateType);
		if (!scriptRepository.ContainsKnownVariable(templateName))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(templateName);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			if (GetIsWrappingHtmlElementBlock())
			{
				htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			}
			else
			{
				htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			}
			RenderInnerHtmlTemplatesStandards(browser, view, templateType, htmlTemplateWriter);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndTemplate();
		}
		RegisterContent(scriptRepository, browser, solution, view);
	}

	internal sealed override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
	}

	internal void RenderInnerHtmlTemplatesStandards(Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType, HtmlTemplateWriter templateWriter)
	{
		templateWriter.WriteStartAttribute(HtmlAttribute.Style);
		templateWriter.WriteAttributeValue("direction:");
		templateWriter.WriteSpecialAttributeValue(100);
		templateWriter.WriteAttributeValue(";text-align:");
		templateWriter.WriteSpecialAttributeValue(101);
		templateWriter.WriteAttributeValue(";outline:none;");
		templateWriter.WriteEndAttribute();
		templateWriter.WriteAttribute(HtmlAttribute.Tabindex, "-1");
		if (UseTitleInWrappingElements)
		{
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Title, 10);
		}
		else
		{
			templateWriter.WriteAttribute(HtmlAttribute.Title, string.Empty);
		}
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(templateWriter, ControlManifest);
		}
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.ScriptClass, 3);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Class, 2);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Id, 1);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.FormId, 103);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.OriginalId, 104);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.ViewDataNode, 4);
		if (!view.ReadOnly && templateType != TemplateType.Print)
		{
			JavaScriptMenuGenerator.Render(templateWriter, browser, RenderStyle);
		}
		templateWriter.WriteStartElement(HtmlElement.FieldSet);
		templateWriter.WriteStartAttribute(HtmlAttribute.Style);
		if (GetIsWrappingHtmlElementBlock())
		{
			templateWriter.WriteAttributeValue("border-style:none;border-width:0px;padding:0px;margin:0px;");
		}
		else
		{
			templateWriter.WriteAttributeValue("border-style:none;border-width:0px;padding:0px;margin:0px;display:inline;");
		}
		templateWriter.WriteAttributeValue("direction:");
		templateWriter.WriteSpecialAttributeValue(100);
		templateWriter.WriteAttributeValue(";text-align:default");
		templateWriter.WriteAttributeValue(";outline:none;");
		templateWriter.WriteEndAttribute();
		templateWriter.WriteAttribute(HtmlAttribute.Tabindex, "-1");
		if (UseTitleInWrappingElements)
		{
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Title, 10);
		}
		else
		{
			templateWriter.WriteAttribute(HtmlAttribute.Title, string.Empty);
		}
		templateWriter.WriteStartElement(HtmlElement.Legend);
		templateWriter.WriteAttribute(HtmlAttribute.Style, "padding:0px;font-size:0pt;line-height:0px;");
		templateWriter.WriteSpecialElementValue(10);
		templateWriter.WriteEndElement();
		templateWriter.WriteSpecialElementValue(5);
		templateWriter.WriteEndElement();
	}

	protected override void RenderClientSnippetContentStandards(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteStartArray();
		foreach (SnippetElement childSnippetElement in base.SnippetElement.ChildSnippetElements)
		{
			childSnippetElement.BaseControl.RenderClientSnippetStandards(writer, renderContext);
		}
		writer.WriteEndArray();
		JavaScriptMenuGenerator.RenderClientSnippetContent(writer, renderContext, RenderStyle, PaddingTop, PaddingLeft, base.Direction, WidgetTabIndex);
		writer.WriteValue(TemplateName);
		writer.WriteValue(PrintTemplateName);
		writer.WriteEndArray();
	}
}
