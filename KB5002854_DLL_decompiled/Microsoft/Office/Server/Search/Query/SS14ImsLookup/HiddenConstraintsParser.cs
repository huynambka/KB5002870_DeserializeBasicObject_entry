using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

public class HiddenConstraintsParser
{
	private readonly string text;

	private readonly int textLength;

	private int pos;

	public HiddenConstraintsParser(string text)
	{
		this.text = text;
		textLength = text.Length;
		pos = 0;
	}

	public IDictionary<string, string> Parse()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (text == null)
		{
			return dictionary;
		}
		while (pos < textLength)
		{
			string[] array = ParseAssignment();
			if (array != null)
			{
				dictionary[array[0]] = array[1];
			}
		}
		return dictionary;
	}

	private string[] ParseAssignment()
	{
		SkipSpaces();
		string text = ParseName();
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		text = text.ToLowerInvariant();
		if (pos < textLength && this.text[pos] == ':')
		{
			pos++;
			if (pos >= textLength)
			{
				return null;
			}
			string text2 = ((this.text[pos] == '"') ? ParseQuotedValue() : ParseUnquotedValue());
			if (!string.IsNullOrEmpty(text2))
			{
				return new string[2] { text, text2 };
			}
			return null;
		}
		return null;
	}

	private void SkipSpaces()
	{
		while (pos < textLength && text[pos] == ' ')
		{
			pos++;
		}
	}

	private string ParseName()
	{
		int num = pos;
		while (pos < textLength && text[pos] != ' ' && text[pos] != ':')
		{
			pos++;
		}
		return text.Substring(num, pos - num);
	}

	private string ParseUnquotedValue()
	{
		int num = pos;
		while (pos < textLength && text[pos] != ' ')
		{
			pos++;
		}
		return text.Substring(num, pos - num);
	}

	private string ParseQuotedValue()
	{
		pos++;
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		while (pos < textLength)
		{
			char c = text[pos];
			if (flag)
			{
				switch (c)
				{
				case '\\':
					stringBuilder.Append('\\');
					break;
				case '"':
					stringBuilder.Append('"');
					break;
				default:
					stringBuilder.Append('\\');
					stringBuilder.Append(c);
					break;
				}
				flag = false;
				pos++;
				continue;
			}
			switch (c)
			{
			case '\\':
				flag = true;
				pos++;
				continue;
			case '"':
				break;
			default:
				stringBuilder.Append(c);
				pos++;
				continue;
			}
			pos++;
			break;
		}
		if (flag)
		{
			stringBuilder.Append('\\');
		}
		return stringBuilder.ToString();
	}
}
