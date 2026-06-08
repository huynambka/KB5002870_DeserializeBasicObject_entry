using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal abstract class PropertyBagAccessor
{
	protected abstract string GetStringCore(string propertyNamec);

	protected abstract bool SetStringCore(string propertyNamec, string value);

	protected virtual string GetLineInfo()
	{
		return null;
	}

	private void ReportReadError<T>(string propertyName)
	{
		string text = GetLineInfo() ?? string.Empty;
		if (!string.IsNullOrEmpty(propertyName))
		{
			throw new FormatException(Resources.GetFormattedString("TaxonomyNavUnableToParseNamedField", typeof(T).Name, propertyName) + text);
		}
		throw new FormatException(Resources.GetFormattedString("TaxonomyNavUnableToParseNamedField", typeof(bool).Name) + text);
	}

	private void RequireNotNull<T>(string propertyName, T? value) where T : struct
	{
		if (!value.HasValue)
		{
			string text = GetLineInfo() ?? string.Empty;
			throw new InvalidOperationException(Resources.GetFormattedString("TaxonomyNavMissingRequiredProperty", propertyName) + text);
		}
	}

	private void RequireNotNull<T>(string propertyName, T value) where T : class
	{
		if (value == null)
		{
			string text = GetLineInfo() ?? string.Empty;
			throw new InvalidOperationException(Resources.GetFormattedString("TaxonomyNavMissingRequiredProperty", propertyName) + text);
		}
	}

	public string GetString(string propertyName)
	{
		return GetStringCore(propertyName);
	}

	public bool SetString(string propertyName, string value, string defaultValue = null)
	{
		if (value == defaultValue || value == null)
		{
			value = null;
		}
		return SetStringCore(propertyName, value);
	}

	public string GetRequiredString(string propertyName)
	{
		CommonUtilities.ConfirmNotNull(propertyName, "propertyName");
		string text = GetString(propertyName);
		RequireNotNull(propertyName, text);
		return text;
	}

	public bool SetRequiredString(string propertyName, string value)
	{
		CommonUtilities.ConfirmNotNull(propertyName, "propertyName");
		CommonUtilities.ConfirmNotNull(value, "value");
		return SetString(propertyName, value);
	}

	public bool? GetBoolean(string propertyName)
	{
		string value = GetString(propertyName);
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		bool result = false;
		if (!bool.TryParse(value, out result))
		{
			ReportReadError<bool>(propertyName);
		}
		return result;
	}

	public bool GetRequiredBoolean(string propertyName)
	{
		bool? boolean = GetBoolean(propertyName);
		RequireNotNull(propertyName, boolean);
		return boolean.Value;
	}

	public bool SetBoolean(string propertyName, bool? value, bool? defaultValue = null)
	{
		string value2 = null;
		if (value.HasValue && value != defaultValue)
		{
			value2 = value.ToString();
		}
		return SetString(propertyName, value2);
	}

	public bool SetRequiredBoolean(string propertyName, bool value)
	{
		return SetRequiredString(propertyName, value.ToString());
	}

	public Guid? GetGuid(string propertyName)
	{
		string text = GetString(propertyName);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (!Guid.TryParse(text, out var result))
		{
			ReportReadError<Guid>(propertyName);
		}
		return result;
	}

	public Guid GetRequiredGuid(string propertyName)
	{
		Guid? guid = GetGuid(propertyName);
		RequireNotNull(propertyName, guid);
		return guid.Value;
	}

	public bool SetGuid(string propertyName, Guid? value, Guid? defaultValue = null)
	{
		string value2 = null;
		if (value.HasValue && value != defaultValue)
		{
			value2 = value.ToString();
		}
		return SetString(propertyName, value2);
	}

	public bool SetRequiredGuid(string propertyName, Guid value)
	{
		return SetRequiredString(propertyName, value.ToString());
	}

	public DateTime? GetDateTime(string propertyName)
	{
		string text = GetString(propertyName);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (!DateTime.TryParse(text, out var result))
		{
			ReportReadError<DateTime>(propertyName);
		}
		return result.ToUniversalTime();
	}

	public DateTime GetRequiredDateTime(string propertyName)
	{
		DateTime? dateTime = GetDateTime(propertyName);
		RequireNotNull(propertyName, dateTime);
		return dateTime.Value;
	}

	public bool SetDateTime(string propertyName, DateTime? value, DateTime? defaultValue = null)
	{
		string value2 = null;
		if (value.HasValue && value != defaultValue)
		{
			value2 = XmlConvert.ToString(value.Value, XmlDateTimeSerializationMode.Utc);
		}
		return SetString(propertyName, value2);
	}

	public bool SetRequiredDateTime(string propertyName, DateTime value)
	{
		return SetRequiredString(propertyName, value.ToString());
	}
}
