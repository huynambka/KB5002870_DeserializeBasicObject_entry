using System;

namespace Microsoft.Owin;

public struct QueryString : IEquatable<QueryString>
{
	public static readonly QueryString Empty = new QueryString(string.Empty);

	private readonly string _value;

	public string Value => _value;

	public bool HasValue => !string.IsNullOrWhiteSpace(_value);

	public QueryString(string value)
	{
		_value = value;
	}

	public QueryString(string name, string value)
	{
		_value = Uri.EscapeDataString(name) + '=' + Uri.EscapeDataString(value);
	}

	public override string ToString()
	{
		return ToUriComponent();
	}

	public string ToUriComponent()
	{
		if (!HasValue)
		{
			return string.Empty;
		}
		return "?" + _value.Replace("#", "%23");
	}

	public static QueryString FromUriComponent(string uriComponent)
	{
		if (string.IsNullOrEmpty(uriComponent))
		{
			return new QueryString(string.Empty);
		}
		if (uriComponent[0] != '?')
		{
			throw new ArgumentException(Resources.Exception_QueryStringMustStartWithDelimiter, "uriComponent");
		}
		return new QueryString(uriComponent.Substring(1));
	}

	public static QueryString FromUriComponent(Uri uri)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		return new QueryString(uri.GetComponents(UriComponents.Query, UriFormat.UriEscaped));
	}

	public bool Equals(QueryString other)
	{
		return string.Equals(_value, other._value);
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj is QueryString)
		{
			return Equals((QueryString)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		if (_value == null)
		{
			return 0;
		}
		return _value.GetHashCode();
	}

	public static bool operator ==(QueryString left, QueryString right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(QueryString left, QueryString right)
	{
		return !left.Equals(right);
	}
}
