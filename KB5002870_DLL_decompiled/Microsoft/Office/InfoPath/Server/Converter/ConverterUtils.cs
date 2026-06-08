using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class ConverterUtils
{
	private const string SampleData = "sampledata.xml";

	private const string NotExpression = "not(.=$options)";

	private ConverterUtils()
	{
	}

	internal static bool CompareXctName(XslElement element, string xctName)
	{
		XslAttribute attribute = element.GetAttribute("xctname", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			return string.Compare(attribute.GetValue(), xctName, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return false;
	}

	internal static void AddXPathBindingInformation(XslElement element, Solution solution, BaseControl control)
	{
		XslAttribute attribute = element.GetAttribute("binding", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			ParsedXPath xPath = solution.XPathManager.CreateXPath(attribute.GetValue(), element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedGenericXsl, element.LogLocation);
			control.SnippetElement.SetBindingXPath(xPath, element.LogLocation);
		}
	}

	internal static void AddStyleInformation(XslElement element, AspxWriter writer)
	{
		XslAttribute attribute = element.GetAttribute("style");
		if (attribute != null)
		{
			writer.WriteAttributeString("style", attribute.GetValue());
		}
		attribute = element.GetAttribute("class");
		if (attribute != null)
		{
			writer.WriteAttributeString("class", attribute.GetValue());
		}
	}

	internal static void PropogateTextListStyles(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Solution solution)
	{
		string[] array = new string[10] { "background-color", "color", "direction", "font-face", "font-family", "font-size", "font-style", "font-weight", "line-height", "text-decoration" };
		string[] array2 = array;
		foreach (string text in array2)
		{
			AspxControl aspxControl = aspxInfoPathControl;
			bool flag = aspxControl.GetStyleProperty(text) != null;
			if (flag)
			{
				continue;
			}
			while (aspxControl.Parent != null)
			{
				aspxControl = aspxControl.Parent;
				string styleProperty = aspxControl.GetStyleProperty(text);
				flag = ApplyStyle(aspxInfoPathControl, document, solution, text, styleProperty, aspxControl.Attributes);
				if (flag)
				{
					break;
				}
			}
			if (text == "background-color" && !flag)
			{
				aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, solution.ConverterLog, text, "transparent");
				flag = true;
			}
			else
			{
				if (flag)
				{
					continue;
				}
				foreach (RuleSet bodyRuleSet in document.BodyRuleSets)
				{
					if (bodyRuleSet.Style.Declarations.TryGetValue(text, out var value))
					{
						flag = ApplyStyle(aspxInfoPathControl, document, solution, text, value, document.Attributes);
						break;
					}
				}
			}
		}
	}

	private static bool ApplyStyle(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Solution solution, string style, string styleValue, Dictionary<string, string> Attributes)
	{
		if (styleValue != null)
		{
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, solution.ConverterLog, style, styleValue);
			return true;
		}
		if (style == "direction")
		{
			if (styleValue == "rtl")
			{
				aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, solution.ConverterLog, "text-align", "right");
				return true;
			}
			if (Attributes.TryGetValue("dir", out styleValue) && styleValue == "rtl")
			{
				aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, solution.ConverterLog, "text-align", "right");
				return true;
			}
		}
		return false;
	}

	internal static Direction GetDirectionStyle(XslElement element, Solution solution)
	{
		Direction result = Direction.Inherit;
		if (element != null)
		{
			XslAttribute attribute = element.GetAttribute("style", string.Empty);
			if (attribute != null)
			{
				RuleSet ruleSet = new RuleSet(solution.ConverterLog, ".InfoPath_Generated_Css_{" + attribute.GetValue() + "}");
				if (ruleSet.Style.Declarations.TryGetValue("direction", out var value))
				{
					if (value.Equals("rtl", StringComparison.OrdinalIgnoreCase))
					{
						result = Direction.RTL;
					}
					else if (value.Equals("ltr", StringComparison.OrdinalIgnoreCase))
					{
						result = Direction.LTR;
					}
				}
			}
		}
		return result;
	}

	internal static string GetControlId(XslElement element)
	{
		XslAttribute attribute = element.GetAttribute("ctrlid", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			return attribute.GetValue();
		}
		return string.Empty;
	}

	internal static void CopyInfoPathAttributeToProperty(XslElement element, AspxWriter writer, string attributeName, string propertyName)
	{
		XslAttribute attribute = element.GetAttribute(attributeName, "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			writer.WriteAttributeString(propertyName, attribute.GetValue());
		}
	}

	internal static AspxInfoPathControl FindParentInfoPathControl(AspxControl control)
	{
		for (AspxControl parent = control.Parent; parent != null; parent = parent.Parent)
		{
			if (parent is AspxInfoPathControl result)
			{
				return result;
			}
		}
		return null;
	}

	private static bool CreateConditionalFormatting(Solution solution, XslElement element, List<ConditionalFormattingCollection> conditionalFormattingList, string condition, bool disable, string disableXmlToEdit, string formatting, BaseControl control, int conditionalFormattingIndex, bool allowDuplicates)
	{
		ParsedXPath condition2 = solution.XPathManager.CreateXPath(condition, element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedConditionalFormatting, ConverterLogLocation.Create(element));
		ConditionalFormattingCollection container = new ConditionalFormattingCollection(condition2, formatting, disable, disableXmlToEdit, control, solution, conditionalFormattingIndex);
		return ConditionalFormattingCollection.AddConditionalFormattingToList(conditionalFormattingList, container, allowDuplicates);
	}

	internal static bool RepeatingControlMatchesDisabling(string disable, string match)
	{
		if (match.Contains(":"))
		{
			int num = match.IndexOf(':');
			match = match.Substring(num + 1, match.Length - num - 1);
		}
		if (disable.StartsWith("msos-x", StringComparison.OrdinalIgnoreCase) && disable.EndsWith("editing:disabled;", StringComparison.OrdinalIgnoreCase))
		{
			int num2 = disable.IndexOf('-', 5);
			int num3 = disable.IndexOf('_');
			disable = disable.Substring(num2 + 1, num3 - num2 - 1);
			return disable == match;
		}
		return false;
	}

	internal static string GetXmlToEditNameFromDisableString(string disable)
	{
		if (disable.StartsWith("msos-x", StringComparison.OrdinalIgnoreCase) && disable.EndsWith("editing:disabled;", StringComparison.OrdinalIgnoreCase))
		{
			int num = disable.IndexOf('-', 5);
			int num2 = disable.LastIndexOf('-');
			return disable.Substring(num + 1, num2 - num - 1);
		}
		return null;
	}

	internal static bool HandleRepeatingControlConditionalDisabling(XslElement element, List<ConditionalFormattingCollection> list, Solution solution, BaseControl control, int conditionalFormattingIndex)
	{
		foreach (XslAttribute attribute in element.Attributes)
		{
			if (!(attribute.Name.Name == "style") || attribute.ChildInstructions.Count <= 0)
			{
				continue;
			}
			foreach (XslInstruction childInstruction in attribute.ChildInstructions)
			{
				if (childInstruction is XslIf xslIf)
				{
					string xmlToEditNameFromDisableString = GetXmlToEditNameFromDisableString(((XslText)childInstruction.ChildInstructions[0]).Value);
					if (xmlToEditNameFromDisableString != null)
					{
						return CreateConditionalFormatting(solution, element, list, xslIf.Test, disable: true, xmlToEditNameFromDisableString, null, control, conditionalFormattingIndex, allowDuplicates: true);
					}
				}
			}
		}
		return false;
	}

	internal static void ProcessConditionalFormatting(XslElement element, Solution solution, BaseControl control, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		List<ConditionalFormattingCollection> list = null;
		int elementConditionalFormatting = 0;
		XslInstruction forEach = null;
		XslInstruction repeatingTableSpan = null;
		if (element == null)
		{
			return;
		}
		list = new List<ConditionalFormattingCollection>();
		if (element.Name.Name == "div" && (control is DatePicker || control is DatePickerButton))
		{
			if (element.ChildInstructions.Count == 0 || !(element.ChildInstructions[0] is XslElement))
			{
				solution.ConverterLog.Add(ConverterLogId.InvalidDatePickerFormat, ConverterLogLocation.Create(control));
			}
			element = (XslElement)element.ChildInstructions[0];
		}
		if (element.Name.Name == "table")
		{
			ConfigureTableAttribute(out forEach, ref element, ref repeatingTableSpan, solution, control, list, ref elementConditionalFormatting);
		}
		ProcessStyleAttribute(element, solution, control, list, ref elementConditionalFormatting);
		foreach (XslInstruction childInstruction in element.ChildInstructions)
		{
			ProcessXSLChoose(childInstruction, element, solution, control, list, ref elementConditionalFormatting);
		}
		if (element.ParentNode is XslTemplate || (element.ParentNode is XslIf && element.ParentNode.ParentNode is XslTemplate) || forEach != null)
		{
			CheckForSectionalDisablingIssues(forEach, element, repeatingTableSpan, solution, control, list, ref elementConditionalFormatting);
		}
		if (list.Count > 0)
		{
			control.FormattingListIndex = view.ConditionalFormattings.ConditionalFormattingCollection.Count;
			view.ConditionalFormattings.ConditionalFormattingCollection.Add(list);
			control.ConditionalFormattings = list;
		}
	}

	private static void FindXSLChoose(XslChoose xslchoose, XslElement element, Solution solution, BaseControl control, List<ConditionalFormattingCollection> ConditionalFormattingList, ref int elementConditionalFormatting)
	{
		foreach (XslWhen condition in xslchoose.Conditions)
		{
			if (condition.Test.Contains("function-available") || condition.Test.Contains("xdXDocument:GetNamedNodeProperty"))
			{
				continue;
			}
			if (condition.ChildInstructions.Count > 0 || condition.Attributes.Count > 0)
			{
				XslInstruction xslInstruction = condition.ChildInstructions[0];
				XslAttribute xslAttribute = xslInstruction as XslAttribute;
				if (xslAttribute != null && (xslAttribute.Name.Name.Equals("style") || xslAttribute.Name.Name.Equals("contentEditable")))
				{
					continue;
				}
				if (xslInstruction.ChildInstructions.Count == 0 || (xslInstruction.Attributes.Count == 0 && xslAttribute != null && !xslAttribute.Name.Name.Equals("contenteditable")))
				{
					string value;
					if (xslInstruction is XslText xslText)
					{
						value = xslText.Value;
					}
					else
					{
						if (xslAttribute == null)
						{
							continue;
						}
						value = xslAttribute.GetValue();
					}
					if (CreateConditionalFormatting(solution, element, ConditionalFormattingList, condition.Test, disable: false, null, value, control, elementConditionalFormatting, allowDuplicates: false))
					{
						elementConditionalFormatting++;
					}
				}
				else
				{
					XslAttribute xslAttribute2 = ((xslAttribute == null || !xslAttribute.Name.Name.Equals("contenteditable")) ? xslAttribute.GetAttribute("contentEditable") : xslAttribute);
					string value2 = xslAttribute2.GetValue();
					if (CreateConditionalFormatting(disable: (!(element.Name.Name == "select") && !(element.Name.Name == "input")) ? (value2 == "false") : (value2 == "true"), solution: solution, element: element, conditionalFormattingList: ConditionalFormattingList, condition: condition.Test, disableXmlToEdit: null, formatting: null, control: control, conditionalFormattingIndex: elementConditionalFormatting, allowDuplicates: false))
					{
						elementConditionalFormatting++;
					}
				}
			}
			else
			{
				CreateConditionalFormatting(solution, element, ConditionalFormattingList, condition.Test, disable: false, null, null, control, -1, allowDuplicates: false);
			}
		}
	}

	private static void ProcessXSLChoose(XslInstruction instruction, XslElement element, Solution solution, BaseControl control, List<ConditionalFormattingCollection> ConditionalFormattingList, ref int elementConditionalFormatting)
	{
		XslInstruction xslInstruction = instruction;
		XslIf xslIf = instruction as XslIf;
		if (instruction.ChildInstructions.Count > 0 && xslIf != null && xslIf.Test.StartsWith("function-available", StringComparison.Ordinal))
		{
			xslInstruction = instruction.ChildInstructions[0];
		}
		if (!(xslInstruction is XslChoose xslChoose))
		{
			return;
		}
		int num = 0;
		foreach (XslWhen condition2 in xslChoose.Conditions)
		{
			if (condition2.Test.Contains("xdXDocument:GetNamedNodeProperty"))
			{
				continue;
			}
			if (condition2.ChildInstructions.Count > 0)
			{
				XslInstruction xslInstruction2 = condition2.ChildInstructions[0];
				if (xslInstruction2.ChildInstructions.Count > 0 && xslInstruction2.ChildInstructions[0] is XslText)
				{
					XslText xslText = (XslText)xslInstruction2.ChildInstructions[0];
					bool flag = ((!(element.Name.Name == "select") && !(element.Name.Name == "input") && !(element.Name.Name == "img") && !(control is MultiSelectListBoxCollection) && !(control is PictureButton)) ? ((!(element.Name.Name == "object") && !(control is HyperlinkBox)) ? (xslText.Value == "false") : (xslText.Value == "yes")) : (xslText.Value == "true"));
					ParsedXPath condition = solution.XPathManager.CreateXPath(condition2.Test, element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedConditionalFormatting, ConverterLogLocation.Create(element));
					if (!ConditionalFormattingCollection.UpdateConditionalFormatting(condition, flag, ConditionalFormattingList, num, replicateRichClientBug: false, allowDuplicates: false) && CreateConditionalFormatting(solution, element, ConditionalFormattingList, condition2.Test, flag, null, null, control, elementConditionalFormatting, allowDuplicates: false))
					{
						elementConditionalFormatting++;
					}
				}
			}
			num++;
		}
	}

	private static void CheckForConditionalDisabling(XmlParsable parent, XslInstruction forEach, ref XslInstruction repeatingTableSpan, Solution solution, BaseControl control, List<ConditionalFormattingCollection> ConditionalFormattingList, ref int elementConditionalFormatting)
	{
		while (parent != null)
		{
			if (parent is XslLiteralElement xslLiteralElement)
			{
				XslElement xslElement = parent as XslElement;
				string selectXPath = ((XslForEach)forEach).SelectXPath;
				if (xslLiteralElement.Name.Name == "div")
				{
					XslAttribute attribute = xslLiteralElement.GetAttribute("xctname", "http://schemas.microsoft.com/office/infopath/2003");
					if (attribute != null && HandleRepeatingControlConditionalDisabling(xslElement, ConditionalFormattingList, solution, control, elementConditionalFormatting))
					{
						repeatingTableSpan = xslElement;
						elementConditionalFormatting++;
					}
				}
				else if (xslElement.Name.Name == "span")
				{
					XmlParsable parentNode = parent.ParentNode;
					if (parentNode is XslLiteralElement xslLiteralElement2 && xslLiteralElement2.Name.Name == "body")
					{
						string[] array = selectXPath.Split('/');
						selectXPath = array[array.Length - 1];
						int num = selectXPath.IndexOf(':');
						if (num != -1)
						{
							selectXPath = selectXPath.Substring(num + 1, selectXPath.Length - num - 1);
						}
						if (HandleRepeatingControlConditionalDisabling(xslElement, ConditionalFormattingList, solution, control, elementConditionalFormatting))
						{
							repeatingTableSpan = xslElement;
							elementConditionalFormatting++;
						}
						break;
					}
				}
				else if (parent is XslTemplate)
				{
					break;
				}
			}
			parent = parent.ParentNode;
		}
	}

	private static void CheckForSectionalDisablingIssues(XslInstruction forEach, XslElement element, XslInstruction repeatingTableSpan, Solution solution, BaseControl control, List<ConditionalFormattingCollection> ConditionalFormattingList, ref int elementConditionalFormatting)
	{
		XslTemplate xslTemplate = null;
		XslInstruction xslInstruction = element;
		if (element.ParentNode is XslIf && forEach == null)
		{
			xslTemplate = (XslTemplate)element.ParentNode.ParentNode;
		}
		else if (forEach == null)
		{
			xslTemplate = (XslTemplate)element.ParentNode;
		}
		if (xslTemplate == null)
		{
			xslInstruction = repeatingTableSpan;
		}
		if (xslInstruction == null)
		{
			return;
		}
		foreach (XslAttribute attribute in xslInstruction.Attributes)
		{
			if (!(attribute.Name.Name == "style"))
			{
				continue;
			}
			foreach (XslInstruction childInstruction in attribute.ChildInstructions)
			{
				int num = 0;
				if (!(childInstruction is XslIf xslIf))
				{
					continue;
				}
				string value = ((XslText)childInstruction.ChildInstructions[0]).Value;
				ParsedXPath condition = solution.XPathManager.CreateXPath(xslIf.Test, element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedConditionalFormatting, ConverterLogLocation.Create(element));
				value = GetXmlToEditNameFromDisableString(value);
				if (value != null && !ConditionalFormattingCollection.UpdateConditionalFormatting(condition, conditionalDisability: true, ConditionalFormattingList, num, replicateRichClientBug: true, allowDuplicates: true))
				{
					if (CreateConditionalFormatting(solution, element, ConditionalFormattingList, xslIf.Test, disable: true, value, null, control, elementConditionalFormatting, allowDuplicates: true))
					{
						elementConditionalFormatting++;
					}
					num++;
				}
			}
		}
	}

	private static void ConfigureTableAttribute(out XslInstruction forEach, ref XslElement element, ref XslInstruction repeatingTableSpan, Solution solution, BaseControl control, List<ConditionalFormattingCollection> ConditionalFormattingList, ref int elementConditionalFormatting)
	{
		forEach = null;
		foreach (XslInstruction childInstruction in element.ChildInstructions)
		{
			if (childInstruction is XslLiteralElement xslLiteralElement && xslLiteralElement.Name.Name == "tbody" && childInstruction.ChildInstructions.Count > 0)
			{
				forEach = RepeatingTableXslVisitor.GetForEachFromTBody(childInstruction);
				if (forEach != null)
				{
					break;
				}
			}
		}
		if (forEach == null)
		{
			return;
		}
		CheckForConditionalDisabling(element.ParentNode, forEach, ref repeatingTableSpan, solution, control, ConditionalFormattingList, ref elementConditionalFormatting);
		XslInstruction xslInstruction = forEach.ChildInstructions[0];
		XslIf xslIf = xslInstruction as XslIf;
		_ = (XslLiteralElement)xslInstruction.ChildInstructions[0];
		if (xslIf != null)
		{
			XslText xslText = new XslText(xslInstruction);
			xslText.Value = "DISPLAY: none";
			string condition = "not(" + xslIf.Test + ")";
			if (CreateConditionalFormatting(solution, element, ConditionalFormattingList, condition, disable: false, null, xslText.Value, control, elementConditionalFormatting, allowDuplicates: false))
			{
				elementConditionalFormatting++;
			}
			{
				foreach (XslInstruction childInstruction2 in xslInstruction.ChildInstructions)
				{
					if (childInstruction2 is XslLiteralElement xslLiteralElement2 && xslLiteralElement2.Name.Name == "tr")
					{
						element = (XslElement)childInstruction2;
					}
				}
				return;
			}
		}
		element = (XslElement)xslInstruction;
	}

	private static void ProcessStyleAttribute(XslElement element, Solution solution, BaseControl control, List<ConditionalFormattingCollection> ConditionalFormattingList, ref int elementConditionalFormatting)
	{
		XslInstruction xslInstruction = null;
		int num = 1;
		xslInstruction = element.GetAttribute("style", string.Empty);
		while (xslInstruction != null && xslInstruction.ChildInstructions.Count == 1 && xslInstruction.ChildInstructions[0] is XslText)
		{
			XslAttribute attribute = element.GetAttribute("style", string.Empty, num++);
			if (attribute != null)
			{
				xslInstruction = attribute;
				continue;
			}
			xslInstruction = null;
			break;
		}
		if (element.ChildInstructions.Count > 0 && element.ChildInstructions[0] is XslIf && (element.ChildInstructions[0] as XslIf).Test.StartsWith("function-available", StringComparison.Ordinal))
		{
			foreach (XslAttribute attribute2 in element.ChildInstructions[0].Attributes)
			{
				if (attribute2.Name.Name == "style")
				{
					xslInstruction = attribute2;
					break;
				}
			}
			if (xslInstruction == null)
			{
				xslInstruction = element.ChildInstructions[0];
			}
		}
		if (xslInstruction == null)
		{
			xslInstruction = element;
		}
		if (element.ParentNode is XslIf && !(control is LeafControl))
		{
			string condition = "not(" + (element.ParentNode as XslIf).Test + ")";
			string formatting = "DISPLAY: none";
			if (CreateConditionalFormatting(solution, element, ConditionalFormattingList, condition, disable: false, null, formatting, control, elementConditionalFormatting, allowDuplicates: false))
			{
				elementConditionalFormatting++;
			}
		}
		if (xslInstruction == element)
		{
			return;
		}
		foreach (XslInstruction childInstruction in xslInstruction.ChildInstructions)
		{
			if (childInstruction is XslChoose xslchoose)
			{
				FindXSLChoose(xslchoose, element, solution, control, ConditionalFormattingList, ref elementConditionalFormatting);
			}
		}
	}

	internal static void ProcessFilters(XslElement element, Solution solution, BaseControl control, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		if (element == null)
		{
			return;
		}
		view.Filters.XmlNamespaceManager = element.NamespaceManager;
		if (element.ParentNode is XslTemplate && ((XslTemplate)element.ParentNode).Mode != null)
		{
			if (view.RepeatingSectionFilterList.TryGetValue(element, out var value))
			{
				control.HasFilters = true;
				if (control.SnippetElement.BindingXPath != null)
				{
					control.SelectSourceField = control.SnippetElement.BindingXPath.ExpressionString.Substring(control.SnippetElement.BindingXPath.ExpressionString.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1);
					control.FilterCondition = value;
					control.FilterExpression = solution.XPathManager.CreateXPath(control.FilterCondition, element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedGenericXsl, element.LogLocation);
					CreateDependentMap(control, view);
				}
			}
			return;
		}
		if (control is MultiSelectListBoxCollection)
		{
			bool flag = false;
			foreach (XslInstruction childInstruction in element.ChildInstructions)
			{
				if (childInstruction is XslVariable)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
		}
		foreach (XslInstruction childInstruction2 in element.ChildInstructions)
		{
			if (childInstruction2 != null && !SkipRepeatingTableHeader(control, childInstruction2))
			{
				ProcessInstruction(childInstruction2, solution, control, view, element, lookForOptions: false);
				if (control.HasFilters)
				{
					break;
				}
			}
		}
	}

	private static bool SkipRepeatingTableHeader(BaseControl control, XslInstruction child)
	{
		if (control is RepeatingTable)
		{
			List<XslAttribute>.Enumerator enumerator = child.Attributes.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (string.Equals(enumerator.Current.GetValue(), "xdTableHeader", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static string GetPredicateExpressionFromXslCopyOf(XslInstruction xslInstruction)
	{
		if (xslInstruction.ParentNode is XslLiteralElement xslLiteralElement)
		{
			foreach (XslInstruction childInstruction in xslLiteralElement.ChildInstructions)
			{
				if (!(childInstruction is XslVariable xslVariable))
				{
					continue;
				}
				foreach (XslInstruction childInstruction2 in xslVariable.ChildInstructions)
				{
					if (childInstruction2 is XslCopyOf xslCopyOf)
					{
						return xslCopyOf.SelectXPath;
					}
				}
			}
		}
		return string.Empty;
	}

	private static string GetPredicateExpressionFromXslCopyOfForBaseList(XslInstruction xslInstruction)
	{
		if (xslInstruction.ParentNode is XslWhen xslWhen)
		{
			foreach (XslInstruction childInstruction in xslWhen.ChildInstructions)
			{
				if (!(childInstruction is XslVariable xslVariable) || !string.Equals(xslVariable.Name.Name, "items", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				foreach (XslInstruction childInstruction2 in xslVariable.ChildInstructions)
				{
					if (childInstruction2 is XslCopyOf xslCopyOf)
					{
						return xslCopyOf.SelectXPath;
					}
				}
			}
		}
		return string.Empty;
	}

	internal static void ProcessInstruction(XslInstruction element, Solution solution, BaseControl control, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, XslElement baseElement, bool lookForOptions)
	{
		string text = null;
		if (element is XslForEach)
		{
			text = ((XslForEach)element).SelectXPath;
		}
		else if (element is XslApplyTemplates)
		{
			text = ((XslApplyTemplates)element).SelectXPath;
		}
		if (text != null)
		{
			if (control is MultiSelectListBoxCollection && ((MultiSelectListBoxCollection)control).IsUnique)
			{
				text = GetPredicateExpressionFromXslCopyOf(element);
			}
			else if (control is BaseList && ((BaseList)control).IsUnique)
			{
				text = GetPredicateExpressionFromXslCopyOfForBaseList(element);
			}
			if (!text.Contains("not(.=$options)") && ContainsFilter(text))
			{
				string text2 = StripFilterForParsing(text);
				ParsedXPath sourceField = null;
				control.FilterCondition = GetFilterCondition(text, out sourceField, solution, baseElement, control);
				if (sourceField != null)
				{
					control.FilterSourceField = sourceField;
				}
				control.FilterExpression = solution.XPathManager.CreateXPath(control.FilterCondition, element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedGenericXsl, element.LogLocation);
				control.IsFilterAuxDom = (text2.Contains("xdXDocument:GetDOM") ? true : false);
				if (control.IsFilterAuxDom)
				{
					string text3 = text2.Substring(0, text2.IndexOf("/", StringComparison.OrdinalIgnoreCase));
					ParsedXPath parsedXPath = solution.XPathManager.CreateXPath(text3, element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedGenericXsl, element.LogLocation);
					if (parsedXPath != null)
					{
						text3 = ParsedXPath.GetDom(parsedXPath, shouldNotBeRelative: true);
					}
					control.AuxDomName = text3;
				}
				control.SelectSourceField = text2.Substring(text2.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1);
				control.HasFilters = EvaluateFilterForRuntimeFailure(solution, control, baseElement);
			}
			CreateDependentMap(control, view);
			return;
		}
		if (element is XslChoose)
		{
			foreach (XslWhen condition in ((XslChoose)element).Conditions)
			{
				ProcessInstruction(condition, solution, control, view, baseElement, lookForOptions);
				if (control.HasFilters)
				{
					return;
				}
			}
		}
		ParseMultipleElement(element, solution, control, view, baseElement, lookForOptions);
	}

	private static bool EvaluateFilterForRuntimeFailure(Solution solution, BaseControl control, XslElement element)
	{
		Dictionary<string, SolutionFile>.Enumerator enumerator = solution.Files.GetEnumerator();
		if (control.IsFilterAuxDom)
		{
			solution.ConverterLog.Add(ConverterLogId.PossibleUnsupportedFilterOnServer, ConverterLogLocation.Create(element));
			return true;
		}
		while (enumerator.MoveNext())
		{
			if (!("sampledata.xml" == enumerator.Current.Key.ToLower(CultureInfo.CurrentCulture)))
			{
				continue;
			}
			using Stream inStream = enumerator.Current.Value.ReadFile();
			SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
			safeXmlDocument.PreserveWhitespace = true;
			safeXmlDocument.SafeLoad(inStream);
			bool flag = false;
			XPathNavigator xPathNavigator = safeXmlDocument.CreateNavigator().SelectSingleNode("/", control.FilterExpression.NamespaceManager);
			if (xPathNavigator != null)
			{
				XPathExpression expression = control.FilterExpression.GetExpression(xPathNavigator, ProcessorObject.ExecutionMode.Xsl);
				if (expression == null)
				{
					return false;
				}
				try
				{
					xPathNavigator.Evaluate(expression);
				}
				catch (Microsoft.Office.InfoPath.Server.XPath.XPathException)
				{
					flag = true;
				}
				catch (ArgumentException)
				{
					flag = true;
				}
				if (flag)
				{
					solution.ConverterLog.Add(ConverterLogId.UnsupportedFilterOnServer, ConverterLogLocation.Create(element));
					return false;
				}
			}
		}
		return true;
	}

	private static string ParseMultipleElement(XslInstruction element, Solution solution, BaseControl control, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, XslElement baseElement, bool lookForOptions)
	{
		bool flag = element is XslValueOf;
		if (element is XslLiteralElement || element != null || element is XslWhen || element is XslAttribute || element is XslIf || flag)
		{
			CreateDependentMap(control, view);
			if (lookForOptions && flag)
			{
				return ((XslValueOf)element).SelectXPath;
			}
			foreach (XslInstruction childInstruction in element.ChildInstructions)
			{
				ProcessInstruction(childInstruction, solution, control, view, baseElement, lookForOptions);
				if (control.HasFilters)
				{
					break;
				}
			}
		}
		return string.Empty;
	}

	internal static string StripFilterForParsing(string data)
	{
		if (ContainsFilter(data))
		{
			int num = data.IndexOf("[", StringComparison.OrdinalIgnoreCase);
			if (num > 0)
			{
				int num2 = data.IndexOf("]", StringComparison.OrdinalIgnoreCase);
				if (num2 <= 0)
				{
					return string.Empty;
				}
				return data.Substring(0, num).Trim();
			}
		}
		return data;
	}

	internal static string GetFilterCondition(string data, BaseControl control)
	{
		if (ContainsFilter(data))
		{
			int num = data.IndexOf("[", StringComparison.OrdinalIgnoreCase);
			if (num > 0)
			{
				int num2 = data.LastIndexOf("]", StringComparison.OrdinalIgnoreCase);
				string text = data.Substring(num + 1, num2 - num - 1);
				if (control != null && (control is BaseList || control is MultiSelectListBoxCollection))
				{
					return text;
				}
				return Filters.ParseRepeatingControlFilter(text);
			}
		}
		return data;
	}

	internal static string GetFilterCondition(string data, out ParsedXPath sourceField, Solution solution, XslElement element, BaseControl control)
	{
		sourceField = null;
		if (ContainsFilter(data))
		{
			int num = data.IndexOf("[", StringComparison.OrdinalIgnoreCase);
			if (num > 0)
			{
				sourceField = solution.XPathManager.CreateXPath(data.Substring(0, num), element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedGenericXsl, element.LogLocation);
				return GetFilterCondition(data, control);
			}
		}
		return data;
	}

	internal static bool ContainsFilter(string expression)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool result = false;
		if (expression != null)
		{
			for (int i = 0; i < expression.Length; i++)
			{
				switch (expression[i])
				{
				case '\'':
					if (flag)
					{
						flag = false;
					}
					else if (!flag2)
					{
						flag = true;
					}
					break;
				case '"':
					if (flag2)
					{
						flag2 = false;
					}
					else if (!flag)
					{
						flag2 = true;
					}
					break;
				case '[':
					if (!flag && !flag2)
					{
						flag3 = true;
					}
					break;
				case ']':
					if (!flag && !flag2)
					{
						result = true;
					}
					break;
				}
			}
		}
		if (flag3)
		{
			return result;
		}
		return false;
	}

	private static void CreateDependentMap(BaseControl control, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		if (!view.Filters.ControlList.Contains(control))
		{
			view.Filters.ControlList.Add(control);
		}
	}
}
