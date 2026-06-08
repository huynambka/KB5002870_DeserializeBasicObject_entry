using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class XslToAspxVisitor : TemplateWalkingVisitor
{
	private Dictionary<BrowserType, AspxWriter> _writers;

	private AspxWriter _currentWriter;

	private Browser _currentBrowser;

	private Solution _solution;

	private Microsoft.Office.InfoPath.Server.SolutionLifetime.View _currentView;

	private List<BaseControl> _convertableControls;

	private Dictionary<XslElement, BaseControl> _convertedControlMapping;

	internal Dictionary<BrowserType, AspxWriter> Writers => _writers;

	internal Microsoft.Office.InfoPath.Server.SolutionLifetime.View CurrentView => _currentView;

	internal XslToAspxVisitor(Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView)
	{
		_solution = solution;
		_convertedControlMapping = new Dictionary<XslElement, BaseControl>();
		_solution = solution;
		_writers = new Dictionary<BrowserType, AspxWriter>(EnumComparer.IntValue(BrowserType.None));
		_currentView = currentView;
		_convertableControls = ControlsManifest.BuildConvertableInstanceList(solution);
	}

	internal override void VisitStyleSheet(XslStyleSheet styleSheet)
	{
		ParsedXPath xPath = _solution.XPathManager.CreateXPath(styleSheet.RootTemplate.Match, styleSheet.RootTemplate.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedGenericXsl, styleSheet.RootTemplate.LogLocation);
		Microsoft.Office.InfoPath.Server.Controls.View view = new Microsoft.Office.InfoPath.Server.Controls.View(_solution, null);
		_currentView.ViewControl = view;
		view.SnippetElement.SetBindingXPath(xPath, styleSheet.RootTemplate.LogLocation);
		bool isVerificationInProgress = SolutionInformation.IsVerificationInProgress;
		bool isMobileEnabled = _solution.Information.IsMobileEnabled;
		if (isVerificationInProgress)
		{
			VisitStyleSheet(styleSheet, view, Browser.Browsers[BrowserType.None]);
			if (isMobileEnabled)
			{
				VisitStyleSheet(styleSheet, view, Browser.Browsers[BrowserType.Mobile]);
			}
		}
		else
		{
			foreach (Browser value in Browser.Browsers.Values)
			{
				if (isMobileEnabled || value.Type != BrowserType.Mobile)
				{
					VisitStyleSheet(styleSheet, view, value);
				}
			}
		}
		_solution.ConverterLog.SupressNewEntries = false;
	}

	private void VisitStyleSheet(XslStyleSheet styleSheet, Microsoft.Office.InfoPath.Server.Controls.View view, Browser browser)
	{
		_solution.ConverterLog.SupressNewEntries = browser.Type != BrowserType.None;
		_currentBrowser = browser;
		_currentWriter = new AspxWriter();
		_writers.Add(_currentBrowser.Type, _currentWriter);
		_currentWriter.WriteStartDocument(styleSheet.CssStyleSheet, styleSheet.LogLocation);
		_currentWriter.WriteStartElement("html", styleSheet.LogLocation);
		_currentWriter.WriteInfoPathStartControl("View", styleSheet.LogLocation);
		view.SetAspxControl(_currentBrowser.Type, (AspxInfoPathControl)_currentWriter.CurrentControl);
		_currentWriter.WriteInfoPathStartControl("ViewTemplate", styleSheet.LogLocation);
		if (browser.IsStandard)
		{
			view.HookupContainerControlStandards((AspxInfoPathControl)_currentWriter.CurrentControl, browser, view);
		}
		else
		{
			view.HookupContainerControlQuirks((AspxInfoPathControl)_currentWriter.CurrentControl, browser, view, _solution, null);
		}
		base.VisitStyleSheet(styleSheet);
		_currentWriter.WriteInfoPathEndControl();
		_currentWriter.WriteInfoPathEndControl();
		_currentWriter.WriteEndElement();
		_currentWriter.WriteEndDocument();
	}

	internal override void VisitElement(XslElement element)
	{
		BaseControl baseControl = null;
		ControlMatchType controlMatchType = ControlMatchType.Unmatched;
		foreach (BaseControl convertableControl in _convertableControls)
		{
			controlMatchType = convertableControl.DetectControl(element);
			switch (controlMatchType)
			{
			case ControlMatchType.Matched:
				baseControl = convertableControl;
				goto end_IL_002e;
			case ControlMatchType.Ignored:
				goto end_IL_002e;
			}
			continue;
			end_IL_002e:
			break;
		}
		if (baseControl != null)
		{
			BaseControl baseControl2;
			if (_currentBrowser.Type == BrowserType.None)
			{
				baseControl2 = baseControl.CreateControl(element, _currentView, _solution);
				_convertedControlMapping.Add(element, baseControl2);
			}
			else
			{
				baseControl2 = _convertedControlMapping[element];
			}
			if (_currentBrowser.IsStandard)
			{
				baseControl.WriteControlStandards(this, _currentWriter, baseControl2, _currentBrowser, _solution, element, _currentView.ViewControl, base.VisitElement);
			}
			else
			{
				baseControl.WriteControlQuirks(this, _currentWriter, baseControl2, _currentBrowser, _solution, element, _currentView.ViewControl, base.VisitElement);
			}
			return;
		}
		XslAttribute attribute = element.GetAttribute("xctname", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null && controlMatchType != ControlMatchType.Matched)
		{
			RemoveIgnoredAttributesFromIgnoredControl(element);
			if (controlMatchType == ControlMatchType.Unmatched)
			{
				string text = attribute.GetValue().ToLower(CultureInfo.InvariantCulture);
				element.LogLocation.ControlId = ConverterUtils.GetControlId(element);
				switch (text)
				{
				case "inkpicture":
					_solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlInkPicture, ConverterLogLocation.Create(element));
					break;
				case "scrollableregion":
					_solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlScrollableRegion, ConverterLogLocation.Create(element));
					break;
				case "combobox":
				{
					XslElement controlIdElement = ComboBox.GetControlIdElement(element);
					if (controlIdElement != null)
					{
						element.LogLocation.ControlId = ConverterUtils.GetControlId(controlIdElement);
					}
					_solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlComboBox, ConverterLogLocation.Create(element));
					break;
				}
				case "multiselectlistbox":
					_solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlMultipleSelectionListBox, ConverterLogLocation.Create(element));
					break;
				case "layoutregion":
					_solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlLayoutRegion, ConverterLogLocation.Create(element));
					break;
				case "choiceterm":
					_solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlChoiceTerm, ConverterLogLocation.Create(element));
					break;
				case "choicegrouprepeating":
					_solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlRepeatingChoiceGroup, ConverterLogLocation.Create(element));
					break;
				case "choicetermrepeating":
					_solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlRepeatingChoiceTerm, ConverterLogLocation.Create(element));
					break;
				case "bulletedlist":
					_solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlNumberedList, ConverterLogLocation.Create(element));
					break;
				case "numberedlist":
					_solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlBulletedList, ConverterLogLocation.Create(element));
					break;
				case "plainlist":
					_solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlPlainList, ConverterLogLocation.Create(element));
					break;
				case "signatureline":
					_solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlSignatureLine, ConverterLogLocation.Create(element));
					break;
				case "listitem_formatted":
					_solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlListItemFormatted, ConverterLogLocation.Create(element));
					break;
				default:
					_solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlFallback, ConverterLogLocation.Create(element), attribute.GetValue());
					break;
				case "picturebuttonimage":
					break;
				}
			}
		}
		WriteLiteral(element);
	}

	internal void WriteLiteral(XslElement element)
	{
		switch (element.Name.Name)
		{
		case "html":
			if (_currentBrowser.Type == BrowserType.None && element.Attributes.Contains("dir", ""))
			{
				string value2 = element.Attributes["dir", ""].GetValue();
				if (value2.Equals("ltr", StringComparison.OrdinalIgnoreCase))
				{
					_currentView.ViewControl.Direction = Direction.LTR;
				}
				else if (value2.Equals("rtl", StringComparison.OrdinalIgnoreCase))
				{
					_currentView.ViewControl.Direction = Direction.RTL;
				}
			}
			base.VisitElement(element);
			break;
		case "body":
		{
			Dictionary<string, string> bodyAttributes = _currentView.ViewControl.BodyAttributes;
			if (_currentView.OriginalFile.Properties.TryGetValue("lang", out var value) && !bodyAttributes.ContainsKey("lang") && int.TryParse(value.Value, out var result))
			{
				try
				{
					string name = new CultureInfo(result).Name;
					bodyAttributes.Add("lang", name);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1831887984u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Invalid LCID found in view");
					_solution.ConverterLog.Add(ConverterLogId.ConverterXsfInvalidLcid, ConverterLogLocation.Manifest(_currentView.ManifestElement), "manifest.xsf", result, _currentView.OriginalFile.Name);
				}
			}
			CopyAttributesToBody(element, bodyAttributes);
			VisitChildInstructions(element);
			break;
		}
		default:
			_currentWriter.WriteStartElement(element.Name.Name, element.LogLocation);
			base.VisitElement(element);
			_currentWriter.WriteEndElement();
			break;
		case "head":
			break;
		}
	}

	private void CopyAttributesToBody(XslElement element, Dictionary<string, string> currentBodyAttributes)
	{
		StringBuilder stringBuilder = new StringBuilder("<div ");
		foreach (XslAttribute attribute in element.Attributes)
		{
			string text = attribute.GetValue();
			if ((string.Compare(attribute.Name.Name, "scroll", StringComparison.OrdinalIgnoreCase) != 0 || string.Compare(text, "auto", StringComparison.OrdinalIgnoreCase) != 0) && string.Compare(attribute.Name.Name, "background", StringComparison.OrdinalIgnoreCase) != 0)
			{
				if (string.Compare(attribute.Name.Name, "style", StringComparison.OrdinalIgnoreCase) == 0)
				{
					text = text.Trim();
				}
				if (text.IndexOf("\"", StringComparison.Ordinal) >= 0)
				{
					_solution.ConverterLog.Add(ConverterLogId.InvalidHtmlTemplateContainsQuoteInBodyAttribute, ConverterLogLocation.Create(_currentView.OriginalFile.Name, element.LogLocation), _currentView.Name);
				}
				stringBuilder.Append(attribute.Name.Name);
				stringBuilder.Append("=\"");
				stringBuilder.Append(text);
				stringBuilder.Append("\" ");
			}
		}
		stringBuilder.Append("></div>");
		SafeHtml.GetSafeHtmlStandardSecurity(stringBuilder.ToString());
		foreach (XslAttribute attribute2 in element.Attributes)
		{
			if (!string.IsNullOrEmpty(attribute2.Name.Namespace))
			{
				continue;
			}
			string name;
			if ((name = attribute2.Name.Name) != null && name == "background")
			{
				if (!currentBodyAttributes.ContainsKey(attribute2.Name.Name))
				{
					string value = attribute2.GetValue();
					if (InlineImage.CheckImageSafety(value, _solution, _currentView, ConverterLogLocation.Create(element)))
					{
						currentBodyAttributes.Add("background", value);
					}
				}
			}
			else if (!currentBodyAttributes.ContainsKey(attribute2.Name.Name))
			{
				currentBodyAttributes.Add(attribute2.Name.Name, attribute2.GetValue());
			}
		}
	}

	internal override void VisitText(XslText text)
	{
		_currentWriter.WriteString(text.Value, text.LogLocation);
		base.VisitText(text);
	}

	internal override void VisitAttribute(XslAttribute attribute)
	{
		if (attribute != null && (attribute.Name.Namespace.Length == 0 || attribute.Name.Namespace == "http://www.w3.org/1999/xhtml"))
		{
			_currentWriter.WriteAttributeString(attribute.Name.Name, attribute.GetValue());
		}
	}

	internal override void VisitApplyTemplates(XslApplyTemplates applyTemplates)
	{
		if (applyTemplates.MatchingTemplate != null)
		{
			XslAttribute attribute = null;
			for (XmlParsable parentNode = applyTemplates.ParentNode; parentNode != null; parentNode = parentNode.ParentNode)
			{
				if (parentNode is XslLiteralElement xslLiteralElement)
				{
					if (xslLiteralElement.Name.Name == "div")
					{
						XslAttribute attribute2 = xslLiteralElement.GetAttribute("xctname", "http://schemas.microsoft.com/office/infopath/2003");
						if (attribute2 != null)
						{
							attribute = SeekConditionalDisablingStyleAttribute(xslLiteralElement);
						}
					}
					else if (xslLiteralElement.Name.Name == "span" && xslLiteralElement.ParentNode is XslLiteralElement xslLiteralElement2 && xslLiteralElement2.Name.Name == "body")
					{
						attribute = SeekConditionalDisablingStyleAttribute(xslLiteralElement);
						break;
					}
				}
				else if (parentNode is XslTemplate)
				{
					break;
				}
			}
			foreach (XslInstruction childInstruction in applyTemplates.MatchingTemplate.ChildInstructions)
			{
				string xPath = ConverterUtils.StripFilterForParsing(applyTemplates.SelectXPath);
				switch (childInstruction.InstructionType)
				{
				case XslInstructionType.Element:
					TryToCopyXdBindingAttribute(childInstruction, xPath);
					CheckForFilter(childInstruction, applyTemplates);
					AddConditionalFormattingAttribute(childInstruction, attribute);
					break;
				case XslInstructionType.If:
					foreach (XslInstruction childInstruction2 in childInstruction.ChildInstructions)
					{
						TryToCopyXdBindingAttribute(childInstruction2, xPath);
						CheckForFilter(childInstruction, applyTemplates);
						AddConditionalFormattingAttribute(childInstruction2, attribute);
					}
					break;
				}
			}
		}
		base.VisitApplyTemplates(applyTemplates);
	}

	private void CheckForFilter(XslInstruction instruction, XslApplyTemplates applyTemplates)
	{
		if (ConverterUtils.ContainsFilter(applyTemplates.SelectXPath) && !_currentView.RepeatingSectionFilterList.ContainsKey(instruction))
		{
			_currentView.RepeatingSectionFilterList.Add(instruction, ConverterUtils.GetFilterCondition(applyTemplates.SelectXPath, null));
		}
	}

	private static void TryToCopyXdBindingAttribute(XslInstruction instruction, string xPath)
	{
		if (instruction.InstructionType == XslInstructionType.Element)
		{
			XslAttributes attributes = ((XslElement)instruction).Attributes;
			if (!attributes.Contains("binding", "http://schemas.microsoft.com/office/infopath/2003"))
			{
				attributes.Add("binding", "http://schemas.microsoft.com/office/infopath/2003", xPath, instruction.LogLocation);
			}
		}
	}

	private static void AddConditionalFormattingAttribute(XslInstruction instruction, XslAttribute attribute)
	{
		if (attribute != null)
		{
			((XslElement)instruction).Attributes.Add(attribute);
		}
	}

	private static XslAttribute SeekConditionalDisablingStyleAttribute(XslLiteralElement element)
	{
		XslAttribute result = null;
		foreach (XslAttribute attribute in element.Attributes)
		{
			if (!(attribute.Name.ToString() == "style") || attribute.ChildInstructions.Count <= 0)
			{
				continue;
			}
			bool flag = false;
			foreach (XslInstruction childInstruction in attribute.ChildInstructions)
			{
				if (childInstruction is XslIf)
				{
					flag = true;
					break;
				}
				if (!(childInstruction is XslText))
				{
					break;
				}
			}
			if (flag)
			{
				result = attribute;
				break;
			}
		}
		return result;
	}

	private static void RemoveIgnoredAttributesFromIgnoredControl(XslElement element)
	{
		XslAttribute attribute = element.GetAttribute("tabindex");
		if (attribute != null)
		{
			element.Attributes.Remove(attribute);
		}
	}
}
