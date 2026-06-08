namespace Microsoft.SharePoint.WebPartPages;

internal class SubString
{
	private string _text;

	private int _startIndex;

	private int _length;

	internal int StartIndex
	{
		get
		{
			return _startIndex;
		}
		set
		{
			_startIndex = value;
		}
	}

	internal int Length
	{
		get
		{
			return _length;
		}
		set
		{
			_length = value;
		}
	}

	internal char this[int index]
	{
		get
		{
			if (index >= Length)
			{
				return '\0';
			}
			return _text[_startIndex + index];
		}
	}

	internal SubString()
	{
		MakeNull();
	}

	internal SubString(SubString s)
	{
		if (s != null)
		{
			_text = s._text;
			_startIndex = s._startIndex;
			_length = s._length;
		}
	}

	internal SubString(string s)
	{
		_text = s;
		_length = s.Length;
	}

	internal SubString(string s, int startIndex)
	{
		_text = s;
		_startIndex = startIndex;
		_length = s.Length - startIndex;
	}

	internal SubString(string s, int startIndex, int length)
	{
		_text = s;
		_startIndex = startIndex;
		_length = length - startIndex;
	}

	public static SubString operator ++(SubString st)
	{
		if (st == null)
		{
			return st;
		}
		st._startIndex++;
		st._length--;
		return st;
	}

	internal static SubString Increment(SubString st)
	{
		return st++;
	}

	internal void MakeNull()
	{
		_text = null;
		Length = 0;
		_startIndex = 0;
	}

	internal char star()
	{
		if (Length > 0)
		{
			return _text[_startIndex];
		}
		return '\0';
	}

	internal string ProperSubstring()
	{
		return _text.Substring(_startIndex, _length);
	}

	internal void Assign(SubString st, int length)
	{
		if (st != null)
		{
			_text = st._text;
			_startIndex = st.StartIndex;
			Length = length;
		}
	}

	internal bool isEqual(string str)
	{
		if (Length < 1 || str == null)
		{
			return false;
		}
		if (Length != str.Length)
		{
			return false;
		}
		return string.Compare(str, 0, _text, _startIndex, Length) == 0;
	}

	internal bool isEqual(string str, int length)
	{
		if (Length < 1)
		{
			return false;
		}
		return string.Compare(str, 0, _text, _startIndex, length) == 0;
	}

	internal SubString Copy()
	{
		return new SubString(this);
	}

	internal static void AdvancePastWhitespace(SubString ptr)
	{
		if (ptr != null)
		{
			while (ptr.star() != 0 && SqlCharacter.isWhitespace(ptr.star()))
			{
				++ptr;
			}
		}
	}
}
