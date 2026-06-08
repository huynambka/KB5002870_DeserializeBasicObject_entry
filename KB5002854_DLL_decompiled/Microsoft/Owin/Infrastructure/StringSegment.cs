using System;
using System.CodeDom.Compiler;

namespace Microsoft.Owin.Infrastructure;

[GeneratedCode("App_Packages", "")]
internal struct StringSegment : IEquatable<StringSegment>
{
	private readonly string _buffer;

	private readonly int _offset;

	private readonly int _count;

	public string Buffer => _buffer;

	public int Offset => _offset;

	public int Count => _count;

	public string Value
	{
		get
		{
			if (_offset != -1)
			{
				return _buffer.Substring(_offset, _count);
			}
			return null;
		}
	}

	public bool HasValue
	{
		get
		{
			if (_offset != -1 && _count != 0)
			{
				return _buffer != null;
			}
			return false;
		}
	}

	public StringSegment(string buffer, int offset, int count)
	{
		_buffer = buffer;
		_offset = offset;
		_count = count;
	}

	public bool Equals(StringSegment other)
	{
		if (string.Equals(_buffer, other._buffer) && _offset == other._offset)
		{
			return _count == other._count;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj is StringSegment)
		{
			return Equals((StringSegment)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = ((_buffer != null) ? _buffer.GetHashCode() : 0);
		num = (num * 397) ^ _offset;
		return (num * 397) ^ _count;
	}

	public static bool operator ==(StringSegment left, StringSegment right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(StringSegment left, StringSegment right)
	{
		return !left.Equals(right);
	}

	public bool StartsWith(string text, StringComparison comparisonType)
	{
		if (text == null)
		{
			throw new ArgumentNullException("text");
		}
		int length = text.Length;
		if (!HasValue || _count < length)
		{
			return false;
		}
		return string.Compare(_buffer, _offset, text, 0, length, comparisonType) == 0;
	}

	public bool EndsWith(string text, StringComparison comparisonType)
	{
		if (text == null)
		{
			throw new ArgumentNullException("text");
		}
		int length = text.Length;
		if (!HasValue || _count < length)
		{
			return false;
		}
		return string.Compare(_buffer, _offset + _count - length, text, 0, length, comparisonType) == 0;
	}

	public bool Equals(string text, StringComparison comparisonType)
	{
		if (text == null)
		{
			throw new ArgumentNullException("text");
		}
		int length = text.Length;
		if (!HasValue || _count != length)
		{
			return false;
		}
		return string.Compare(_buffer, _offset, text, 0, length, comparisonType) == 0;
	}

	public string Substring(int offset, int length)
	{
		return _buffer.Substring(_offset + offset, length);
	}

	public StringSegment Subsegment(int offset, int length)
	{
		return new StringSegment(_buffer, _offset + offset, length);
	}

	public override string ToString()
	{
		return Value ?? string.Empty;
	}
}
