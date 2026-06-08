using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web.UI.MobileControls;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class CustomControl : LeafControl
{
	private const string TemplateName = "CustomControl_Template";

	private const string PrintTemplateName = "CustomControl_PrintTemplate";

	private const string TaxonomyPickerClassID = "{64247C52-5C34-4597-B2A3-17BF5617F17F}";

	internal static ControlManifest CustomControlManifest = ControlManifest.GetControlManifest("CustomControl");

	private ControlField<string> _height;

	private ControlField<string> _width;

	private ControlField<bool> _selectionRequired;

	private ControlField<CustomControlManifest> _manifest;

	private ControlField<Microsoft.Office.InfoPath.Server.SolutionLifetime.View> _view;

	private ControlField<List<string>> _extendedXPathList;

	internal override ControlManifest ControlManifest => CustomControlManifest;

	internal string Height
	{
		get
		{
			return _height.Get();
		}
		set
		{
			_height.Set(value);
		}
	}

	internal string Width
	{
		get
		{
			return _width.Get();
		}
		set
		{
			_width.Set(value);
		}
	}

	internal bool SelectionRequired
	{
		get
		{
			return _selectionRequired.Get();
		}
		set
		{
			_selectionRequired.Set(value);
		}
	}

	internal List<string> XPathList
	{
		get
		{
			return _extendedXPathList.Get();
		}
		set
		{
			_extendedXPathList.Set(value);
		}
	}

	internal CustomControlManifest CustomManifest => _manifest.Get();

	internal Microsoft.Office.InfoPath.Server.SolutionLifetime.View View
	{
		get
		{
			return _view.Get();
		}
		set
		{
			_view.Set(value);
		}
	}

	internal override bool AllowBindingToStructuralTypes => true;

	internal bool UseXmlDomToUpdateControl { get; set; }

	internal CustomControl(Solution solution, XslElement element)
		: base(solution, element)
	{
		_height = new ControlField<string>();
		_width = new ControlField<string>();
		_selectionRequired = new ControlField<bool>();
		_manifest = new ControlField<CustomControlManifest>();
		_view = new ControlField<Microsoft.Office.InfoPath.Server.SolutionLifetime.View>();
		_extendedXPathList = new ControlField<List<string>>();
		if (element != null)
		{
			_manifest.Initialize(GetCustomControlManifestFromXsl(element));
		}
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.WriteStringOrNull(CustomManifest.ControlName);
		writer.WriteStringOrNull(_height.Serialize());
		writer.WriteStringOrNull(_width.Serialize());
		writer.Write(_selectionRequired.Serialize());
		List<string> list = _extendedXPathList.Get();
		writer.WriteList(list);
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		string controlName = reader.ReadStringOrNull();
		_manifest.Deserialize(Microsoft.Office.InfoPath.Server.Controls.CustomControlManifest.GetControlManifest(controlName));
		_height.Deserialize(reader.ReadStringOrNull());
		_width.Deserialize(reader.ReadStringOrNull());
		_selectionRequired.Deserialize(reader.ReadBoolean());
		List<string> list = new List<string>();
		reader.ReadList(list);
		_extendedXPathList.Set(list);
	}

	protected override void RenderClientViewDataContent(XPathNavigator context, IRenderContext renderContext, ScriptWriter writer, bool renderData)
	{
		base.RenderClientViewDataContent(context, renderContext, writer, renderData);
	}

	protected override void RenderClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, ControlViewData controlViewData, ScriptWriter writer)
	{
		writer.WriteStartArray();
		int value = -1;
		if (renderContext.CustomControls != null && controlViewData.SelectedValue != null)
		{
			value = renderContext.CustomControls.GetCustomControlIndex(controlViewData.SelectedValue, base.SnippetElement);
		}
		writer.WriteValue(value);
		writer.WriteEndArray();
	}

	internal override void ProcessPostSnippetInitializations()
	{
		base.ProcessPostSnippetInitializations();
		if (base.SnippetElement.Parent != null && base.SnippetElement.Parent.Type == SnippetEntryType.CollectionItem && base.SnippetElement.Parent.RoundTripModel != RoundTripModel.Required)
		{
			base.SnippetElement.Parent.SetRoundtripModelToRequired(PostbackReason.UnsupportedFunction);
		}
		if (View != null)
		{
			View.CustomControlsCollection.Add(this, CustomManifest);
			if (base.Solution.Information.IsPartialTrustEnabled && PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				SetCustomControlPostbackForPTC();
			}
			ParsedXPath absoluteXPath = base.SnippetElement.GetAbsoluteXPath();
			base.Solution.XPathManager.RegisterXPath(absoluteXPath);
			View.CustomControlsCollection.RegisterChangedEvent(absoluteXPath, base.Solution);
		}
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(CustomManifest.ControlName);
		writer.WriteEndArray();
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (element.Name.Name == "object")
		{
			CustomControlManifest customControlManifestFromXsl = GetCustomControlManifestFromXsl(element);
			if (customControlManifestFromXsl != null)
			{
				return ControlMatchType.Matched;
			}
		}
		return ControlMatchType.Unmatched;
	}

	private static CustomControlManifest GetCustomControlManifestFromXsl(XslElement element)
	{
		if (element.Attributes.Contains("classid", ""))
		{
			XslAttribute xslAttribute = element.Attributes["classid", ""];
			string value = xslAttribute.GetValue();
			value = value.Replace("clsid:", "");
			value = "{" + value + "}";
			value = value.ToUpperInvariant();
			if (value == "{64247C52-5C34-4597-B2A3-17BF5617F17F}")
			{
				ULS.SendTraceTag(1819961657u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "XSL referenced a Taxonomy CustomControl class {0}", value);
				return null;
			}
			foreach (CustomControlManifest customControls in CustomControlsManifest.CustomControlsList)
			{
				if (customControls.ClassId.ToUpperInvariant() == value)
				{
					return customControls;
				}
			}
			ULS.SendTraceTag(1819961904u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "XSL referenced an unrecognized CustomControl class {0}", value);
		}
		return null;
	}

	internal override bool IsImmutable()
	{
		return false;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		CustomControl customControl = new CustomControl(solution, element);
		currentView.RequiresCustomControlsCSS = true;
		ConverterUtils.AddXPathBindingInformation(element, solution, customControl);
		LeafControl.ProcessLeafControlProperties(element, customControl);
		ConverterUtils.ProcessConditionalFormatting(element, solution, customControl, currentView);
		ConvertObjectTag.ProcessObjectTag(element, customControl, solution);
		customControl.View = currentView;
		if (element.Attributes.Contains("style", ""))
		{
			string value = element.Attributes["style", ""].GetValue();
			RuleSet ruleSet = new RuleSet(solution.ConverterLog, ".InfoPath_Generated_Css_{" + value + "}");
			ruleSet.Style.Declarations.TryGetValue("height", out var value2);
			ruleSet.Style.Declarations.TryGetValue("width", out var value3);
			customControl.Height = value2;
			customControl.Width = value3;
		}
		return customControl;
	}

	protected override string GenerateValueForProcessing(ControlViewData controlViewData)
	{
		XPathNavigator selectedValue = controlViewData.SelectedValue;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(selectedValue.NameTable);
		xmlNamespaceManager.AddNamespace("pc", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
		XPathNodeIterator xPathNodeIterator = selectedValue.Select("pc:Person/pc:AccountId", xmlNamespaceManager);
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = !xPathNodeIterator.MoveNext();
		while (!flag)
		{
			stringBuilder.Append(xPathNodeIterator.Current.Value);
			flag = !xPathNodeIterator.MoveNext();
			if (!flag)
			{
				stringBuilder.Append("; ");
			}
		}
		return stringBuilder.ToString();
	}

	internal override string GetFormattedValue(XPathNavigator selectedValue, string unformattedValue)
	{
		if (string.Equals(CustomManifest.ControlName, "Person/Group Picker", StringComparison.OrdinalIgnoreCase))
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(selectedValue.NameTable);
			xmlNamespaceManager.AddNamespace("pc", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
			XPathNodeIterator xPathNodeIterator = selectedValue.Select("*[local-name()='Person']", xmlNamespaceManager);
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = !xPathNodeIterator.MoveNext();
			while (!flag)
			{
				XPathNavigator xPathNavigator = xPathNodeIterator.Current.SelectSingleNode(string.Format(CultureInfo.CurrentCulture, "*[local-name()='{0}']", new object[1] { "DisplayName" }));
				string value = xPathNavigator.Value;
				if (string.IsNullOrEmpty(value))
				{
					XPathNavigator xPathNavigator2 = xPathNodeIterator.Current.SelectSingleNode(string.Format(CultureInfo.CurrentCulture, "*[local-name()='{0}']", new object[1] { "AccountId" }));
					value = xPathNavigator2.Value;
				}
				flag = !xPathNodeIterator.MoveNext();
				if (!string.IsNullOrEmpty(value))
				{
					stringBuilder.Append(value);
					if (!flag)
					{
						stringBuilder.Append("; ");
					}
				}
			}
			return stringBuilder.ToString();
		}
		return base.GetFormattedValue(selectedValue, unformattedValue);
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
	}

	internal void SetCustomControlPostbackForPTC()
	{
		base.SnippetElement.DataActions.Add(DataActionType.CustomControlPostBack, new InfoPathDataBoundControlTargetDataAction(base.SnippetElement.Id, postBackOnChange: true));
		if (base.SnippetElement != null && base.SnippetElement.RoundTripModel != RoundTripModel.Required)
		{
			base.SnippetElement.SetRoundtripModelToRequired(PostbackReason.NotAllSourcesAreInSnippet);
		}
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "CustomControl_Template";
			break;
		case TemplateType.Print:
			variableName = "CustomControl_PrintTemplate";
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
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Tabindex, "-1");
		htmlTemplateWriter.WriteBreak();
		if (templateType == TemplateType.Print)
		{
			htmlTemplateWriter.WriteSpecialElementValue(10);
		}
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		visitor.VisitAttributes(element.Attributes);
		writer.WriteInfoPathEndControl();
	}

	internal override void FixupStylesQuirks(Browser browser, AspxControlCssClasses controlClasses)
	{
		base.FixupStylesQuirks(browser, controlClasses);
		controlClasses.SetStyle(CssClassType.Normal, "display", "inline-block", base.Solution);
		controlClasses.SetStyle(CssClassType.Normal, "height", Height, base.Solution);
		controlClasses.SetStyle(CssClassType.Normal, "width", Width, base.Solution);
	}

	internal override bool RequiresWrappingSpanQuirks(Browser browser)
	{
		return true;
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "CustomControl_Template";
			break;
		case TemplateType.Print:
			variableName = "CustomControl_PrintTemplate";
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
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Tabindex, "-1");
		htmlTemplateWriter.WriteBreak();
		if (templateType == TemplateType.Print)
		{
			htmlTemplateWriter.WriteSpecialElementValue(10);
		}
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		visitor.VisitAttributes(element.Attributes);
		writer.WriteInfoPathEndControl();
	}

	internal override void FixupStylesStandards(Browser browser, AspxControlCssClasses controlClasses)
	{
		base.FixupStylesStandards(browser, controlClasses);
		controlClasses.SetStyle(CssClassType.Normal, "display", "inline-block", base.Solution);
		controlClasses.SetStyle(CssClassType.Normal, "height", Height, base.Solution);
		controlClasses.SetStyle(CssClassType.Normal, "width", Width, base.Solution);
	}

	internal override bool RequiresWrappingSpanStandards()
	{
		return true;
	}

	internal override void FixupWrappingSpanStylesStandards(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		base.FixupWrappingSpanStylesStandards(browser, wrappedClasses, controlClasses);
		CssBoxModelUtils.MoveBorder(controlClasses, wrappedClasses, BorderStyle.StyleType.Hidden);
	}
}
