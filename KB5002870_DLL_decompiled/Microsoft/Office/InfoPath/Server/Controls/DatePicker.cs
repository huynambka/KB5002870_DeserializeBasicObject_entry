using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class DatePicker : TextBox
{
	private ControlField<DatePickerButton> _button;

	internal DatePickerButton Button
	{
		get
		{
			return _button.Get();
		}
		set
		{
			_button.Set(value);
		}
	}

	internal DatePicker(Solution solution, XslElement element)
		: base(solution, element)
	{
		_button = new ControlField<DatePickerButton>();
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
	}

	public override string SerializationTypeName()
	{
		return "DatePicker";
	}

	internal override void RegisterScriptReferences(ScriptIncludes includes, AspxInfoPathControl aspxControl)
	{
		includes.AddFixedReference("DatePicker.js");
		base.RegisterScriptReferences(includes, aspxControl);
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "dtpicker"))
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		DatePicker datePicker = new DatePicker(solution, element);
		XslElement xslElement = (XslElement)element.ChildInstructions[0];
		if (xslElement != null && xslElement.Name.Name == "span")
		{
			ConverterUtils.AddXPathBindingInformation(xslElement, solution, datePicker);
			XslAttribute attribute = element.GetAttribute("title");
			if (attribute != null)
			{
				xslElement.Attributes.Add(attribute);
			}
			LeafControl.ProcessLeafControlProperties(xslElement, datePicker);
		}
		DatePickerButton datePickerButton = new DatePickerButton(solution, element);
		XslElement xslElement2 = datePicker.FindElementForFormatting(xslElement);
		if (xslElement2 != null)
		{
			datePickerButton.PropagetPropertiesFromDatePicker(element, xslElement2);
			datePicker.Button = datePickerButton;
		}
		ConverterUtils.ProcessConditionalFormatting(element, solution, datePicker, currentView);
		ConverterUtils.ProcessConditionalFormatting(element, solution, datePickerButton, currentView);
		ConverterUtils.ProcessFilters(element, solution, datePicker, currentView);
		return datePicker;
	}

	internal override void RegisterPredownloadImages(PredownloadImages images, AspxInfoPathControl aspxControl)
	{
		images.AddImage(ServerFile.DatepickerImage);
		base.RegisterPredownloadImages(images, aspxControl);
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
		if ((Formatting(appliedConditionalFormatting) != null && Formatting(appliedConditionalFormatting).Disable) || IsMobileReadOnly(context, controlViewData, renderContext))
		{
			TextView textView = new TextView();
			textView.Text = GetFormattedValue(context, controlViewData.UnformattedValue);
			control.Controls.Add(textView);
			return;
		}
		string formattedValue = controlViewData.FormattedValue;
		System.Web.UI.MobileControls.TextBox textBox = new System.Web.UI.MobileControls.TextBox();
		textBox.ID = BaseControl.BuildMobileControlId(currentViewPosition, base.SnippetElement.Id);
		textBox.Text = formattedValue.Replace('\n', ' ').Replace('\r', ' ');
		textBox.TextChanged += hostingForm.OnTextBoxChanged;
		control.Controls.Add(textBox);
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		DatePicker datePicker = (DatePicker)control;
		XslElement xslElement = (XslElement)element.ChildInstructions[0];
		if (browser.RootBrowserType == BrowserType.IE)
		{
			writer.WriteStartElement("table", element.LogLocation);
			((AspxHtmlControl)writer.CurrentControl).DontMatchCssByElementName = true;
			string value = "";
			if (element.ParentNode is XslLiteralElement xslLiteralElement && xslLiteralElement.Attributes.Contains("align", ""))
			{
				value = xslLiteralElement.Attributes["align", ""].GetValue();
			}
			string text = ((view.Direction != Direction.RTL) ? "ltr" : "rtl");
			writer.WriteAttributeString("cellspacing", "0px");
			writer.WriteAttributeString("cellpadding", "0px");
			XslAttribute attribute = element.GetAttribute("style", string.Empty);
			if (attribute != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				RuleSet ruleSet = new RuleSet(solution.ConverterLog, ".InfoPath_Generated_Css_{" + attribute.GetValue() + "}");
				if (ruleSet.Style.Declarations.TryGetValue("text-align", out var value2))
				{
					value = value2;
				}
				if (ruleSet.Style.Declarations.TryGetValue("width", out var value3))
				{
					stringBuilder.Append("width:" + value3 + ";");
				}
				stringBuilder.Append("direction:" + text + ";");
				switch (browser.RootBrowserType)
				{
				case BrowserType.Safari:
					stringBuilder.Append("display:inline-block;");
					break;
				case BrowserType.Netscape:
					stringBuilder.Append("display:inline-table;");
					break;
				default:
					stringBuilder.Append("display:inline;");
					break;
				}
				stringBuilder.Append("table-layout:fixed;border:0px none;margin:0px;padding:0px;");
				stringBuilder.Append("vertical-align:bottom;");
				writer.WriteAttributeString("style", stringBuilder.ToString());
			}
			writer.WriteStartElement("tbody", element.LogLocation);
			writer.WriteAttributeString("style", "width:100%;display:inline-table;");
			writer.WriteStartElement("tr", element.LogLocation);
			writer.WriteStartElement("td", element.LogLocation);
			writer.WriteAttributeString("xd:name", SerializationTypeName());
			if (browser.Type == BrowserType.IE7Strict)
			{
				writer.WriteAttributeString("style", "margin:0px;border:0px white solid");
			}
			else
			{
				writer.WriteAttributeString("style", "width:100%;margin:0px;padding:0px;border:0px white solid");
			}
			writer.WriteStartElement("div", element.LogLocation);
			writer.WriteAttributeString("xd:name", SerializationTypeName());
			writer.WriteAttributeString("style", "border:0px white solid;padding:0px;margin:0px");
			writer.WriteInfoPathStartControl("TextBox", element.LogLocation);
			AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
			aspxInfoPathControl.RegisterControl(browser, control);
			ConverterUtils.CopyInfoPathAttributeToProperty(xslElement, writer, "datafmt", "datafmt");
			ConverterUtils.CopyInfoPathAttributeToProperty(xslElement, writer, "datafmt2", "datafmt2");
			ConverterUtils.CopyInfoPathAttributeToProperty(xslElement, writer, "disableEditing", "readonly");
			visitor.VisitAttributes(element.Attributes);
			visitor.VisitAttributes(xslElement.Attributes);
			ConverterUtils.AddStyleInformation(element, writer);
			XslAttribute attribute2 = element.GetAttribute("class");
			if (attribute2 != null)
			{
				if (view.Direction == Direction.RTL)
				{
					attribute2.SetValue("xdTextBoxRTL");
				}
				else
				{
					attribute2.SetValue("xdTextBox");
				}
			}
			XslAttribute attribute3 = element.GetAttribute("style", string.Empty);
			string text2 = attribute3.GetValue();
			if (!string.IsNullOrEmpty(value))
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(text2);
				stringBuilder2.Append(";text-align: ");
				stringBuilder2.Append(value);
				stringBuilder2.Append(";");
				text2 = stringBuilder2.ToString();
			}
			if (attribute3 != null)
			{
				RuleSet ruleSet2 = new RuleSet(solution.ConverterLog, ".InfoPath_Generated_Css_{" + text2 + "}");
				if (ruleSet2.Style.Declarations.ContainsKey("width"))
				{
					ruleSet2.Style.Declarations["width"] = "100%";
					StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
					ruleSet2.Style.Render(stringWriter);
					stringWriter.Flush();
					writer.WriteAttributeString("style", stringWriter.ToString());
				}
			}
			writer.WriteInfoPathEndControl();
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("td", element.LogLocation);
			writer.WriteAttributeString("xd:name", SerializationTypeName());
			writer.WriteAttributeString("style", "width:16px;border:0px;padding:0px;margin:0px;vertical-align:middle;");
			writer.WriteInfoPathStartControl("DatePickerButton", element.LogLocation);
			AspxInfoPathControl aspxInfoPathControl2 = (AspxInfoPathControl)writer.CurrentControl;
			aspxInfoPathControl2.RegisterControl(browser, datePicker.Button);
			XslAttribute attribute4 = xslElement.GetAttribute("tabindex", string.Empty);
			if (attribute4 != null)
			{
				writer.WriteAttributeString("tabindex", attribute4.GetValue());
			}
			writer.WriteInfoPathEndControl();
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndElement();
		}
		else
		{
			writer.WriteInfoPathStartControl("TextBox", element.LogLocation);
			AspxInfoPathControl aspxInfoPathControl3 = (AspxInfoPathControl)writer.CurrentControl;
			aspxInfoPathControl3.RegisterControl(browser, control);
			ConverterUtils.CopyInfoPathAttributeToProperty(xslElement, writer, "datafmt", "datafmt");
			ConverterUtils.CopyInfoPathAttributeToProperty(xslElement, writer, "datafmt2", "datafmt2");
			ConverterUtils.CopyInfoPathAttributeToProperty(xslElement, writer, "disableEditing", "readonly");
			visitor.VisitAttributes(element.Attributes);
			visitor.VisitAttributes(xslElement.Attributes);
			ConverterUtils.AddStyleInformation(element, writer);
			writer.WriteInfoPathEndControl();
			writer.WriteInfoPathStartControl("DatePickerButton", element.LogLocation);
			AspxInfoPathControl aspxInfoPathControl4 = (AspxInfoPathControl)writer.CurrentControl;
			aspxInfoPathControl4.RegisterControl(browser, datePicker.Button);
			writer.WriteInfoPathEndControl();
		}
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		DatePicker datePicker = (DatePicker)control;
		XslElement xslElement = (XslElement)element.ChildInstructions[0];
		writer.WriteStartElement("table", element.LogLocation);
		writer.WriteAttributeString("xd:name", SerializationTypeName());
		((AspxHtmlControl)writer.CurrentControl).DontMatchCssByElementName = true;
		string value = "";
		if (element.ParentNode is XslLiteralElement xslLiteralElement && xslLiteralElement.Attributes.Contains("align", ""))
		{
			value = xslLiteralElement.Attributes["align", ""].GetValue();
		}
		string text = ((view.Direction != Direction.RTL) ? "ltr" : "rtl");
		writer.WriteAttributeString("cellspacing", "0px");
		writer.WriteAttributeString("cellpadding", "0px");
		XslAttribute attribute = element.GetAttribute("style", string.Empty);
		if (attribute != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			RuleSet ruleSet = new RuleSet(solution.ConverterLog, ".InfoPath_Generated_Css_{" + attribute.GetValue() + "}");
			if (ruleSet.Style.Declarations.TryGetValue("text-align", out var value2))
			{
				value = value2;
			}
			if (ruleSet.Style.Declarations.TryGetValue("width", out var value3))
			{
				stringBuilder.Append("width:" + value3 + ";");
			}
			stringBuilder.Append("direction:" + text + ";");
			stringBuilder.Append("display:inline-table;");
			stringBuilder.Append("table-layout:fixed;border:0px none;margin:0px;padding:0px;");
			stringBuilder.Append("vertical-align:bottom;");
			writer.WriteAttributeString("style", stringBuilder.ToString());
		}
		writer.WriteStartElement("tr", element.LogLocation);
		writer.WriteStartElement("td", element.LogLocation);
		writer.WriteAttributeString("xd:name", SerializationTypeName());
		writer.WriteAttributeString("style", "margin:0px;border:0px white solid");
		writer.WriteStartElement("div", element.LogLocation);
		writer.WriteAttributeString("xd:name", SerializationTypeName());
		writer.WriteAttributeString("style", "border:0px white solid;padding:0px;margin:0px");
		writer.WriteInfoPathStartControl("TextBox", element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.CopyInfoPathAttributeToProperty(xslElement, writer, "datafmt", "datafmt");
		ConverterUtils.CopyInfoPathAttributeToProperty(xslElement, writer, "datafmt2", "datafmt2");
		ConverterUtils.CopyInfoPathAttributeToProperty(xslElement, writer, "disableEditing", "readonly");
		visitor.VisitAttributes(element.Attributes);
		visitor.VisitAttributes(xslElement.Attributes);
		ConverterUtils.AddStyleInformation(element, writer);
		XslAttribute attribute2 = element.GetAttribute("class");
		if (attribute2 != null)
		{
			if (view.Direction == Direction.RTL)
			{
				attribute2.SetValue("xdTextBoxRTL");
			}
			else
			{
				attribute2.SetValue("xdTextBox");
			}
		}
		XslAttribute attribute3 = element.GetAttribute("style", string.Empty);
		string text2 = attribute3.GetValue();
		if (!string.IsNullOrEmpty(value))
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(text2);
			stringBuilder2.Append(";text-align: ");
			stringBuilder2.Append(value);
			stringBuilder2.Append(";");
			text2 = stringBuilder2.ToString();
		}
		if (attribute3 != null)
		{
			RuleSet ruleSet2 = new RuleSet(solution.ConverterLog, ".InfoPath_Generated_Css_{" + text2 + "}");
			if (ruleSet2.Style.Declarations.ContainsKey("width"))
			{
				ruleSet2.Style.Declarations["width"] = "100%";
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				ruleSet2.Style.Render(stringWriter);
				stringWriter.Flush();
				writer.WriteAttributeString("style", stringWriter.ToString());
			}
		}
		writer.WriteInfoPathEndControl();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement("td", element.LogLocation);
		writer.WriteAttributeString("xd:name", SerializationTypeName());
		writer.WriteAttributeString("style", "width:16px;border:0px;padding:0px;margin:0px;vertical-align:middle;");
		writer.WriteInfoPathStartControl("DatePickerButton", element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl2 = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl2.RegisterControl(browser, datePicker.Button);
		XslAttribute attribute4 = xslElement.GetAttribute("tabindex", string.Empty);
		if (attribute4 != null)
		{
			writer.WriteAttributeString("tabindex", attribute4.GetValue());
		}
		writer.WriteInfoPathEndControl();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	internal override void FixupWrappingSpanStylesStandards(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		base.FixupWrappingSpanStylesStandards(browser, wrappedClasses, controlClasses);
		wrappedClasses.SetStyle(CssClassType.Normal, "display", "block", base.Solution);
	}
}
