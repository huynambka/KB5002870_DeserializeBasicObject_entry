using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Owin.Security;

public class AuthenticationProperties
{
	internal const string IssuedUtcKey = ".issued";

	internal const string ExpiresUtcKey = ".expires";

	internal const string IsPersistentKey = ".persistent";

	internal const string RedirectUriKey = ".redirect";

	internal const string RefreshKey = ".refresh";

	internal const string UtcDateTimeFormat = "r";

	private readonly IDictionary<string, string> _dictionary;

	public IDictionary<string, string> Dictionary => _dictionary;

	public bool IsPersistent
	{
		get
		{
			return _dictionary.ContainsKey(".persistent");
		}
		set
		{
			if (_dictionary.ContainsKey(".persistent"))
			{
				if (!value)
				{
					_dictionary.Remove(".persistent");
				}
			}
			else if (value)
			{
				_dictionary.Add(".persistent", string.Empty);
			}
		}
	}

	public string RedirectUri
	{
		get
		{
			if (!_dictionary.TryGetValue(".redirect", out var value))
			{
				return null;
			}
			return value;
		}
		set
		{
			if (value != null)
			{
				_dictionary[".redirect"] = value;
			}
			else if (_dictionary.ContainsKey(".redirect"))
			{
				_dictionary.Remove(".redirect");
			}
		}
	}

	public DateTimeOffset? IssuedUtc
	{
		get
		{
			if (_dictionary.TryGetValue(".issued", out var value) && DateTimeOffset.TryParseExact(value, "r", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result))
			{
				return result;
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				_dictionary[".issued"] = value.Value.ToString("r", CultureInfo.InvariantCulture);
			}
			else if (_dictionary.ContainsKey(".issued"))
			{
				_dictionary.Remove(".issued");
			}
		}
	}

	public DateTimeOffset? ExpiresUtc
	{
		get
		{
			if (_dictionary.TryGetValue(".expires", out var value) && DateTimeOffset.TryParseExact(value, "r", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result))
			{
				return result;
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				_dictionary[".expires"] = value.Value.ToString("r", CultureInfo.InvariantCulture);
			}
			else if (_dictionary.ContainsKey(".expires"))
			{
				_dictionary.Remove(".expires");
			}
		}
	}

	public bool? AllowRefresh
	{
		get
		{
			if (_dictionary.TryGetValue(".refresh", out var value) && bool.TryParse(value, out var result))
			{
				return result;
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				_dictionary[".refresh"] = value.Value.ToString(CultureInfo.InvariantCulture);
			}
			else if (_dictionary.ContainsKey(".refresh"))
			{
				_dictionary.Remove(".refresh");
			}
		}
	}

	public AuthenticationProperties()
	{
		_dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
	}

	public AuthenticationProperties(IDictionary<string, string> dictionary)
	{
		_dictionary = dictionary ?? new Dictionary<string, string>(StringComparer.Ordinal);
	}
}
