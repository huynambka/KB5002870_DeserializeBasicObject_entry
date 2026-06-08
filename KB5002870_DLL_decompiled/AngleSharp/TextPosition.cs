using System;
using System.Diagnostics;

namespace AngleSharp;

[DebuggerStepThrough]
public struct TextPosition : IEquatable<TextPosition>, IComparable<TextPosition>
{
	public static readonly TextPosition Empty;

	private readonly ushort _line;

	private readonly ushort _column;

	private readonly int _position;

	public int Line => _line;

	public int Column => _column;

	public int Position => _position;

	public TextPosition(ushort line, ushort column, int position)
	{
		_line = line;
		_column = column;
		_position = position;
	}

	public TextPosition Shift(int columns)
	{
		return new TextPosition(_line, (ushort)(_column + columns), _position + columns);
	}

	public TextPosition After(char chr)
	{
		ushort num = _line;
		ushort num2 = _column;
		if (chr == '\n')
		{
			num++;
			num2 = 0;
		}
		return new TextPosition(num, ++num2, _position + 1);
	}

	public TextPosition After(string str)
	{
		ushort num = _line;
		ushort num2 = _column;
		for (int i = 0; i < str.Length; i++)
		{
			if (str[i] == '\n')
			{
				num++;
				num2 = 0;
			}
			num2++;
		}
		return new TextPosition(num, num2, _position + str.Length);
	}

	public override string ToString()
	{
		return $"Ln {_line}, Col {_column}, Pos {_position}";
	}

	public override int GetHashCode()
	{
		return _position ^ ((_line | _column) + _line);
	}

	public override bool Equals(object obj)
	{
		TextPosition? textPosition = obj as TextPosition?;
		if (textPosition.HasValue)
		{
			return Equals(textPosition.Value);
		}
		return false;
	}

	public bool Equals(TextPosition other)
	{
		if (_position == other._position && _column == other._column)
		{
			return _line == other._line;
		}
		return false;
	}

	public static bool operator >(TextPosition a, TextPosition b)
	{
		return a._position > b._position;
	}

	public static bool operator <(TextPosition a, TextPosition b)
	{
		return a._position < b._position;
	}

	public int CompareTo(TextPosition other)
	{
		if (!Equals(other))
		{
			if (!(this > other))
			{
				return -1;
			}
			return 1;
		}
		return 0;
	}
}
