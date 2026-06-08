using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class XmlReaderUtils
{
	public static void ReadNext(XmlReader reader)
	{
		ReadNext(reader, ignoreWhiteSpace: true);
	}

	public static void ReadNext(XmlReader reader, bool ignoreWhiteSpace)
	{
		if (!reader.Read())
		{
			throw new CompliancePolicyParserException("End of stream reached", reader);
		}
		while (ignoreWhiteSpace && reader.NodeType == XmlNodeType.Whitespace)
		{
			if (!reader.Read())
			{
				throw new CompliancePolicyParserException("End of stream reached", reader);
			}
		}
	}

	public static void Skip(XmlReader reader)
	{
		reader.Skip();
		while (reader.NodeType == XmlNodeType.Whitespace)
		{
			if (!reader.Read())
			{
				throw new CompliancePolicyParserException("End of stream reached", reader);
			}
		}
	}

	public static void VerifyEndTag(XmlReader reader, string tagName)
	{
		if (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals(tagName))
		{
			throw new CompliancePolicyParserException($"End tag not found '{tagName}'");
		}
	}

	public static void VerifyTag(XmlReader reader, string tagName)
	{
		if (reader.NodeType != XmlNodeType.Element || !reader.Name.Equals(tagName))
		{
			throw new CompliancePolicyParserException($"Tag not found '{tagName}'");
		}
	}

	public static bool IsTag(XmlReader reader, string tagName)
	{
		if (reader.NodeType != XmlNodeType.Element || !reader.Name.Equals(tagName))
		{
			return false;
		}
		return true;
	}

	public static bool IsEndTag(XmlReader reader, string tagName)
	{
		if (reader.NodeType == XmlNodeType.EndElement)
		{
			return reader.Name.Equals(tagName);
		}
		return false;
	}

	public static void VerifyNotEmptyTag(XmlReader reader)
	{
		if (reader.IsEmptyElement)
		{
			throw new CompliancePolicyParserException($"Tag '{reader.Name}' is empty");
		}
	}

	public static string GetRequiredAttribute(XmlReader reader, string attributeName)
	{
		string attribute = reader.GetAttribute(attributeName);
		if (attribute == null)
		{
			throw new CompliancePolicyParserException($"Attribute '{attributeName}' not found in '{reader.Name}'");
		}
		return attribute;
	}

	public static Dictionary<string, string> GetAttributes(XmlReader reader)
	{
		Dictionary<string, string> dictionary = null;
		if (reader.HasAttributes)
		{
			dictionary = new Dictionary<string, string>(reader.AttributeCount);
			reader.MoveToFirstAttribute();
			do
			{
				dictionary[reader.Name] = reader.Value;
			}
			while (reader.MoveToNextAttribute());
			reader.MoveToElement();
		}
		return dictionary ?? new Dictionary<string, string>(0);
	}
}
