using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Administration;

internal class EnumSetting<T> : GenericSetting<T>
{
	internal override UIControlType ControlType => UIControlType.RadioButton;

	internal EnumSetting()
	{
	}

	internal override void ValidateObjectValue(object value, bool throwException)
	{
		try
		{
			_ = (T)value;
		}
		catch (InvalidCastException)
		{
			throw new SettingException(AccessServerMessageId.SettingValidationFailed, value.ToString());
		}
	}

	protected override void ValidateValue(string value)
	{
		ParseAndValidate(value);
	}

	protected override bool SetValueInternal(string newValue)
	{
		T value = ParseAndValidate(newValue);
		if (value.Equals(Value))
		{
			return false;
		}
		Value = value;
		return true;
	}

	protected override void ReportToSqm(SqmOperation sqmOperation, SettingSqmAttribute sqmAttribute)
	{
		SettingSqmAttribute attribute;
		switch (sqmOperation)
		{
		case SqmOperation.Clear:
		{
			foreach (Enum value in Enum.GetValues(typeof(T)))
			{
				if (SettingSqmAttribute.TryGetAttribute(value, out attribute))
				{
					SQM.SetDpValue(attribute.DataPoint, 0u);
				}
			}
			break;
		}
		case SqmOperation.Set:
			SQM.SetDpValue(sqmAttribute.DataPoint, Convert.ToUInt32(Value, CultureInfo.InvariantCulture));
			break;
		case SqmOperation.Add:
			if (SettingSqmAttribute.TryGetAttribute(ValueAsObject as Enum, out attribute))
			{
				SQM.DpIncrementOne(attribute.DataPoint);
			}
			break;
		default:
			throw new InvalidOperationException();
		}
	}

	private static T ParseAndValidate(string newValue)
	{
		return (T)ManagementCommandLineAttribute.StringToEnum(typeof(T), newValue);
	}
}
