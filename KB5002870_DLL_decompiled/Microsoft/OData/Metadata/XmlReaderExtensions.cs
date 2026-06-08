using System.Text;
using System.Xml;

namespace Microsoft.OData.Metadata;

internal static class XmlReaderExtensions
{
	internal static string ReadElementValue(this XmlReader reader)
	{
		string result = reader.ReadElementContentValue();
		reader.Read();
		return result;
	}

	internal static string ReadElementContentValue(this XmlReader reader)
	{
		reader.MoveToElement();
		string text = null;
		if (reader.IsEmptyElement)
		{
			text = string.Empty;
		}
		else
		{
			StringBuilder stringBuilder = null;
			bool flag = false;
			while (!flag && reader.Read())
			{
				switch (reader.NodeType)
				{
				case XmlNodeType.EndElement:
					flag = true;
					break;
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
				case XmlNodeType.SignificantWhitespace:
					if (text == null)
					{
						text = reader.Value;
					}
					else if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder();
						stringBuilder.Append(text);
						stringBuilder.Append(reader.Value);
					}
					else
					{
						stringBuilder.Append(reader.Value);
					}
					break;
				default:
					throw new ODataException(Strings.XmlReaderExtension_InvalidNodeInStringValue(reader.NodeType));
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.Comment:
				case XmlNodeType.Whitespace:
					break;
				}
			}
			if (stringBuilder != null)
			{
				text = stringBuilder.ToString();
			}
			else if (text == null)
			{
				text = string.Empty;
			}
		}
		return text;
	}

	internal static void SkipInsignificantNodes(this XmlReader reader)
	{
		do
		{
			switch (reader.NodeType)
			{
			case XmlNodeType.Text:
				if (!IsNullOrWhitespace(reader.Value))
				{
					return;
				}
				break;
			default:
				return;
			case XmlNodeType.None:
			case XmlNodeType.ProcessingInstruction:
			case XmlNodeType.Comment:
			case XmlNodeType.Whitespace:
			case XmlNodeType.XmlDeclaration:
				break;
			}
		}
		while (reader.Read());
	}

	internal static bool NamespaceEquals(this XmlReader reader, string namespaceUri)
	{
		return object.ReferenceEquals(reader.NamespaceURI, namespaceUri);
	}

	internal static bool LocalNameEquals(this XmlReader reader, string localName)
	{
		return object.ReferenceEquals(reader.LocalName, localName);
	}

	internal static bool TryReadToNextElement(this XmlReader reader)
	{
		while (reader.Read())
		{
			if (reader.NodeType == XmlNodeType.Element)
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsNullOrWhitespace(string text)
	{
		if (text == null)
		{
			return true;
		}
		foreach (char c in text)
		{
			if (!char.IsWhiteSpace(c))
			{
				return false;
			}
		}
		return true;
	}
}
