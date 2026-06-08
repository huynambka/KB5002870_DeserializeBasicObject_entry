using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Owin.Security;

public class AuthenticationDescription
{
	private const string CaptionPropertyKey = "Caption";

	private const string AuthenticationTypePropertyKey = "AuthenticationType";

	public IDictionary<string, object> Properties { get; private set; }

	public string AuthenticationType
	{
		get
		{
			return GetString("AuthenticationType");
		}
		set
		{
			Properties["AuthenticationType"] = value;
		}
	}

	public string Caption
	{
		get
		{
			return GetString("Caption");
		}
		set
		{
			Properties["Caption"] = value;
		}
	}

	public AuthenticationDescription()
	{
		Properties = new Dictionary<string, object>(StringComparer.Ordinal);
	}

	public AuthenticationDescription(IDictionary<string, object> properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		Properties = properties;
	}

	private string GetString(string name)
	{
		if (Properties.TryGetValue(name, out var value))
		{
			return Convert.ToString(value, CultureInfo.InvariantCulture);
		}
		return null;
	}
}
