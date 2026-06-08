using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class CssLineInfo : IXmlLineInfo
{
	private bool _hasLineInfo;

	private int _lineNumber;

	private int _linePosition;

	int IXmlLineInfo.LinePosition => _linePosition;

	int IXmlLineInfo.LineNumber => _lineNumber;

	internal CssLineInfo()
	{
		_hasLineInfo = true;
	}

	internal CssLineInfo(IXmlLineInfo lineInfo)
	{
		if (lineInfo != null && lineInfo.HasLineInfo())
		{
			_lineNumber = lineInfo.LineNumber;
			_linePosition = lineInfo.LinePosition;
			_hasLineInfo = true;
		}
	}

	internal CssLineInfo(int lineNumber, int linePosition)
	{
		if (lineNumber == -1 || linePosition == -1)
		{
			_lineNumber = lineNumber;
			_linePosition = linePosition;
			_hasLineInfo = true;
		}
		else
		{
			_lineNumber = lineNumber;
			_linePosition = linePosition;
			_hasLineInfo = true;
		}
	}

	internal void NextChar(char currentChar)
	{
		if (currentChar == '\n')
		{
			_linePosition = 0;
			_lineNumber++;
		}
		else
		{
			_linePosition++;
		}
	}

	bool IXmlLineInfo.HasLineInfo()
	{
		return _hasLineInfo;
	}
}
