using System.Text;
using AngleSharp.Dom;

namespace AngleSharp.Xml;

public sealed class XmlMarkupFormatter : IMarkupFormatter
{
	public static readonly IMarkupFormatter Instance = new XmlMarkupFormatter();

	string IMarkupFormatter.CloseTag(IElement element, bool selfClosing)
	{
		string prefix = element.Prefix;
		string localName = element.LocalName;
		string text = ((!string.IsNullOrEmpty(prefix)) ? (prefix + ":" + localName) : localName);
		if (!selfClosing)
		{
			return "</" + text + ">";
		}
		return string.Empty;
	}

	string IMarkupFormatter.Comment(IComment comment)
	{
		return "<!--" + comment.Data + "-->";
	}

	string IMarkupFormatter.Doctype(IDocumentType doctype)
	{
		string publicIdentifier = doctype.PublicIdentifier;
		string systemIdentifier = doctype.SystemIdentifier;
		string text = ((string.IsNullOrEmpty(publicIdentifier) && string.IsNullOrEmpty(systemIdentifier)) ? string.Empty : (" " + (string.IsNullOrEmpty(publicIdentifier) ? ("SYSTEM \"" + systemIdentifier + "\"") : ("PUBLIC \"" + publicIdentifier + "\" \"" + systemIdentifier + "\""))));
		return "<!DOCTYPE " + doctype.Name + text + ">";
	}

	string IMarkupFormatter.OpenTag(IElement element, bool selfClosing)
	{
		string prefix = element.Prefix;
		StringBuilder stringBuilder = Pool.NewStringBuilder();
		stringBuilder.Append('<');
		if (!string.IsNullOrEmpty(prefix))
		{
			stringBuilder.Append(prefix).Append(':');
		}
		stringBuilder.Append(element.LocalName);
		foreach (IAttr attribute in element.Attributes)
		{
			stringBuilder.Append(" ").Append(Instance.Attribute(attribute));
		}
		if (selfClosing)
		{
			stringBuilder.Append(" /");
		}
		stringBuilder.Append('>');
		return stringBuilder.ToPool();
	}

	string IMarkupFormatter.Processing(IProcessingInstruction processing)
	{
		string text = processing.Target + " " + processing.Data;
		return "<?" + text + "?>";
	}

	string IMarkupFormatter.Text(string text)
	{
		StringBuilder stringBuilder = Pool.NewStringBuilder();
		for (int i = 0; i < text.Length; i++)
		{
			switch (text[i])
			{
			case '&':
				stringBuilder.Append("&amp;");
				break;
			case '<':
				stringBuilder.Append("&lt;");
				break;
			default:
				stringBuilder.Append(text[i]);
				break;
			}
		}
		return stringBuilder.ToPool();
	}

	string IMarkupFormatter.Attribute(IAttr attribute)
	{
		string value = attribute.Value;
		StringBuilder stringBuilder = Pool.NewStringBuilder();
		stringBuilder.Append(attribute.Name);
		stringBuilder.Append('=').Append('"');
		for (int i = 0; i < value.Length; i++)
		{
			switch (value[i])
			{
			case '&':
				stringBuilder.Append("&amp;");
				break;
			case '<':
				stringBuilder.Append("&lt;");
				break;
			case '"':
				stringBuilder.Append("&quot;");
				break;
			default:
				stringBuilder.Append(value[i]);
				break;
			}
		}
		return stringBuilder.Append('"').ToPool();
	}
}
