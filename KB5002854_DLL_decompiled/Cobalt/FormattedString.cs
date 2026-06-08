using System;
using System.Linq;

namespace Cobalt;

public class FormattedString
{
	private readonly string _format;

	private readonly object[] _args;

	public FormattedString(string value)
	{
		_format = value;
		_args = null;
	}

	public static implicit operator FormattedString(string value)
	{
		return new FormattedString(value);
	}

	public FormattedString(string format, params object[] args)
	{
		_format = format;
		_args = args;
	}

	public string ToString(Func<object, object> objectMapper)
	{
		if (_args == null)
		{
			return _format;
		}
		return string.Format(_format, _args.Select(objectMapper).ToArray());
	}

	public override string ToString()
	{
		if (_args == null)
		{
			return _format;
		}
		return string.Format(_format, _args);
	}

	public override bool Equals(object obj)
	{
		if (obj is string text && text.Equals(ToString()))
		{
			return true;
		}
		if (obj is FormattedString formattedString && formattedString.ToString().Equals(ToString()))
		{
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ToString().GetHashCode();
	}
}
