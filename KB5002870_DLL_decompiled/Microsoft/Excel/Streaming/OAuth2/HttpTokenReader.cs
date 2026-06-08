using System;
using System.Globalization;
using System.Text;
using Microsoft.AnalysisServices.Streaming;

namespace Microsoft.Excel.Streaming.OAuth2;

internal sealed class HttpTokenReader
{
	private string _value;

	private char _c;

	private int _index;

	public bool EndOfContent
	{
		get
		{
			if (_value != null)
			{
				return _index >= _value.Length;
			}
			return true;
		}
	}

	private bool IsSeparatorChar
	{
		get
		{
			if (!EndOfContent)
			{
				if (_c != '(' && _c != ')' && _c != '<' && _c != '>' && _c != '@' && _c != ',' && _c != ';' && _c != ':' && _c != '\\' && _c != '"' && _c != '/' && _c != '[' && _c != ']' && _c != '?' && _c != '=' && _c != '{' && _c != '}' && _c != ' ')
				{
					return _c == '\t';
				}
				return true;
			}
			return false;
		}
	}

	private bool IsTokenChar
	{
		get
		{
			if (!EndOfContent && _c > '\u001f' && _c < '\u007f')
			{
				return !IsSeparatorChar;
			}
			return false;
		}
	}

	private bool IsTextChar
	{
		get
		{
			if (!EndOfContent && _c > '\u001f' && _c < 'Ā')
			{
				return _c != '\u007f';
			}
			return false;
		}
	}

	private bool IsChar
	{
		get
		{
			if (!EndOfContent && _c >= '\0')
			{
				return _c <= '\u007f';
			}
			return false;
		}
	}

	public HttpTokenReader(string content)
	{
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::HttpTokenReader Ctor");
		_value = content;
		if (!string.IsNullOrEmpty(_value))
		{
			_index = 0;
			_c = _value[0];
		}
	}

	public void SkipLinearWhiteSpace(bool optional)
	{
		if (!EndOfContent)
		{
			if (_c == '\r')
			{
				InternalMoveNext();
			}
			if (_c == '\n')
			{
				InternalMoveNext();
			}
		}
		if (!optional)
		{
			ValidatePosition();
			if (_c != ' ' && _c != '\t')
			{
				throw new FormatException("Missing required whitespace.");
			}
			InternalMoveNext();
		}
		while ((!EndOfContent && _c == ' ') || _c == '\t')
		{
			InternalMoveNext();
		}
	}

	public void SkipChar(char c)
	{
		ValidatePosition();
		if (c != _c)
		{
			throw new FormatException(string.Format(CultureInfo.InvariantCulture, "The current character does not match the required value '{0}'.", new object[1] { c }));
		}
		InternalMoveNext();
	}

	public char PeekChar()
	{
		ValidatePosition();
		return _c;
	}

	public string ReadTokenOrQuotedString(bool optional)
	{
		if (optional)
		{
			if (EndOfContent || (_c != '"' && IsSeparatorChar))
			{
				return string.Empty;
			}
		}
		else
		{
			ValidatePosition();
		}
		if (_c == '"')
		{
			return ReadQuotedString();
		}
		return ReadToken();
	}

	public string ReadToken()
	{
		ValidatePosition();
		if (!IsTokenChar)
		{
			throw new FormatException("Missing required token.");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_c);
		InternalMoveNext();
		while (!EndOfContent && IsTokenChar)
		{
			stringBuilder.Append(_c);
			InternalMoveNext();
		}
		return stringBuilder.ToString();
	}

	public string ReadQuotedString()
	{
		SkipChar('"');
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		while (!EndOfContent)
		{
			if (flag && IsChar)
			{
				stringBuilder.Append(_c);
				flag = false;
			}
			else if (_c == '\\')
			{
				flag = true;
			}
			else
			{
				if (!IsTextChar || _c == '"')
				{
					break;
				}
				stringBuilder.Append(_c);
			}
			InternalMoveNext();
		}
		SkipChar('"');
		return stringBuilder.ToString();
	}

	private void ValidatePosition()
	{
		if (EndOfContent)
		{
			throw new FormatException("Unexpected end of content.");
		}
	}

	private void InternalMoveNext()
	{
		if (EndOfContent)
		{
			throw new InvalidOperationException("Internal parser error.");
		}
		_index++;
		if (!EndOfContent)
		{
			_c = _value[_index];
		}
		else
		{
			_c = '\0';
		}
	}
}
