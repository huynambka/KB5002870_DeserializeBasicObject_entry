using System;
using System.Globalization;

namespace Microsoft.Owin;

public struct HostString : IEquatable<HostString>
{
	private readonly string _value;

	public string Value => _value;

	public HostString(string value)
	{
		_value = value;
	}

	public override string ToString()
	{
		return ToUriComponent();
	}

	public string ToUriComponent()
	{
		if (string.IsNullOrEmpty(_value))
		{
			return string.Empty;
		}
		if (_value.IndexOf('[') >= 0)
		{
			return _value;
		}
		int num;
		if ((num = _value.IndexOf(':')) >= 0 && num < _value.Length - 1 && _value.IndexOf(':', num + 1) >= 0)
		{
			return "[" + _value + "]";
		}
		if (num >= 0)
		{
			string text = _value.Substring(num);
			IdnMapping idnMapping = new IdnMapping();
			return idnMapping.GetAscii(_value, 0, num) + text;
		}
		IdnMapping idnMapping2 = new IdnMapping();
		return idnMapping2.GetAscii(_value);
	}

	public static HostString FromUriComponent(string uriComponent)
	{
		int num;
		if (!string.IsNullOrEmpty(uriComponent) && uriComponent.IndexOf('[') < 0 && ((num = uriComponent.IndexOf(':')) < 0 || num >= uriComponent.Length - 1 || uriComponent.IndexOf(':', num + 1) < 0) && uriComponent.IndexOf("xn--", StringComparison.Ordinal) >= 0)
		{
			if (num >= 0)
			{
				string text = uriComponent.Substring(num);
				IdnMapping idnMapping = new IdnMapping();
				uriComponent = idnMapping.GetUnicode(uriComponent, 0, num) + text;
			}
			else
			{
				IdnMapping idnMapping2 = new IdnMapping();
				uriComponent = idnMapping2.GetUnicode(uriComponent);
			}
		}
		return new HostString(uriComponent);
	}

	public static HostString FromUriComponent(Uri uri)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		return new HostString(uri.GetComponents(UriComponents.HostAndPort | UriComponents.NormalizedHost, UriFormat.Unescaped));
	}

	public bool Equals(HostString other)
	{
		return string.Equals(_value, other._value, StringComparison.OrdinalIgnoreCase);
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj is HostString)
		{
			return Equals((HostString)obj);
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

	public static bool operator ==(HostString left, HostString right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(HostString left, HostString right)
	{
		return !left.Equals(right);
	}
}
