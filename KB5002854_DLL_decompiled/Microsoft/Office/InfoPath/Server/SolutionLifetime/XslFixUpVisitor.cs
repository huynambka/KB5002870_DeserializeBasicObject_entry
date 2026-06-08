using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class XslFixUpVisitor : XslDepthFirstWalkingVisitor
{
	private StringBuilder _outputStringBuilder;

	private XmlWriter _outputXslWriter;

	private XmlNamespaceManager _namespaceManager;

	internal string FixedUpXsl => _outputStringBuilder.ToString();

	internal XslFixUpVisitor()
	{
	}

	internal override void VisitStyleSheet(XslStyleSheet styleSheet)
	{
		_outputStringBuilder = new StringBuilder();
		using (_outputXslWriter = XmlWriter.Create(_outputStringBuilder))
		{
			_namespaceManager = styleSheet.NamespaceManager;
			_outputXslWriter.WriteStartElement("xsl", "stylesheet", "http://www.w3.org/1999/XSL/Transform");
			WriteAttributeHelper("id", styleSheet.Id);
			WriteAttributeHelper("extension-element-prefixes", CreateSpaceSeparatedList(styleSheet.ExtensionElementPrefixes));
			WriteAttributeHelper("exclude-result-prefixes", CreateSpaceSeparatedList(styleSheet.ExcludeResultPrefixes));
			WriteAttributeHelper("version", styleSheet.Version.ToString("#.0", CultureInfo.InvariantCulture));
			WriteNamespacesHelper(_namespaceManager);
			base.VisitStyleSheet(styleSheet);
			_outputXslWriter.WriteEndElement();
		}
		_outputXslWriter = null;
	}

	internal override void VisitTemplate(XslTemplate template)
	{
		_outputXslWriter.WriteStartElement("xsl", "template", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("match", FixUpFunctionName(template.Match, _namespaceManager));
		WriteAttributeHelper("name", template.Name.ToString());
		WriteAttributeHelper("priority", template.Priority.ToString());
		WriteAttributeHelper("mode", template.Mode.ToString());
		base.VisitTemplate(template);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitNamespaceAlias(XslNamespaceAlias namespaceAlias)
	{
		_outputXslWriter.WriteStartElement("xsl", "namespace-alias", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("stylesheet-prefix", namespaceAlias.StylesheetPrefix);
		WriteAttributeHelper("result-prefix", namespaceAlias.ResultPrefix);
		base.VisitNamespaceAlias(namespaceAlias);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitValueOf(XslValueOf valueOf)
	{
		_outputXslWriter.WriteStartElement("xsl", "value-of", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("select", FixUpFunctionName(valueOf.SelectXPath, _namespaceManager));
		WriteAttributeHelper("disable-output-escaping", ConvertBoolToYesNo(valueOf.DisableOutputEscaping));
		base.VisitValueOf(valueOf);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitImport(XslImport import)
	{
		_outputXslWriter.WriteStartElement("xsl", "import", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("href", import.Href.ToString());
		base.VisitImport(import);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitInclude(XslInclude include)
	{
		_outputXslWriter.WriteStartElement("xsl", "include", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("href", include.Href.ToString());
		base.VisitInclude(include);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitStripSpace(XslStripSpace stripSpace)
	{
		_outputXslWriter.WriteStartElement("xsl", "strip-space", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("elements", CreateSpaceSeparatedList(stripSpace.Elements));
		base.VisitStripSpace(stripSpace);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitPreserveSpace(XslPreserveSpace preserveSpace)
	{
		_outputXslWriter.WriteStartElement("xsl", "preserve-space", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("elements", CreateSpaceSeparatedList(preserveSpace.Elements));
		base.VisitPreserveSpace(preserveSpace);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitOutput(XslOutput output)
	{
		_outputXslWriter.WriteStartElement("xsl", "output", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("method", "xml");
		WriteAttributeHelper("version", output.Version);
		WriteAttributeHelper("encoding", output.Encoding);
		WriteAttributeHelper("omit-xml-declaration", ConvertBoolToYesNo(output.OmitXmlDeclaration));
		WriteAttributeHelper("standalone", ConvertBoolToYesNo(output.StandAlone));
		WriteAttributeHelper("doctype-public", output.DocTypePublic);
		WriteAttributeHelper("doctype-system", output.DocTypeSystem);
		WriteAttributeHelper("cdata-section-elements", CreateSpaceSeparatedList(output.CdataSectionElements));
		WriteAttributeHelper("indent", ConvertBoolToYesNo(output.Indent));
		WriteAttributeHelper("media-type", output.MediaType);
		base.VisitOutput(output);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitKey(XslKey key)
	{
		_outputXslWriter.WriteStartElement("xsl", "key", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("name", key.Name.ToString());
		WriteAttributeHelper("match", FixUpFunctionName(key.Match, _namespaceManager));
		WriteAttributeHelper("use", key.Use);
		base.VisitKey(key);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitDecimalFormat(XslDecimalFormat decimalFormat)
	{
		_outputXslWriter.WriteStartElement("xsl", "decimal-format", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("name", decimalFormat.Name.ToString());
		WriteAttributeHelper("decimal-separator", decimalFormat.DecimalSeparator.ToString());
		WriteAttributeHelper("grouping-separator", decimalFormat.GroupingSeperator.ToString());
		WriteAttributeHelper("infinity", decimalFormat.Infinity);
		WriteAttributeHelper("minus-sign", decimalFormat.MinusSign.ToString());
		WriteAttributeHelper("NaN", decimalFormat.NaN);
		WriteAttributeHelper("percent", decimalFormat.Percent.ToString());
		WriteAttributeHelper("per-mille", decimalFormat.PerMille.ToString());
		WriteAttributeHelper("zero-digit", decimalFormat.ZeroDigit.ToString());
		WriteAttributeHelper("digit", decimalFormat.Digit.ToString());
		WriteAttributeHelper("pattern-separator", decimalFormat.PatternSeperator.ToString());
		base.VisitDecimalFormat(decimalFormat);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitCopyOf(XslCopyOf copyOf)
	{
		_outputXslWriter.WriteStartElement("xsl", "copy-of", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("select", FixUpFunctionName(copyOf.SelectXPath, _namespaceManager));
		base.VisitCopyOf(copyOf);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitNumber(XslNumber number)
	{
		_outputXslWriter.WriteStartElement("xsl", "number", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("level", number.Level.ToString());
		WriteAttributeHelper("count", number.Count);
		WriteAttributeHelper("from", number.From);
		WriteAttributeHelper("value", number.Value);
		WriteAttributeHelper("format", number.Format);
		WriteAttributeHelper("lang", number.Lang);
		WriteAttributeHelper("letter-value", number.LetterValue.ToString());
		WriteAttributeHelper("grouping-separator", number.GroupingSeperator.ToString());
		WriteAttributeHelper("grouping-size", number.GroupingSize.ToString(CultureInfo.InvariantCulture));
		base.VisitNumber(number);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitApplyTemplates(XslApplyTemplates applyTemplates)
	{
		_outputXslWriter.WriteStartElement("xsl", "apply-templates", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("select", FixUpFunctionName(applyTemplates.SelectXPath, _namespaceManager));
		WriteAttributeHelper("mode", applyTemplates.Mode.ToString());
		base.VisitApplyTemplates(applyTemplates);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitApplyImports(XslApplyImports applyImports)
	{
		_outputXslWriter.WriteStartElement("xsl", "apply-imports", "http://www.w3.org/1999/XSL/Transform");
		base.VisitApplyImports(applyImports);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitForEach(XslForEach forEach)
	{
		_outputXslWriter.WriteStartElement("xsl", "for-each", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("select", FixUpFunctionName(forEach.SelectXPath, _namespaceManager));
		base.VisitForEach(forEach);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitSort(XslSort sort)
	{
		_outputXslWriter.WriteStartElement("xsl", "sort", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("select", FixUpFunctionName(sort.Select, _namespaceManager));
		WriteAttributeHelper("lang", sort.Lang);
		WriteAttributeHelper("data-type", sort.DataType);
		WriteAttributeHelper("order", (sort.Order == XslSort.SortOrder.Ascending) ? "ascending" : "descending");
		WriteAttributeHelper("case-order", (sort.CaseOrder == XslSort.SortCaseOrder.UpperFirst) ? "upper-first" : "lower-first");
		base.VisitSort(sort);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitIf(XslIf ifElement)
	{
		_outputXslWriter.WriteStartElement("xsl", "if", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("test", FixUpFunctionName(ifElement.Test, _namespaceManager));
		base.VisitIf(ifElement);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitChoose(XslChoose choose)
	{
		_outputXslWriter.WriteStartElement("xsl", "choose", "http://www.w3.org/1999/XSL/Transform");
		base.VisitChoose(choose);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitWhen(XslWhen when)
	{
		_outputXslWriter.WriteStartElement("xsl", "when", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("test", FixUpFunctionName(when.Test, _namespaceManager));
		base.VisitWhen(when);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitOtherwise(XslOtherwise otherwise)
	{
		_outputXslWriter.WriteStartElement("xsl", "otherwise", "http://www.w3.org/1999/XSL/Transform");
		base.VisitOtherwise(otherwise);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitAttributeSet(XslAttributeSet attributeSet)
	{
		_outputXslWriter.WriteStartElement("xsl", "attribute-set", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("name", attributeSet.Name.ToString());
		WriteAttributeHelper("use-attribute-sets", CreateSpaceSeparatedList(attributeSet.AttributeSets));
		base.VisitAttributeSet(attributeSet);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitCallTemplate(XslCallTemplate callTemplate)
	{
		_outputXslWriter.WriteStartElement("xsl", "call-template", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("name", callTemplate.Name.ToString());
		base.VisitCallTemplate(callTemplate);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitWithParam(XslWithParam withParam)
	{
		_outputXslWriter.WriteStartElement("xsl", "with-param", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("name", withParam.Name.ToString());
		WriteAttributeHelper("select", FixUpFunctionName(withParam.Select, _namespaceManager));
		base.VisitWithParam(withParam);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitVariable(XslVariable variable)
	{
		_outputXslWriter.WriteStartElement("xsl", "variable", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("name", variable.Name.ToString());
		WriteAttributeHelper("select", FixUpFunctionName(variable.Select, _namespaceManager));
		base.VisitVariable(variable);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitParam(XslParam param)
	{
		_outputXslWriter.WriteStartElement("xsl", "param", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("name", param.Name.ToString());
		WriteAttributeHelper("select", FixUpFunctionName(param.Select, _namespaceManager));
		base.VisitParam(param);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitText(XslText text)
	{
		if (text.DisableOutputEscaping)
		{
			_outputXslWriter.WriteStartElement("xsl", "text", "http://www.w3.org/1999/XSL/Transform");
			WriteAttributeHelper("disable-output-escaping", "yes");
			_outputXslWriter.WriteString(text.Value);
			base.VisitText(text);
			_outputXslWriter.WriteEndElement();
		}
		else
		{
			_outputXslWriter.WriteString(text.Value);
			base.VisitText(text);
		}
	}

	internal override void VisitProcessingInstruction(XslProcessingInstruction processingInstruction)
	{
		_outputXslWriter.WriteStartElement("xsl", "processing-instruction", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("name", processingInstruction.Name);
		base.VisitProcessingInstruction(processingInstruction);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitElement(XslElement element)
	{
		if (element is XslLiteralElement)
		{
			_outputXslWriter.WriteStartElement(element.Name.Name, element.Name.Namespace);
			List<XslInstruction> list = null;
			foreach (XslInstruction childInstruction in element.ChildInstructions)
			{
				if (childInstruction.InstructionType == XslInstructionType.Attribute && ((XslAttribute)childInstruction).Name.Namespace == "http://www.w3.org/2000/xmlns/")
				{
					if (list == null)
					{
						list = new List<XslInstruction>();
					}
					list.Add(childInstruction);
				}
			}
			if (list != null)
			{
				foreach (XslInstruction item in list)
				{
					element.ChildInstructions.Remove(item);
					element.ChildInstructions.Insert(0, item);
				}
			}
			base.VisitElement(element);
			_outputXslWriter.WriteFullEndElement();
		}
		else
		{
			_outputXslWriter.WriteStartElement("xsl", "element", "http://www.w3.org/1999/XSL/Transform");
			WriteAttributeHelper("name", element.Name.Name);
			WriteAttributeHelper("namespace", element.Name.Namespace);
			WriteAttributeHelper("use-attribute-sets", CreateSpaceSeparatedList(element.UseAttributeSets));
			base.VisitElement(element);
			_outputXslWriter.WriteEndElement();
		}
	}

	internal override void VisitAttribute(XslAttribute attribute)
	{
		XslText xslText = null;
		if (attribute.ChildInstructions.Count == 1)
		{
			xslText = attribute.ChildInstructions[0] as XslText;
		}
		if (xslText != null && attribute.Name.Namespace == "http://www.w3.org/2000/xmlns/")
		{
			string value = xslText.Value;
			string name = attribute.Name.Name;
			WriteNamespacesHelper(name, value);
		}
		else
		{
			_outputXslWriter.WriteStartElement("xsl", "attribute", "http://www.w3.org/1999/XSL/Transform");
			WriteAttributeHelper("name", attribute.Name.Name);
			WriteAttributeHelper("namespace", attribute.Name.Namespace);
			base.VisitAttribute(attribute);
			_outputXslWriter.WriteEndElement();
		}
	}

	internal override void VisitComment(XslComment comment)
	{
		_outputXslWriter.WriteStartElement("xsl", "comment", "http://www.w3.org/1999/XSL/Transform");
		base.VisitComment(comment);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitCopy(XslCopy copy)
	{
		_outputXslWriter.WriteStartElement("xsl", "copy", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("use-attribute-sets", CreateSpaceSeparatedList(copy.UseAttributeSets));
		base.VisitCopy(copy);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitMessage(XslMessage message)
	{
		_outputXslWriter.WriteStartElement("xsl", "message", "http://www.w3.org/1999/XSL/Transform");
		WriteAttributeHelper("terminate", ConvertBoolToYesNo(message.Terminate));
		base.VisitMessage(message);
		_outputXslWriter.WriteEndElement();
	}

	internal override void VisitFallBack(XslFallBack fallBack)
	{
		_outputXslWriter.WriteStartElement("xsl", "fallback", "http://www.w3.org/1999/XSL/Transform");
		base.VisitFallBack(fallBack);
		_outputXslWriter.WriteEndElement();
	}

	private static string CreateSpaceSeparatedList(IList elements)
	{
		StringBuilder stringBuilder = null;
		foreach (object element in elements)
		{
			if (stringBuilder == null)
			{
				stringBuilder = new StringBuilder();
			}
			else
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append(element.ToString());
		}
		return stringBuilder?.ToString();
	}

	private void WriteAttributeHelper(string attributeName, string attributeValue)
	{
		WriteAttributeHelper(attributeName, null, attributeValue);
	}

	private void WriteAttributeHelper(string attributeName, string attributeNameUri, string attributeValue)
	{
		if (!string.IsNullOrEmpty(attributeValue))
		{
			_outputXslWriter.WriteAttributeString(attributeName, attributeNameUri, attributeValue);
		}
	}

	private void WriteNamespacesHelper(XmlNamespaceManager namespaceManager)
	{
		foreach (string item in namespaceManager)
		{
			if (item != "xmlns" && item != "xml")
			{
				string namespaceUri = namespaceManager.LookupNamespace(item);
				WriteNamespacesHelper(item, namespaceUri);
			}
		}
	}

	private void WriteNamespacesHelper(string prefix, string namespaceUri)
	{
		_outputXslWriter.WriteAttributeString("xmlns", prefix, null, namespaceUri);
	}

	private static string FixUpFunctionName(string xPathIn, XmlNamespaceManager namespaceManager)
	{
		string empty = string.Empty;
		try
		{
			return XslXPathFixUpVisitor.Print(XPathParser.ParseXPathExpresion(xPathIn), namespaceManager);
		}
		catch (XPathException)
		{
			return xPathIn;
		}
	}

	private static string ConvertBoolToYesNo(bool yesNo)
	{
		if (!yesNo)
		{
			return "no";
		}
		return "yes";
	}
}
