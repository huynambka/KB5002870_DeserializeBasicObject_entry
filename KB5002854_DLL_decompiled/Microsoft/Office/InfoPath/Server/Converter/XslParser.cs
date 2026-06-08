using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class XslParser
{
	private const int MaxStackDepth = 200;

	private XslParser()
	{
	}

	private static void CheckXmlDepth(XmlReader reader)
	{
		if (reader.Depth > 200)
		{
			throw new XslRecursiveDepthException();
		}
	}

	internal static XslInstruction ParseCharInstruction(XmlReader reader, XmlParsable parentNode)
	{
		CheckXmlDepth(reader);
		if (reader.NodeType == XmlNodeType.Element && reader.NamespaceURI == "http://www.w3.org/1999/XSL/Transform")
		{
			XslInstruction xslInstruction;
			switch (reader.LocalName)
			{
			case "apply-templates":
				xslInstruction = new XslApplyTemplates(parentNode);
				break;
			case "call-template":
				xslInstruction = new XslCallTemplate(parentNode);
				break;
			case "apply-imports":
				xslInstruction = new XslApplyImports(parentNode);
				break;
			case "for-each":
				xslInstruction = new XslForEach(parentNode);
				break;
			case "value-of":
				xslInstruction = new XslValueOf(parentNode);
				break;
			case "copy-of":
				xslInstruction = new XslCopyOf(parentNode);
				break;
			case "number":
				xslInstruction = new XslNumber(parentNode);
				break;
			case "choose":
				xslInstruction = new XslChoose(parentNode);
				break;
			case "if":
				xslInstruction = new XslIf(parentNode);
				break;
			case "text":
				xslInstruction = new XslText(parentNode);
				break;
			case "copy":
				xslInstruction = new XslCopy(parentNode);
				break;
			case "variable":
				xslInstruction = new XslVariable(parentNode);
				break;
			case "message":
				xslInstruction = new XslMessage(parentNode);
				break;
			case "fallback":
				xslInstruction = new XslFallBack(parentNode);
				break;
			default:
				return null;
			}
			xslInstruction?.Parse(reader);
			return xslInstruction;
		}
		return null;
	}

	internal static XslInstruction ParseInstruction(XmlReader reader, XmlParsable parentNode)
	{
		CheckXmlDepth(reader);
		if (reader.NodeType == XmlNodeType.Element && reader.NamespaceURI == "http://www.w3.org/1999/XSL/Transform")
		{
			switch (reader.LocalName)
			{
			case "processing-instruction":
			{
				XslProcessingInstruction xslProcessingInstruction = new XslProcessingInstruction(parentNode);
				xslProcessingInstruction.Parse(reader);
				return xslProcessingInstruction;
			}
			case "comment":
			{
				XslComment xslComment = new XslComment(parentNode);
				xslComment.Parse(reader);
				return xslComment;
			}
			case "element":
			{
				XslElement xslElement = new XslElement(parentNode);
				xslElement.Parse(reader);
				return xslElement;
			}
			case "attribute":
			{
				XslAttribute xslAttribute = new XslAttribute(parentNode);
				xslAttribute.Parse(reader);
				return xslAttribute;
			}
			default:
				return ParseCharInstruction(reader, parentNode);
			}
		}
		return null;
	}

	internal static XslInstruction ParseTemplate(XmlReader reader, XmlParsable parentNode)
	{
		CheckXmlDepth(reader);
		switch (reader.NodeType)
		{
		case XmlNodeType.Element:
		{
			XslInstruction result;
			if ((result = ParseInstruction(reader, parentNode)) != null)
			{
				return result;
			}
			if ((result = ParseResultElementInstruction(reader, parentNode)) != null)
			{
				return result;
			}
			return null;
		}
		case XmlNodeType.Text:
		case XmlNodeType.CDATA:
		{
			XslText xslText = new XslText(parentNode);
			xslText.ParseChild(reader);
			reader.Skip();
			return xslText;
		}
		default:
			return null;
		}
	}

	internal static XslInstruction ParseCharTemplate(XmlReader reader, XmlParsable parentNode)
	{
		CheckXmlDepth(reader);
		switch (reader.NodeType)
		{
		case XmlNodeType.Element:
			return ParseCharInstruction(reader, parentNode);
		case XmlNodeType.Text:
		case XmlNodeType.CDATA:
		{
			XslText xslText = new XslText(parentNode);
			xslText.ParseChild(reader);
			reader.Skip();
			return xslText;
		}
		default:
			return null;
		}
	}

	internal static XslInstruction ParseResultElementInstruction(XmlReader reader, XmlParsable parentNode)
	{
		CheckXmlDepth(reader);
		if (reader.NodeType == XmlNodeType.Element && reader.NamespaceURI != "http://www.w3.org/1999/XSL/Transform")
		{
			XslInstruction xslInstruction = new XslLiteralElement(parentNode);
			xslInstruction.Parse(reader);
			return xslInstruction;
		}
		return null;
	}

	internal static bool ParseYesNo(XmlReader reader, IConverterLogProvider logProvider, bool defaultValue)
	{
		CheckXmlDepth(reader);
		switch (reader.Value)
		{
		case "yes":
			return true;
		case "no":
			return false;
		default:
			logProvider.Log.Add(ConverterLogId.ConverterXslParseUnexpectedYesNo, ConverterLogLocation.Create(logProvider.LogLocation.FileName, reader), reader.Value);
			return defaultValue;
		}
	}

	internal static char ParseChar(XmlReader reader, IConverterLogProvider logProvider, char defaultValue)
	{
		CheckXmlDepth(reader);
		if (reader.Value.Length == 0)
		{
			logProvider.Log.Add(ConverterLogId.ConverterXslParseCharExpectedFoundEmpty, ConverterLogLocation.Create(logProvider.LogLocation.FileName, reader), defaultValue.ToString());
			return defaultValue;
		}
		if (reader.Value.Length > 1)
		{
			logProvider.Log.Add(ConverterLogId.ConverterXslParseCharExpectedFoundMore, ConverterLogLocation.Create(logProvider.LogLocation.FileName, reader));
			return reader.Value[0];
		}
		return reader.Value[0];
	}

	internal static int ParseInt(XmlReader reader, IConverterLogProvider logProvider, int defaultValue)
	{
		CheckXmlDepth(reader);
		if (!int.TryParse(reader.Value, out var result))
		{
			logProvider.Log.Add(ConverterLogId.ConverterXslParseInt32ExpectedFoundElse, ConverterLogLocation.Create(logProvider.LogLocation.FileName, reader), reader.Value);
			return defaultValue;
		}
		return result;
	}

	internal static double ParseDouble(XmlReader reader, IConverterLogProvider logProvider, double defaultValue)
	{
		CheckXmlDepth(reader);
		if (!double.TryParse(reader.Value, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out var result))
		{
			logProvider.Log.Add(ConverterLogId.ConverterXslParseDoubleExpectedFoundElse, ConverterLogLocation.Create(logProvider.LogLocation.FileName, reader), reader.Value, defaultValue);
			return defaultValue;
		}
		return result;
	}

	internal static XmlQualifiedName ParseQualifiedName(XmlReader reader, IConverterLogProvider logProvider)
	{
		CheckXmlDepth(reader);
		return ParseQualifiedName(reader, logProvider, reader.Value);
	}

	internal static XmlQualifiedName ParseQualifiedName(XmlReader reader, IConverterLogProvider logProvider, string qualifiedName)
	{
		CheckXmlDepth(reader);
		string[] array = qualifiedName.Split(new char[1] { ':' }, StringSplitOptions.None);
		if (qualifiedName.Trim().Length == 0 || array.Length == 0)
		{
			logProvider.Log.Add(ConverterLogId.ConverterXslParseInvalidQName, ConverterLogLocation.Create(logProvider.LogLocation.FileName, reader), qualifiedName);
			return null;
		}
		if (array.Length == 1)
		{
			return new XmlQualifiedName(qualifiedName);
		}
		string text = array[0];
		string text2 = array[1];
		if (text.Length == 0 && text2.Length == 0)
		{
			logProvider.Log.Add(ConverterLogId.ConverterXslParseInvalidQName, ConverterLogLocation.Create(logProvider.LogLocation.FileName, reader), qualifiedName);
		}
		else if (array.Length > 2)
		{
			logProvider.Log.Add(ConverterLogId.ConverterXslParseInvalidQNameRecovered, ConverterLogLocation.Create(logProvider.LogLocation.FileName, reader), qualifiedName, text + ":" + text2);
		}
		if (text.Length == 0)
		{
			logProvider.Log.Add(ConverterLogId.ConverterXslParseInvalidQNameRecovered, ConverterLogLocation.Create(logProvider.LogLocation.FileName, reader), qualifiedName, text2);
			return new XmlQualifiedName(text2);
		}
		if (text2.Length == 0)
		{
			logProvider.Log.Add(ConverterLogId.ConverterXslParseInvalidQNameRecovered, ConverterLogLocation.Create(logProvider.LogLocation.FileName, reader), qualifiedName, text);
			return new XmlQualifiedName(text);
		}
		string text3 = reader.LookupNamespace(text);
		if (text3 == null)
		{
			logProvider.Log.Add(ConverterLogId.ConverterXslParseUndeclaredQNameNamespace, ConverterLogLocation.Create(logProvider.LogLocation.FileName, reader), text);
			return new XmlQualifiedName(text2);
		}
		return new XmlQualifiedName(text2, text3);
	}

	internal static XmlQualifiedName CreateQualifiedName(string name, string namespaceUri)
	{
		if (string.IsNullOrEmpty(namespaceUri) || namespaceUri == "http://www.w3.org/1999/xhtml")
		{
			return new XmlQualifiedName(name.ToLowerInvariant(), null);
		}
		return new XmlQualifiedName(name, namespaceUri);
	}
}
