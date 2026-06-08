using System;
using System.Linq;

namespace Microsoft.Owin;

public struct PathString : IEquatable<PathString>
{
	private static Func<string, string> EscapeDataString = Uri.EscapeDataString;

	public static readonly PathString Empty = new PathString(string.Empty);

	private readonly string _value;

	public string Value => _value;

	public bool HasValue => !string.IsNullOrEmpty(_value);

	public PathString(string value)
	{
		if (!string.IsNullOrEmpty(value) && value[0] != '/')
		{
			throw new ArgumentException(Resources.Exception_PathMustStartWithSlash, "value");
		}
		_value = value;
	}

	public override string ToString()
	{
		return ToUriComponent();
	}

	public string ToUriComponent()
	{
		if (HasValue)
		{
			if (RequiresEscaping(_value))
			{
				return string.Join("/", _value.Split('/').Select(EscapeDataString));
			}
			return _value;
		}
		return string.Empty;
	}

	private static bool RequiresEscaping(string value)
	{
		foreach (char c in value)
		{
			if (('a' > c || c > 'z') && ('A' > c || c > 'Z') && ('0' > c || c > '9') && c != '/' && c != '-' && c != '_')
			{
				return true;
			}
		}
		return false;
	}

	public static PathString FromUriComponent(string uriComponent)
	{
		return new PathString(Uri.UnescapeDataString(uriComponent));
	}

	public static PathString FromUriComponent(Uri uri)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		return new PathString("/" + uri.GetComponents(UriComponents.Path, UriFormat.Unescaped));
	}

	public bool StartsWithSegments(PathString other)
	{
		string text = Value ?? string.Empty;
		string text2 = other.Value ?? string.Empty;
		if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
		{
			if (text.Length != text2.Length)
			{
				return text[text2.Length] == '/';
			}
			return true;
		}
		return false;
	}

	public bool StartsWithSegments(PathString other, out PathString remaining)
	{
		string text = Value ?? string.Empty;
		string text2 = other.Value ?? string.Empty;
		if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase) && (text.Length == text2.Length || text[text2.Length] == '/'))
		{
			remaining = new PathString(text.Substring(text2.Length));
			return true;
		}
		remaining = Empty;
		return false;
	}

	public PathString Add(PathString other)
	{
		return new PathString(Value + other.Value);
	}

	public string Add(QueryString other)
	{
		return ToUriComponent() + other.ToUriComponent();
	}

	public bool Equals(PathString other)
	{
		return string.Equals(_value, other._value, StringComparison.OrdinalIgnoreCase);
	}

	public bool Equals(PathString other, StringComparison comparisonType)
	{
		return string.Equals(_value, other._value, comparisonType);
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj is PathString)
		{
			return Equals((PathString)obj, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public override int GetHashCode()
	{
		if (_value == null)
		{
			return 0;
		}
		return StringComparer.OrdinalIgnoreCase.GetHashCode(_value);
	}

	public static bool operator ==(PathString left, PathString right)
	{
		return left.Equals(right, StringComparison.OrdinalIgnoreCase);
	}

	public static bool operator !=(PathString left, PathString right)
	{
		return !left.Equals(right, StringComparison.OrdinalIgnoreCase);
	}

	public static PathString operator +(PathString left, PathString right)
	{
		return left.Add(right);
	}

	public static string operator +(PathString left, QueryString right)
	{
		return left.Add(right);
	}
}
