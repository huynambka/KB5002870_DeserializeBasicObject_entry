using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class ComboBox : DropDownList
{
	private const string TemplateName = "ComboBox_Template";

	private const string PrintTemplateName = "ComboBox_PrintTemplate";

	internal static ControlManifest ComboBoxControlManifest = ControlManifest.GetControlManifest("ComboBox");

	internal override ControlManifest ControlManifest => ComboBoxControlManifest;

	internal override bool RequiresSPCssOverride => true;

	internal ComboBox(Solution solution, XslElement element)
		: base(solution, element)
	{
		HandleComboBoxControlId(element);
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "combobox") && base.Solution.Information.MinimalClientToOpen >= ClientVersion.InfoPath14)
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseList InstantiateListControl(Solution solution, XslElement element)
	{
		return new ComboBox(solution, element);
	}

	protected override XslElement FindElementForFormatting(XslElement element)
	{
		if (element.Name.Name == "select")
		{
			return element;
		}
		if (element.ChildInstructions.Count > 0 && element.ChildInstructions[0] is XslIf)
		{
			foreach (XslInstruction childInstruction in element.ChildInstructions[0].ChildInstructions)
			{
				if (childInstruction is XslLiteralElement xslLiteralElement && ConverterUtils.CompareXctName(xslLiteralElement, "PlainText"))
				{
					return xslLiteralElement;
				}
			}
		}
		return element;
	}

	protected override void UpdateStyleInformation(XslElement element)
	{
		if (!(element.Name.Name == "select"))
		{
			XslAttribute attribute = ((XslElement)element.ChildInstructions[1]).GetAttribute("style");
			XslAttribute attribute2 = element.GetAttribute("style");
			if (attribute2 != null && attribute != null)
			{
				attribute2.SetValue(attribute2.GetValue() + ";" + attribute.GetValue() + ";");
			}
		}
	}

	protected override void UpdateControlAttributeIfNecessary(XslElement element, AspxWriter writer)
	{
		XslElement element2 = FindElementForFormatting(element);
		ConverterUtils.CopyInfoPathAttributeToProperty(element2, writer, "datafmt", "datafmt");
		ConverterUtils.CopyInfoPathAttributeToProperty(element2, writer, "datafmt2", "datafmt2");
		ConverterUtils.CopyInfoPathAttributeToProperty(element2, writer, "disableEditing", "readonly");
	}

	protected override XslElement GetElementWithBindingInformation(XslElement element)
	{
		XslInstruction xslInstruction = FindOptionsParentXslInstruction(element);
		if (xslInstruction is XslElement result)
		{
			return result;
		}
		return element;
	}

	protected override XslInstruction FindOptionsParentXslInstruction(XslElement element)
	{
		XslInstruction result = null;
		if (element.Name.Name == "select")
		{
			result = element;
		}
		else
		{
			foreach (XslInstruction childInstruction in element.ChildInstructions)
			{
				if (childInstruction is XslLiteralElement xslLiteralElement && xslLiteralElement.Name.Name == "select")
				{
					result = childInstruction;
					break;
				}
			}
		}
		return result;
	}

	internal override string GetTemplateName(TemplateType templateType)
	{
		return templateType switch
		{
			TemplateType.Editing => "ComboBox_Template", 
			TemplateType.Print => "ComboBox_PrintTemplate", 
			_ => "ComboBox_Template", 
		};
	}

	internal static XslElement GetControlIdElement(XslElement element)
	{
		XslElement result = null;
		if (element.Name != null && element.Name.Name == "select")
		{
			return element;
		}
		foreach (XslInstruction childInstruction in element.ChildInstructions)
		{
			if (childInstruction.InstructionType == XslInstructionType.Element)
			{
				XslElement xslElement = (XslElement)childInstruction;
				if (xslElement.Name != null && xslElement.Name.Name == "select")
				{
					result = xslElement;
					break;
				}
			}
		}
		return result;
	}

	internal void HandleComboBoxControlId(XslElement element)
	{
		if (element != null)
		{
			XslElement controlIdElement = GetControlIdElement(element);
			if (element != controlIdElement && controlIdElement != null)
			{
				HandleControlId(controlIdElement);
				element.LogLocation.ControlId = controlIdElement.LogLocation.ControlId;
			}
		}
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string templateName = GetTemplateName(templateType);
		bool flag = templateName == "ComboBox_PrintTemplate";
		if (scriptRepository.ContainsKnownVariable(templateName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(templateName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Role, "combobox");
		htmlTemplateWriter.WriteStartElement(HtmlElement.Input);
		htmlTemplateWriter.WriteBreak();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "text");
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.AriaInvalid, 10);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Id);
		htmlTemplateWriter.WriteSpecialAttributeValue(102);
		if (!flag)
		{
			htmlTemplateWriter.WriteAttributeValue("_textBox");
		}
		htmlTemplateWriter.WriteEndAttribute();
		if (!flag)
		{
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
			htmlTemplateWriter.WriteAttributeValue("width: 0px; border: 1px solid #dcdcdc; position: absolute; z-index: 22;text-align:");
			htmlTemplateWriter.WriteSpecialAttributeValue(101);
			htmlTemplateWriter.WriteAttributeValue(";");
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnChange, "return (ComboBox.OnTextChange(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnBlur, "return (ComboBox.OnBlur(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnMouseOver, "return (ComboBox.OnMouseOver(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnMouseOut, "return (ComboBox.OnMouseOut(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnFocus, "return (ComboBox.OnFocus(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "return (ComboBox.OnClick(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnMouseOut, "return (ComboBox.OnBlur(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnKeyDown, "return (ComboBox.OnKeyPress(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnKeyPress, "return (ComboBox.OnTextBoxKeyPress(this, event));");
		}
		else
		{
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
			htmlTemplateWriter.WriteAttributeValue("border: 1px solid #dcdcdc;text-align:");
			htmlTemplateWriter.WriteSpecialAttributeValue(101);
			htmlTemplateWriter.WriteAttributeValue(";");
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.ReadOnly, "true");
		}
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.ScriptClass, "ComboBox");
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
		htmlTemplateWriter.WriteEndElement();
		if (!flag)
		{
			RenderHtmlTemplateInternal(templateType, htmlTemplateWriter);
		}
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	protected override void FixAsteriskOffsetsQuirks(IRenderContext renderContext, ref int asteriskOffsetNormal, ref int asteriskOffsetTop)
	{
		bool flag = IsRtl(renderContext);
		if (renderContext.Browser.RootBrowserType == BrowserType.Safari)
		{
			base.FixAsteriskOffsetsQuirks(renderContext, ref asteriskOffsetNormal, ref asteriskOffsetTop);
		}
		else if (flag)
		{
			asteriskOffsetNormal += 2;
		}
		else
		{
			asteriskOffsetNormal -= 2;
		}
		asteriskOffsetTop++;
	}

	internal override void FixupWrappingSpanStylesQuirks(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		base.FixupWrappingSpanStylesQuirks(browser, wrappedClasses, controlClasses);
		foreach (RuleSet item in controlClasses.ClassReferences[CssClassType.Normal])
		{
			if (item.Style.Declarations.ContainsKey("background-color") && item.Style.Declarations["background-color"] == "transparent")
			{
				item.Style.Declarations.Remove("background-color");
			}
		}
		foreach (RuleSet item2 in wrappedClasses.ClassReferences[CssClassType.Normal])
		{
			if (item2.Style.Declarations.ContainsKey("background-color") && item2.Style.Declarations["background-color"] == "transparent")
			{
				item2.Style.Declarations.Remove("background-color");
			}
		}
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string templateName = GetTemplateName(templateType);
		bool flag = templateName == "ComboBox_PrintTemplate";
		if (scriptRepository.ContainsKnownVariable(templateName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(templateName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Role, "combobox");
		htmlTemplateWriter.WriteStartElement(HtmlElement.Input);
		htmlTemplateWriter.WriteBreak();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "text");
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.AriaInvalid, 10);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Id);
		htmlTemplateWriter.WriteSpecialAttributeValue(102);
		if (!flag)
		{
			htmlTemplateWriter.WriteAttributeValue("_textBox");
		}
		htmlTemplateWriter.WriteEndAttribute();
		if (!flag)
		{
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
			htmlTemplateWriter.WriteAttributeValue("width: 0px; border: 1px solid #dcdcdc; position: absolute; z-index: 22;outline-style:none;text-align:");
			htmlTemplateWriter.WriteSpecialAttributeValue(101);
			htmlTemplateWriter.WriteAttributeValue(";");
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnChange, "return (ComboBox.OnTextChange(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnBlur, "return (ComboBox.OnBlur(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnMouseOver, "return (ComboBox.OnMouseOver(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnMouseOut, "return (ComboBox.OnMouseOut(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnFocus, "return (ComboBox.OnFocus(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "return (ComboBox.OnClick(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnMouseOut, "return (ComboBox.OnBlur(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnKeyDown, "return (ComboBox.OnKeyPress(this, event));");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnKeyPress, "return (ComboBox.OnTextBoxKeyPress(this, event));");
		}
		else
		{
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
			htmlTemplateWriter.WriteAttributeValue("border: 1px solid #dcdcdc;text-align:");
			htmlTemplateWriter.WriteSpecialAttributeValue(101);
			htmlTemplateWriter.WriteAttributeValue(";");
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.ReadOnly, "true");
		}
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.ScriptClass, "ComboBox");
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
		htmlTemplateWriter.WriteEndElement();
		if (!flag)
		{
			RenderHtmlTemplateInternal(templateType, htmlTemplateWriter);
		}
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	protected override void FixAsteriskOffsetsStandards(IRenderContext renderContext, ref int asteriskOffsetNormal, ref int asteriskOffsetTop)
	{
		base.FixAsteriskOffsetsStandards(renderContext, ref asteriskOffsetNormal, ref asteriskOffsetTop);
		if (renderContext.Browser.RootBrowserType == BrowserType.Safari)
		{
			asteriskOffsetTop--;
		}
	}

	internal override void FixupWrappingSpanStylesStandards(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		base.FixupWrappingSpanStylesStandards(browser, wrappedClasses, controlClasses);
		foreach (RuleSet item in wrappedClasses.ClassReferences[CssClassType.Normal])
		{
			CssBoxModelUtils.EnsureThickness(item.Style.Margin, 2);
			if (item.Style.Declarations.ContainsKey("background-color") && item.Style.Declarations["background-color"] == "transparent")
			{
				item.Style.Declarations.Remove("background-color");
			}
		}
		foreach (RuleSet item2 in controlClasses.ClassReferences[CssClassType.Normal])
		{
			if (item2.Style.Declarations.ContainsKey("background-color") && item2.Style.Declarations["background-color"] == "transparent")
			{
				item2.Style.Declarations.Remove("background-color");
			}
		}
		CssBoxModelUtils.TransformBordersToOutlines(controlClasses, controlClasses);
		CssBoxModelUtils.FixMarginsAfterTransformationOfBordersToOutline(wrappedClasses);
		CssBoxModelUtils.DropBorders(controlClasses);
	}

	internal override void FixupStylesStandards(Browser browser, AspxControlCssClasses controlClasses)
	{
		List<RuleSet> list = controlClasses.ClassReferences[CssClassType.Normal];
		FixupStylesBrokenBySPCss(browser, list);
		Thickness padding = list[1].Style.Padding;
		LeafControl.EnsureExplicitThickness(padding, new Length(0.0, Length.LengthType.Pixel));
		foreach (RuleSet item in list)
		{
			LeafControl.AddImportantStyle(list, item, "background-color", "#ffffff", overwrite: false);
			LeafControl.AddImportantStyle(list, item, "color", "#000000", overwrite: false);
		}
	}

	public override string FormatStylesToOverrideSPDefaultCss(string style)
	{
		if (style == null)
		{
			return null;
		}
		style = BaseControl.AddImportant(style, new string[2] { "background-color", "color" });
		return style;
	}
}
