using System;
using System.Diagnostics;

namespace AngleSharp;

[DebuggerStepThrough]
public struct TextRange : IEquatable<TextRange>, IComparable<TextRange>
{
	private readonly TextPosition _start;

	private readonly TextPosition _end;

	public TextPosition Start => _start;

	public TextPosition End => _end;

	public TextRange(TextPosition start, TextPosition end)
	{
		_start = start;
		_end = end;
	}

	public override string ToString()
	{
		return $"({_start}) -- ({_end})";
	}

	public override int GetHashCode()
	{
		return _end.GetHashCode() ^ _start.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		TextRange? textRange = obj as TextRange?;
		if (!textRange.HasValue)
		{
			return false;
		}
		return Equals(textRange.Value);
	}

	public bool Equals(TextRange other)
	{
		if (_start.Equals(other._start))
		{
			return _end.Equals(other._end);
		}
		return false;
	}

	public static bool operator >(TextRange a, TextRange b)
	{
		return a._start > b._end;
	}

	public static bool operator <(TextRange a, TextRange b)
	{
		return a._end < b._start;
	}

	public int CompareTo(TextRange other)
	{
		if (this > other)
		{
			return 1;
		}
		if (other > this)
		{
			return -1;
		}
		return 0;
	}
}
