using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class RichTextCollection : CollectionControl
{
	private const string TemplateName = "RichTextCollection_Template";

	internal static ControlManifest RichTextCollectionManifest = ControlManifest.GetControlManifest("RichTextCollection");

	private Solution _solution;

	internal override ControlManifest ControlManifest => RichTextCollectionManifest;

	internal override bool MapControl => false;

	internal RichTextCollection(Solution solution, XslElement element)
		: base(solution, element, "RichTextCollection_Template")
	{
		_solution = solution;
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
	}

	protected override ContainerControl CreateContainerControl(Solution solution, XslElement element)
	{
		return new RichTextContainerControl(solution, element);
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "richtextcollection"))
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override int CalculateConditionalFormattings(XPathNavigator context, IRenderContext renderContext)
	{
		XPathNodeIterator boundXmlNodesIterator = GetBoundXmlNodesIterator(context, renderContext);
		bool pushConditionalFormattingOnStack = true;
		if (boundXmlNodesIterator != null && boundXmlNodesIterator.Count == 0)
		{
			pushConditionalFormattingOnStack = false;
		}
		if (renderContext.Browser.IsStandard)
		{
			return CalculateConditionalFormattingsStandards(context, renderContext, pushConditionalFormattingOnStack);
		}
		return CalculateConditionalFormattingsQuirks(context, renderContext, pushConditionalFormattingOnStack);
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		RichTextCollection richTextCollection = new RichTextCollection(solution, element);
		CollectionControl.ParseCollectionControlAttributes(element, richTextCollection);
		ConverterUtils.AddXPathBindingInformation(element, solution, richTextCollection);
		ConverterUtils.ProcessConditionalFormatting(element, solution, richTextCollection, currentView);
		return richTextCollection;
	}

	internal override void RegisterPredownloadImages(PredownloadImages images, AspxInfoPathControl aspxControl)
	{
		images.AddImage(ServerFile.SelectedRichTextWidgetGray24Image);
		base.RegisterPredownloadImages(images, aspxControl);
	}

	internal override EditingMenuItem[] RenderControlSpecificMenuScript(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, ViewScriptVariableDispenser viewScriptVariableDispenser)
	{
		string text = viewScriptVariableDispenser.CreateVariable();
		XmlToEdit xmlToEdit = new XmlToEdit(text, XmlToEdit.ComponentType.Collection, _solution.XPathManager.CreateXPath(XPathManager.StaticXPath.Self), "", "");
		XmlToEdit[] xmlToEdit2 = new XmlToEdit[1] { xmlToEdit };
		base.SnippetElement.XmlToEdit = xmlToEdit2;
		if (!view.Editing.XmlToEditItems.ContainsKey(text))
		{
			view.Editing.XmlToEditItems.Add(text, xmlToEdit);
		}
		return new EditingMenuItem[1]
		{
			new EditingMenuItem("xRichText:edit", text, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.RichTextMenuItem), "immediate")
		};
	}

	internal override bool ExplicitlyAddXmlToEdits()
	{
		return true;
	}

	protected override bool RenderMobileClientViewDataContent(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl mobileControl, int appliedConditionalFormatting)
	{
		return false;
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		CollectionControl.VerifyCollectionControlXslAttributes(element, solution);
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		XslAttribute attribute = element.GetAttribute("style");
		if (attribute != null)
		{
			if (browser.Type != BrowserType.IE7Strict)
			{
				writer.WriteAttributeString("style", string.Concat(attribute.GetValue(), ";padding:1px 1px 1px 1px;" + browser.OverflowX + ":visible"));
			}
			else
			{
				writer.WriteAttributeString("style", string.Concat(attribute.GetValue(), ";" + browser.OverflowX + ":visible"));
			}
		}
		attribute = element.GetAttribute("class");
		if (attribute != null)
		{
			writer.WriteAttributeString("class", attribute.GetValue());
		}
		writer.WriteInfoPathStartControl("ItemTemplate", element.LogLocation);
		HookupContainerControlQuirks((AspxInfoPathControl)writer.CurrentControl, browser, (CollectionControl)control, solution, element);
		writer.WriteStartElement(element.Name.Name, element.LogLocation);
		visitor.VisitChildInstructions(element);
		writer.WriteEndElement();
		writer.WriteInfoPathEndControl();
		writer.WriteInfoPathEndControl();
	}

	internal override void ProcessNormalizedCssQuirks(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		PostCssNormalizationVisitor.ReplaceHeightWithMinHeightQuirks(aspxInfoPathControl, base.Solution.ConverterLog, document, browser);
		switch (aspxInfoPathControl.GetStyleProperty("overflow-y"))
		{
		case "hidden":
			if (browser.RootBrowserType == BrowserType.IE)
			{
				break;
			}
			goto case "scroll";
		case "scroll":
		case "auto":
			aspxInfoPathControl.RemoveStyleProperty("overflow-y");
			break;
		}
		string styleProperty = aspxInfoPathControl.GetStyleProperty("color");
		if (styleProperty != null && aspxInfoPathControl.CssClasses.OriginalStyleClassReference != null)
		{
			aspxInfoPathControl.RemoveStyleProperty("color");
		}
	}

	private int CalculateConditionalFormattingsQuirks(XPathNavigator context, IRenderContext renderContext, bool pushConditionalFormattingOnStack)
	{
		int num = -1;
		RichTextBox richTextBox = (RichTextBox)base.SnippetElement.ChildSnippetElements[0].ChildSnippetElements[0].BaseControl;
		if (renderContext.Browser.Type == BrowserType.None)
		{
			base.ConditionalFormattings = richTextBox.ConditionalFormattings;
		}
		foreach (ConditionalFormattingCollection conditionalFormatting in richTextBox.ConditionalFormattings)
		{
			if (ConditionalFormattingCollection.EvaluateExpression(context, conditionalFormatting))
			{
				num = conditionalFormatting.FormattingIndex;
				break;
			}
		}
		if (renderContext.ConditionalFormattings != null && pushConditionalFormattingOnStack)
		{
			renderContext.ConditionalFormattings.Add(num);
		}
		return num;
	}

	internal override void FixUp100PercentageWidthQuirks(Browser browser, AspxInfoPathControl control, CssStyleSheet cssStyleSheet)
	{
		if (!control.Control.Has100PercentWidth)
		{
			return;
		}
		control.CssClasses.RemoveStyle(CssClassType.Normal, "display");
		if (control.Parent.Name == "span")
		{
			if (control.Parent.CssClasses.Contains100PercentWidth())
			{
				CssBoxModelUtils.Remove100PercentWidth(cssStyleSheet, control.Parent, control.Parent.CssClasses);
			}
			CssBoxModelUtils.SetDisplayStyleInAncestorUpToControlLevel(control, "block", base.Solution);
		}
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		CollectionControl.VerifyCollectionControlXslAttributes(element, solution);
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		XslAttribute attribute = element.GetAttribute("style");
		if (attribute != null)
		{
			writer.WriteAttributeString("style", string.Concat(attribute.GetValue(), ";" + browser.OverflowX + ":visible"));
		}
		attribute = element.GetAttribute("class");
		if (attribute != null)
		{
			writer.WriteAttributeString("class", attribute.GetValue());
		}
		writer.WriteInfoPathStartControl("ItemTemplate", element.LogLocation);
		HookupContainerControlStandards((AspxInfoPathControl)writer.CurrentControl, browser, (CollectionControl)control);
		writer.WriteStartElement(element.Name.Name, element.LogLocation);
		visitor.VisitChildInstructions(element);
		writer.WriteEndElement();
		writer.WriteInfoPathEndControl();
		writer.WriteInfoPathEndControl();
	}

	internal override void ProcessNormalizedCssStandards(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		PostCssNormalizationVisitor.ReplaceHeightWithMinHeightStandards(aspxInfoPathControl, base.Solution.ConverterLog, document);
		switch (aspxInfoPathControl.GetStyleProperty("overflow-y"))
		{
		case "hidden":
			if (browser.RootBrowserType == BrowserType.IE)
			{
				break;
			}
			goto case "scroll";
		case "scroll":
		case "auto":
			aspxInfoPathControl.RemoveStyleProperty("overflow-y");
			break;
		}
		string styleProperty = aspxInfoPathControl.GetStyleProperty("color");
		if (styleProperty != null && aspxInfoPathControl.CssClasses.OriginalStyleClassReference != null)
		{
			aspxInfoPathControl.RemoveStyleProperty("color");
		}
	}

	private int CalculateConditionalFormattingsStandards(XPathNavigator context, IRenderContext renderContext, bool pushConditionalFormattingOnStack)
	{
		int num = -1;
		RichTextBox richTextBox = (RichTextBox)base.SnippetElement.ChildSnippetElements[0].ChildSnippetElements[0].BaseControl;
		foreach (ConditionalFormattingCollection conditionalFormatting in richTextBox.ConditionalFormattings)
		{
			if (ConditionalFormattingCollection.EvaluateExpression(context, conditionalFormatting))
			{
				num = conditionalFormatting.FormattingIndex;
				break;
			}
		}
		if (renderContext.ConditionalFormattings != null && pushConditionalFormattingOnStack)
		{
			renderContext.ConditionalFormattings.Add(num);
		}
		return num;
	}

	internal override void FixUp100PercentageWidthStandards(AspxInfoPathControl control, CssStyleSheet cssStyleSheet)
	{
		if (!control.Control.Has100PercentWidth)
		{
			return;
		}
		control.CssClasses.RemoveStyle(CssClassType.Normal, "display");
		if (control.Parent.Name == "span")
		{
			if (control.Parent.CssClasses.Contains100PercentWidth())
			{
				CssBoxModelUtils.Remove100PercentWidth(cssStyleSheet, control.Parent, control.Parent.CssClasses);
			}
			CssBoxModelUtils.SetDisplayStyleInAncestorUpToControlLevel(control, "block", base.Solution);
		}
	}
}
