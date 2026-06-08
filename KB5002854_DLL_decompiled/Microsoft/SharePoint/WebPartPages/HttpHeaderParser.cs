namespace Microsoft.SharePoint.WebPartPages;

internal class HttpHeaderParser
{
	private int _nextTokenOffset;

	private int _nameStartOffset;

	private int _nameLength;

	private int _valueStartOffset;

	private int _valueLength;

	private string _header;

	internal string Name
	{
		get
		{
			if (_nameStartOffset >= 0)
			{
				return _header.Substring(_nameStartOffset, _nameLength);
			}
			return null;
		}
	}

	internal string Value
	{
		get
		{
			if (_valueStartOffset >= 0)
			{
				return _header.Substring(_valueStartOffset, _valueLength);
			}
			return null;
		}
	}

	internal HttpHeaderParser(string header)
	{
		if (header == null)
		{
			_header = string.Empty;
		}
		else
		{
			_header = header;
		}
		_nameStartOffset = -1;
		_valueStartOffset = -1;
	}

	internal bool Next()
	{
		_nameStartOffset = -1;
		_valueStartOffset = -1;
		if (_nextTokenOffset < 0)
		{
			return false;
		}
		_nextTokenOffset = SkipWhiteSpace(_header, _nextTokenOffset);
		_nameStartOffset = _nextTokenOffset;
		_nextTokenOffset = ReadTokenName(_header, _nextTokenOffset, checkEquals: true);
		_nameLength = _nextTokenOffset - _nameStartOffset;
		_nextTokenOffset = SkipWhiteSpace(_header, _nextTokenOffset);
		_nextTokenOffset = SkipSeparatorChar(_header, _nextTokenOffset, valueSeparatorAllowed: true, out var valueSeparator);
		if (valueSeparator)
		{
			_nextTokenOffset = SkipWhiteSpace(_header, _nextTokenOffset);
			_valueStartOffset = _nextTokenOffset;
			_nextTokenOffset = ReadTokenName(_header, _nextTokenOffset, checkEquals: false);
			_valueLength = _nextTokenOffset - _valueStartOffset;
			_nextTokenOffset = SkipWhiteSpace(_header, _nextTokenOffset);
			_nextTokenOffset = SkipSeparatorChar(_header, _nextTokenOffset, valueSeparatorAllowed: false, out valueSeparator);
		}
		if (_nameStartOffset < 0)
		{
			return false;
		}
		return true;
	}

	private static int SkipSeparatorChar(string tokenString, int startOffset, bool valueSeparatorAllowed, out bool valueSeparator)
	{
		valueSeparator = false;
		if (startOffset < 0 || startOffset >= tokenString.Length)
		{
			return -1;
		}
		int num = startOffset;
		char c = tokenString[startOffset];
		if (!valueSeparatorAllowed || '=' != c)
		{
			num = ((';' != c) ? (-1) : (num + 1));
		}
		else
		{
			valueSeparator = true;
			num++;
		}
		if (num >= tokenString.Length)
		{
			num = -1;
		}
		return num;
	}

	private static int SkipWhiteSpace(string tokenString, int startOffset)
	{
		if (startOffset < 0 || startOffset >= tokenString.Length)
		{
			return -1;
		}
		int length = tokenString.Length;
		int i = startOffset;
		int result = -1;
		for (; i < length; i++)
		{
			char c = tokenString[i];
			if (!char.IsWhiteSpace(c))
			{
				result = i;
				break;
			}
		}
		return result;
	}

	private static int ReadTokenName(string tokenString, int startOffset, bool checkEquals)
	{
		if (startOffset < 0 || startOffset >= tokenString.Length)
		{
			return -1;
		}
		int length = tokenString.Length;
		int i;
		for (i = startOffset; i < length; i++)
		{
			char c = tokenString[i];
			if ((checkEquals && '=' == c) || ';' == c || char.IsWhiteSpace(c))
			{
				break;
			}
		}
		return i;
	}
}
