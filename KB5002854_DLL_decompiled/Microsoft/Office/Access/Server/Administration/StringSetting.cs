using System;
using System.Globalization;

namespace Microsoft.Office.Access.Server.Administration;

internal class StringSetting : GenericSetting<string>
{
	internal StringSetting()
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

	private string ParseAndValidate(string newValue)
	{
		SettingStringValidationAttribute attribute = GetAttribute<SettingStringValidationAttribute>();
		if (newValue.Length >= attribute.MinLength && newValue.Length <= attribute.MaxLength)
		{
			return newValue;
		}
		throw new ArgumentException("The string length isn't allowed", "newValue");
	}
}
