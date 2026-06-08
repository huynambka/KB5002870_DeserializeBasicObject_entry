using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal abstract class LeafControl : BaseControl
{
	internal const string DisableEditingXslAttribute = "disableEditing";

	internal const string AsteriskHelperName = "Asterisk";

	internal const string SignIconHelperName = "SignIcon";

	internal const string ErrorTipHelperName = "ErrorTip";

	internal static ControlManifest LeafControlManifest = ControlManifest.GetControlManifest("LeafControl");

	private ControlField<string> _title;

	private ControlField<string> _accessKey;

	private string[] _cssList = new string[5] { "color", "background-color", "font-family", "font-size", "font-style" };

	internal override ControlManifest ControlManifest => LeafControlManifest;

	internal string Title
	{
		get
		{
			return _title.Get();
		}
		private set
		{
			_title.Set(value);
		}
	}

	internal string AccessKey
	{
		get
		{
			return _accessKey.Get();
		}
		private set
		{
			_accessKey.Set(value);
		}
	}

	internal override bool AllowBindingToStructuralTypes => false;

	protected virtual bool AlwaysRenderMobileClientViewDataLeafContent => false;

	internal virtual bool RequiresSPCssOverride => false;

	internal string[] CssToAddImportantTo => _cssList;

	internal LeafControl(Solution solution, XslElement element)
		: base(solution, element)
	{
		_title = new ControlField<string>();
		_accessKey = new ControlField<string>();
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.WriteStringOrNull(_title.Serialize());
		writer.WriteStringOrNull(_accessKey.Serialize());
	}

	public override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		_title.Deserialize(reader.ReadStringOrNull());
		_accessKey.Deserialize(reader.ReadStringOrNull());
	}

	protected virtual void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteLiteralValue(ScriptWriter.Literal.Null);
	}

	protected virtual bool ReadOnly(IRenderContext renderContext)
	{
		if (!renderContext.CurrentView.ReadOnly)
		{
			return renderContext.RenderReadOnly;
		}
		return true;
	}

	protected virtual bool IsMobileReadOnly(XPathNavigator context, ControlViewData controlViewData, IRenderContext renderContext)
	{
		if (!controlViewData.Disabled && !base.DisableEditing && !controlViewData.Signed)
		{
			return ReadOnly(renderContext);
		}
		return true;
	}

	protected override void RenderClientSnippetDataInformationContent(ScriptWriter writer)
	{
		if (base.SnippetElement.SchemaType != null && ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1819963449u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XPath: {0}, Generalized node namespace: {1}, Generalized node name: {2}", base.SnippetElement.BindingXPath.ExpressionString, base.SnippetElement.SchemaType.NamespaceURI, base.SnippetElement.SchemaType.LocalName);
		}
		if (base.EffectiveXmlSchemaDatatype != null)
		{
			base.EffectiveXmlSchemaDatatype.RenderAsClientSnippet(writer);
		}
		else
		{
			EffectiveXmlSchemaDatatype.RenderEmptyDatatypeAsClientSnippet(writer);
		}
	}

	internal static void RenderDatum(ScriptWriter writer, IRenderContext renderContext, ControlViewData controlViewData)
	{
		writer.WriteStartArray();
		if (controlViewData.SelectedValue == null)
		{
			writer.WriteValue(string.Empty);
			writer.WriteValue(string.Empty);
			writer.WriteValue(string.Empty);
			writer.WriteValue(-1);
		}
		else
		{
			writer.WriteValue(controlViewData.UnformattedValue);
			List<ErrorBoardEntry> list = renderContext.ErrorBoard[controlViewData.SelectedValue];
			if (list.Count > 0)
			{
				writer.WriteValue(((FormError)list[0]).Message);
				writer.WriteValue(((FormError)list[0]).DetailedMessage);
			}
			else
			{
				writer.WriteValue(string.Empty);
				writer.WriteValue(string.Empty);
			}
			writer.WriteValue(controlViewData.RuntimeMultipleBinding);
		}
		writer.WriteEndArray();
	}

	protected override void RenderClientViewDataContent(XPathNavigator context, IRenderContext renderContext, ScriptWriter writer, bool renderData)
	{
		ControlViewData controlViewData = GetControlViewData(context, renderContext);
		writer.WriteStartArray();
		writer.WriteValue(controlViewData.FormattedValue);
		RenderDatum(writer, renderContext, controlViewData);
		RenderClientViewDataLeafContent(context, renderContext, controlViewData, writer);
		writer.WriteValue(controlViewData.Unbound);
		controlViewData.Disabled = controlViewData.Disabled || base.DisableEditing || controlViewData.Signed || ReadOnly(renderContext);
		writer.WriteValue(controlViewData.Disabled);
		writer.WriteValue(controlViewData.Signed);
		writer.WriteEndArray();
	}

	internal bool IsThereValidationError(XPathNavigator context, IRenderContext renderContext)
	{
		ControlViewData controlViewData = GetControlViewData(context, renderContext);
		List<ErrorBoardEntry> list = renderContext.ErrorBoard[controlViewData.SelectedValue];
		return list.Count > 0;
	}

	protected override bool RenderMobileClientViewDataContent(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
		if (viewPosition == currentViewPosition)
		{
			ControlViewData controlViewData = GetControlViewData(context, renderContext);
			bool flag = controlViewData.SelectedValue != null;
			if (flag)
			{
				List<ErrorBoardEntry> list = renderContext.ErrorBoard[controlViewData.SelectedValue];
				if (list.Count > 0)
				{
					Label label = new Label();
					label.Text = "{" + ((FormError)list[0]).Message + "}";
					label.ForeColor = System.Drawing.Color.Red;
					label.BreakAfter = true;
					control.Controls.Add(label);
				}
			}
			if (flag || AlwaysRenderMobileClientViewDataLeafContent)
			{
				RenderMobileClientViewDataLeafContent(context, renderContext, currentViewPosition, controlViewData, hostingForm, control, appliedConditionalFormatting);
			}
		}
		return false;
	}

	internal override bool ContainsErrors(XPathNavigator context, IRenderContext renderContext)
	{
		ControlViewData controlViewData = GetControlViewData(context, renderContext);
		if (controlViewData.SelectedValue != null)
		{
			List<ErrorBoardEntry> list = renderContext.ErrorBoard[controlViewData.SelectedValue];
			return list.Count > 0;
		}
		return false;
	}

	internal override void RegisterScriptReferences(ScriptIncludes includes, AspxInfoPathControl aspxControl)
	{
		if (aspxControl.Control.SnippetElement != null && aspxControl.Control.SnippetElement.FormattingInfo != null)
		{
			aspxControl.Control.SnippetElement.FormattingInfo.RegisterScriptReferences(includes, aspxControl);
		}
		base.RegisterScriptReferences(includes, aspxControl);
	}

	protected virtual void RenderClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, ControlViewData controlViewData, ScriptWriter writer)
	{
		writer.WriteStartArray();
		writer.WriteEndArray();
	}

	protected abstract void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting);

	protected virtual XslElement FindElementForFormatting(XslElement element)
	{
		return element;
	}

	internal virtual bool HasBase64Data()
	{
		return false;
	}

	protected virtual XslAttribute GetAccessKeyAttribute(XslElement formattingElement)
	{
		return formattingElement.GetAttribute(HtmlAttribute.Accesskey);
	}

	protected virtual XslAttribute GetTabIndexAttribute(XslElement formattingElement)
	{
		return formattingElement.GetAttribute(HtmlAttribute.Tabindex);
	}

	protected virtual XslAttribute GetTitleAttribute(XslElement formattingElement)
	{
		return formattingElement.GetAttribute(HtmlAttribute.Title);
	}

	protected virtual XslAttribute GetDisableEditingAttribute(XslElement formattingElement)
	{
		return formattingElement.GetAttribute("disableEditing", "http://schemas.microsoft.com/office/infopath/2003");
	}

	protected static void ProcessLeafControlProperties(XslElement element, LeafControl control)
	{
		XslElement xslElement = control.FindElementForFormatting(element);
		if (xslElement != null)
		{
			XslAttribute tabIndexAttribute = control.GetTabIndexAttribute(xslElement);
			XslAttribute titleAttribute = control.GetTitleAttribute(xslElement);
			XslAttribute accessKeyAttribute = control.GetAccessKeyAttribute(xslElement);
			XslAttribute disableEditingAttribute = control.GetDisableEditingAttribute(xslElement);
			int result;
			if (tabIndexAttribute == null)
			{
				control.TabIndex = null;
			}
			else if (int.TryParse(tabIndexAttribute.GetValue(), NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
			{
				control.TabIndex = result;
			}
			else
			{
				control.TabIndex = null;
			}
			if (titleAttribute == null)
			{
				control.Title = null;
			}
			else
			{
				control.Title = titleAttribute.GetValue();
			}
			if (accessKeyAttribute == null)
			{
				control.AccessKey = null;
			}
			else
			{
				control.AccessKey = accessKeyAttribute.GetValue();
			}
			if (disableEditingAttribute != null && !disableEditingAttribute.GetValue().Equals("no", StringComparison.OrdinalIgnoreCase))
			{
				control.DisableEditing = true;
			}
			else
			{
				control.DisableEditing = false;
			}
		}
	}

	internal override void RegisterPredownloadImages(PredownloadImages images, AspxInfoPathControl aspxControl)
	{
		if (base.Solution.SignatureDefinitions.Count != 0)
		{
			images.AddImage(ServerFile.SignatureImage);
		}
		images.AddImage(ServerFile.AsteriskImage);
		base.RegisterPredownloadImages(images, aspxControl);
	}

	internal static void WriteVisuals(HtmlTemplateWriter templateWriter, string strHelperName, bool SetDisplayInlineBlockSpan)
	{
		templateWriter.WriteStartElement(HtmlElement.Span);
		templateWriter.WriteStartAttribute(HtmlAttribute.Id);
		templateWriter.WriteSpecialAttributeValue(102);
		templateWriter.WriteAttributeValue("_" + strHelperName);
		templateWriter.WriteEndAttribute();
		if (strHelperName == "ErrorTip")
		{
			string text = "position:relative;vertical-align:top;white-space:nowrap;";
			if (SetDisplayInlineBlockSpan)
			{
				text += "display:inline-block;";
			}
			templateWriter.WriteAttribute(HtmlAttribute.Style, text);
		}
		else
		{
			string text2 = "position:relative;vertical-align:top;";
			if (SetDisplayInlineBlockSpan)
			{
				text2 += "display:inline-block;";
			}
			templateWriter.WriteAttribute(HtmlAttribute.Style, text2);
		}
		templateWriter.WriteEndElement();
	}

	protected void RenderControlTemplateLeafEnd(HtmlTemplateWriter templateWriter)
	{
		if (!ControlManifest.StripWrappingSpan)
		{
			if (ControlManifest.SupportsSignIcon)
			{
				WriteVisuals(templateWriter, "SignIcon", SetDisplayInlineBlockSpan: true);
			}
			templateWriter.WriteEndElement();
		}
	}

	internal virtual void FixupWrappingSpanStylesQuirks(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		wrappedClasses.SetStyle(CssClassType.Normal, "display", "inline-block", base.Solution);
	}

	internal virtual void FixupStylesQuirks(Browser browser, AspxControlCssClasses controlClasses)
	{
		controlClasses.SetStyle(CssClassType.Normal, "display", "inline-block", base.Solution);
	}

	internal override void FixUp100PercentageWidthQuirks(Browser browser, AspxInfoPathControl control, CssStyleSheet cssStyleSheet)
	{
		if (!base.Has100PercentWidth)
		{
			return;
		}
		if (RequiresWrappingSpanQuirks(browser))
		{
			control.CssClasses.RemoveStyle(CssClassType.Normal, "display");
			control.WrappedCssClasses.SetStyle(CssClassType.Normal, "display", "block", base.Solution);
			CssBoxModelUtils.Remove100PercentWidth(cssStyleSheet, control, control.WrappedCssClasses);
		}
		if (control.Parent.Name == "span")
		{
			if (control.Parent.CssClasses.Contains100PercentWidth())
			{
				CssBoxModelUtils.Remove100PercentWidth(cssStyleSheet, control.Parent, control.Parent.CssClasses);
			}
			CssBoxModelUtils.SetDisplayStyleInAncestorUpToControlLevel(control, "block", base.Solution);
		}
	}

	internal virtual bool RequiresWrappingSpanQuirks(Browser browser)
	{
		return false;
	}

	protected override void RenderClientSnippetContentQuirks(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		if (Title != null)
		{
			writer.WriteValue(Title);
		}
		else
		{
			writer.WriteValue(string.Empty);
		}
		if (AccessKey != null)
		{
			writer.WriteValue(AccessKey);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		RenderClientSnippetLeafContent(writer, renderContext);
		if (base.SnippetElement.FormattingInfo != null)
		{
			base.SnippetElement.FormattingInfo.WriteToScript(writer);
		}
		else
		{
			FormattingInfo.WriteNoFormattingToScript(writer);
		}
		if (RequiresWrappingSpanQuirks(renderContext.Browser))
		{
			AspxInfoPathControl aspxControl = GetAspxControl(renderContext.Browser.Type);
			aspxControl.WrappedCssClasses.RenderForClientSnippet(writer);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		GetAsteriskOffsets(renderContext, out var asteriskOffsetNormal, out var asteriskOffsetTop, out var errorMessageOffsetNormal, out var errorMessageOffsetTop);
		writer.WriteValue(asteriskOffsetTop);
		writer.WriteValue(asteriskOffsetNormal);
		writer.WriteValue(errorMessageOffsetNormal);
		writer.WriteValue(errorMessageOffsetTop);
		writer.WriteEndArray();
	}

	protected void RenderControlTemplateLeafStartQuirks(HtmlTemplateWriter templateWriter, Browser browser, TemplateType templateType, HtmlElement wrappingElement)
	{
		if (!ControlManifest.StripWrappingSpan)
		{
			templateWriter.WriteStartElement(wrappingElement);
			if (templateType != TemplateType.Print)
			{
				HtmlTemplateWriterUtilities.WriteEventHandler(templateWriter, "LeafControl", HtmlAttribute.OnMouseOver, "OnMouseOver");
				HtmlTemplateWriterUtilities.WriteEventHandler(templateWriter, "LeafControl", HtmlAttribute.OnMouseOut, "OnMouseOut");
			}
			if (RequiresWrappingSpanQuirks(browser))
			{
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Class, 8);
			}
			WriteVisuals(templateWriter, "ErrorTip", SetDisplayInlineBlockSpan: true);
		}
	}

	protected void RenderControlTemplateAttributesExQuirks(HtmlTemplateWriter templateWriter, Browser browser, TemplateType templateType, bool boolFocusable)
	{
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(templateWriter, ControlManifest);
		}
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.ScriptClass, 3);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Id, 1);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.FormId, 103);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.OriginalId, 104);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Name, 1);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Class, 2);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.ViewDataNode, 4);
		if (templateType != TemplateType.Print && boolFocusable)
		{
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(templateWriter, HtmlAttribute.Accesskey, 5);
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(templateWriter, HtmlAttribute.Tabindex, 6);
		}
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(templateWriter, HtmlAttribute.Title, 7);
		if (RequiresWrappingSpanQuirks(browser))
		{
			templateWriter.WriteAttribute(HtmlAttribute.Wrapped, "true");
		}
	}

	protected void RenderControlTemplateLeafStartQuirks(HtmlTemplateWriter templateWriter, Browser browser, TemplateType templateType)
	{
		RenderControlTemplateLeafStartQuirks(templateWriter, browser, templateType, HtmlElement.Span);
	}

	protected void RenderControlTemplateAttributesQuirks(HtmlTemplateWriter templateWriter, Browser browser, TemplateType templateType)
	{
		RenderControlTemplateAttributesExQuirks(templateWriter, browser, templateType, boolFocusable: true);
	}

	internal virtual void FixupWrappingSpanStylesStandards(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		wrappedClasses.SetStyle(CssClassType.Normal, "display", "inline-block", base.Solution);
		if (browser.Type != BrowserType.Safari)
		{
			wrappedClasses.SetStyle(CssClassType.Normal, "vertical-align", "text-bottom", base.Solution);
		}
		else
		{
			wrappedClasses.SetStyle(CssClassType.Normal, "vertical-align", "bottom", base.Solution);
		}
	}

	internal virtual void FixupStylesStandards(Browser browser, AspxControlCssClasses controlClasses)
	{
		controlClasses.SetStyle(CssClassType.Normal, "display", "inline-block", base.Solution);
	}

	internal virtual bool RequiresWrappingSpanStandards()
	{
		return false;
	}

	internal virtual void FixupStylesBrokenBySPCss(Browser browser, List<RuleSet> ruleSets)
	{
		foreach (RuleSet ruleSet in ruleSets)
		{
			string[] cssToAddImportantTo = CssToAddImportantTo;
			foreach (string key in cssToAddImportantTo)
			{
				if (ruleSet.Style.Declarations.TryGetValue(key, out var value))
				{
					ruleSet.Style.Declarations[key] = value + " !important";
				}
			}
			ruleSet.Style.Border.Important = true;
			ruleSet.Style.PaddingImportant = true;
			ruleSet.Style.MarginImportant = true;
		}
	}

	public static void AddImportantStyle(List<RuleSet> rulesets, RuleSet ruleset, string style, string value, bool overwrite)
	{
		bool flag = false;
		if (!overwrite)
		{
			foreach (RuleSet ruleset2 in rulesets)
			{
				string value2 = null;
				if (ruleset2.Style.Declarations.TryGetValue(style, out value2))
				{
					flag = true;
					break;
				}
			}
		}
		if (overwrite || !flag)
		{
			ruleset.Style.Declarations[style] = value + " !important";
		}
	}

	public static void EnsureExplicitThickness(Thickness thickness, Length length)
	{
		if (thickness.Left == null)
		{
			thickness.Left = length;
		}
		if (thickness.Right == null)
		{
			thickness.Right = length;
		}
		if (thickness.Top == null)
		{
			thickness.Top = length;
		}
		if (thickness.Bottom == null)
		{
			thickness.Bottom = length;
		}
		thickness.Initialized = true;
	}

	internal override void FixUp100PercentageWidthStandards(AspxInfoPathControl control, CssStyleSheet cssStyleSheet)
	{
		if (!base.Has100PercentWidth)
		{
			return;
		}
		if (RequiresWrappingSpanStandards())
		{
			control.CssClasses.RemoveStyle(CssClassType.Normal, "display");
			control.WrappedCssClasses.SetStyle(CssClassType.Normal, "display", "block", base.Solution);
			CssBoxModelUtils.Remove100PercentWidth(cssStyleSheet, control, control.WrappedCssClasses);
		}
		if (control.Parent.Name == "span")
		{
			if (control.Parent.CssClasses.Contains100PercentWidth())
			{
				CssBoxModelUtils.Remove100PercentWidth(cssStyleSheet, control.Parent, control.Parent.CssClasses);
			}
			CssBoxModelUtils.SetDisplayStyleInAncestorUpToControlLevel(control, "block", base.Solution);
		}
	}

	protected override void RenderClientSnippetContentStandards(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		if (Title != null)
		{
			writer.WriteValue(Title);
		}
		else
		{
			writer.WriteValue(string.Empty);
		}
		if (AccessKey != null)
		{
			writer.WriteValue(AccessKey);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		RenderClientSnippetLeafContent(writer, renderContext);
		if (base.SnippetElement.FormattingInfo != null)
		{
			base.SnippetElement.FormattingInfo.WriteToScript(writer);
		}
		else
		{
			FormattingInfo.WriteNoFormattingToScript(writer);
		}
		if (RequiresWrappingSpanStandards())
		{
			AspxInfoPathControl aspxControl = GetAspxControl(renderContext.Browser.Type);
			aspxControl.WrappedCssClasses.RenderForClientSnippet(writer);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		GetAsteriskOffsets(renderContext, out var asteriskOffsetNormal, out var asteriskOffsetTop, out var errorMessageOffsetNormal, out var errorMessageOffsetTop);
		writer.WriteValue(asteriskOffsetTop);
		writer.WriteValue(asteriskOffsetNormal);
		writer.WriteValue(errorMessageOffsetNormal);
		writer.WriteValue(errorMessageOffsetTop);
		writer.WriteEndArray();
	}

	protected void RenderControlTemplateLeafStartStandards(HtmlTemplateWriter templateWriter, TemplateType templateType, HtmlElement wrappingElement)
	{
		if (!ControlManifest.StripWrappingSpan)
		{
			templateWriter.WriteStartElement(wrappingElement);
			if (templateType != TemplateType.Print)
			{
				HtmlTemplateWriterUtilities.WriteEventHandler(templateWriter, "LeafControl", HtmlAttribute.OnMouseOver, "OnMouseOver");
				HtmlTemplateWriterUtilities.WriteEventHandler(templateWriter, "LeafControl", HtmlAttribute.OnMouseOut, "OnMouseOut");
			}
			if (RequiresWrappingSpanStandards())
			{
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Class, 8);
			}
			WriteVisuals(templateWriter, "ErrorTip", SetDisplayInlineBlockSpan: true);
		}
	}

	protected void RenderControlTemplateAttributesExStandards(HtmlTemplateWriter templateWriter, TemplateType templateType, bool boolFocusable)
	{
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(templateWriter, ControlManifest);
		}
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.ScriptClass, 3);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Id, 1);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.FormId, 103);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.OriginalId, 104);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Name, 1);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Class, 2);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.ViewDataNode, 4);
		if (templateType != TemplateType.Print && boolFocusable)
		{
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(templateWriter, HtmlAttribute.Accesskey, 5);
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(templateWriter, HtmlAttribute.Tabindex, 6);
		}
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(templateWriter, HtmlAttribute.Title, 7);
		if (RequiresWrappingSpanStandards())
		{
			templateWriter.WriteAttribute(HtmlAttribute.Wrapped, "true");
		}
	}

	protected void RenderControlTemplateLeafStartStandards(HtmlTemplateWriter templateWriter, TemplateType templateType)
	{
		RenderControlTemplateLeafStartStandards(templateWriter, templateType, HtmlElement.Span);
	}

	protected void RenderControlTemplateAttributesStandards(HtmlTemplateWriter templateWriter, TemplateType templateType)
	{
		RenderControlTemplateAttributesExStandards(templateWriter, templateType, boolFocusable: true);
	}
}
