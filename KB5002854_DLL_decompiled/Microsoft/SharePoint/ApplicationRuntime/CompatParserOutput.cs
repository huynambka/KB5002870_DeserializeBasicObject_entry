using System.Text;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class CompatParserOutput
{
	private StringBuilder _stringBuilder;

	private int _lineNumber = 1;

	private int _linePosition = 1;

	private CompatibilityParser _parser;

	internal int LineNumber => _lineNumber;

	internal int LinePosition => _linePosition;

	internal string Text => _stringBuilder.ToString();

	internal CompatParserOutput(CompatibilityParser parser, int initialBuffer)
	{
		_parser = parser;
		_stringBuilder = new StringBuilder(initialBuffer);
	}

	internal void Write(CompatRecord compatRecord)
	{
		string text = compatRecord.GetText(_parser);
		UpdateLineNumberInformation(text);
		_stringBuilder.Append(text);
	}

	internal void Write(string text)
	{
		UpdateLineNumberInformation(text);
		_stringBuilder.Append(text);
	}

	private void UpdateLineNumberInformation(string text)
	{
		int num = -1;
		int num2 = 0;
		int length = text.Length;
		for (int i = 0; i < length; i++)
		{
			if (text[i] == '\n')
			{
				num = i;
				num2++;
			}
			else if (text[i] == '\r')
			{
				if (i + 1 < length && text[i + 1] == '\n')
				{
					i++;
				}
				num = i;
				num2++;
			}
		}
		if (num2 > 0)
		{
			_lineNumber += num2;
			_linePosition = length - num;
		}
		else
		{
			_linePosition += length;
		}
	}
}
