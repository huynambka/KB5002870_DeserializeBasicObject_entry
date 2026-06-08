using System;
using System.Globalization;

namespace Microsoft.Office.Access.Server.Administration;

internal sealed class UriSetting : GenericSetting<string>
{
	private Uri m_safeUri;

	internal Uri SafeUri
	{
		get
		{
			if (m_safeUri == null)
			{
				m_safeUri = ConstructSafeUri(Value);
			}
			return m_safeUri;
		}
	}

	internal UriSetting()
	{
	}

	public override int GetHashCode()
	{
		if (TryGetAttribute<SettingKeyAttribute>(out var _))
		{
			return Value.ToLowerInvariant().GetHashCode();
		}
		return Value.GetHashCode();
	}

	internal override void ValidateObjectValue(object value, bool throwException)
	{
		_ = string.Empty;
		try
		{
			_ = (string)value;
		}
		catch (InvalidCastException)
		{
			throw new SettingException(AccessServerMessageId.SettingValidationFailed, value.ToString());
		}
	}

	internal override bool Equals(GenericSetting<string> comparand)
	{
		if (object.ReferenceEquals(comparand, null))
		{
			return false;
		}
		if (object.ReferenceEquals(comparand, this))
		{
			return true;
		}
		SettingKeyAttribute attribute;
		bool ignoreCase = TryGetAttribute<SettingKeyAttribute>(out attribute);
		return 0 == string.Compare(Value, comparand.Value, ignoreCase, CultureInfo.InvariantCulture);
	}

	internal override void SetDefaultValue()
	{
		if (TryGetAttribute<SettingDefaultValueAttribute>(out var attribute))
		{
			if (string.IsNullOrEmpty(attribute.Default))
			{
				Value = string.Empty;
			}
			else
			{
				base.SetDefaultValue();
			}
		}
	}

	internal override void SetValueDirect(object newValue)
	{
		Uri uri = newValue as Uri;
		if (uri != null)
		{
			base.SetValueDirect((object)uri.OriginalString);
		}
		else
		{
			base.SetValueDirect(newValue);
		}
	}

	protected override void ValidateValue(string value)
	{
		ParseAndValidate(value);
	}

	protected override bool SetValueInternal(string newValue)
	{
		string text = ParseAndValidate(newValue);
		if (text.Equals(Value))
		{
			return false;
		}
		Value = text;
		return true;
	}

	private static Uri ConstructSafeUri(string value)
	{
		string text = value.ToLowerInvariant();
		Uri uri = new Uri(text);
		string components = uri.GetComponents(UriComponents.Path, UriFormat.Unescaped);
		if (!string.IsNullOrEmpty(components) && !components.EndsWith("/", StringComparison.InvariantCultureIgnoreCase))
		{
			text += "/";
			uri = new Uri(text);
		}
		return uri;
	}

	private string ParseAndValidate(string newValue)
	{
		SettingUriValidationAttribute attribute = GetAttribute<SettingUriValidationAttribute>();
		newValue = newValue.Trim();
		if (newValue.Length < attribute.MinLength || newValue.Length > attribute.MaxLength)
		{
			throw new ArgumentException("The string length isn't allowed", "newValue");
		}
		SettingUriValidationAttribute.UriScheme scheme = attribute.Scheme;
		if (string.IsNullOrEmpty(newValue) && (scheme & SettingUriValidationAttribute.UriScheme.Empty) != SettingUriValidationAttribute.UriScheme.Empty)
		{
			throw new ArgumentException("Empty string isn't allowed", "newValue");
		}
		string result = string.Empty;
		if (!string.IsNullOrEmpty(newValue))
		{
			string text = string.Empty;
			bool flag = false;
			if (attribute.AllowSchemeOnlyValue)
			{
				if (string.Equals(newValue, ExcelConstants.SpecialHttp, StringComparison.InvariantCultureIgnoreCase))
				{
					text = Uri.UriSchemeHttp;
				}
				else if (string.Equals(newValue, ExcelConstants.SpecialHttps, StringComparison.InvariantCultureIgnoreCase))
				{
					text = Uri.UriSchemeHttps;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				Uri uri = new Uri(newValue);
				text = uri.Scheme;
				flag = uri.IsUnc;
				result = uri.OriginalString;
			}
			else
			{
				result = newValue;
			}
			if ((!(text == Uri.UriSchemeFile) || (scheme & SettingUriValidationAttribute.UriScheme.File) != SettingUriValidationAttribute.UriScheme.File) && (!(text == Uri.UriSchemeHttp) || (scheme & SettingUriValidationAttribute.UriScheme.Http) != SettingUriValidationAttribute.UriScheme.Http) && (!(text == Uri.UriSchemeHttps) || (scheme & SettingUriValidationAttribute.UriScheme.Https) != SettingUriValidationAttribute.UriScheme.Https) && (!flag || (scheme & SettingUriValidationAttribute.UriScheme.Unc) != SettingUriValidationAttribute.UriScheme.Unc))
			{
				throw new ArgumentException("The Uri scheme isn't allowed", "newValue");
			}
		}
		return result;
	}
}
