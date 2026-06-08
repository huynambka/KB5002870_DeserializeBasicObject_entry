using System;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Administration;

internal sealed class BooleanSetting : GenericSetting<bool>
{
	internal override UIControlType ControlType => UIControlType.CheckBox;

	internal BooleanSetting()
	{
	}

	internal BooleanSetting(AccessServicesWebServiceApplication applicationObject)
		: base(applicationObject)
	{
		InitializeValue();
	}

	internal override void ValidateObjectValue(object value, bool throwException)
	{
		if (!(value is bool))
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
		bool value = ParseAndValidate(newValue);
		if (value.Equals(Value))
		{
			return false;
		}
		Value = value;
		return true;
	}

	protected override void ReportToSqm(SqmOperation sqmOperation, SettingSqmAttribute sqmAttribute)
	{
		SQMDP dataPoint = sqmAttribute.DataPoint;
		switch (sqmOperation)
		{
		case SqmOperation.Clear:
			SQM.SetDpValue(dataPoint, 0u);
			break;
		case SqmOperation.Set:
			SQM.SetDpBool(dataPoint, Value);
			break;
		case SqmOperation.Add:
			SQM.DpIncrementOne(dataPoint);
			break;
		default:
			throw new InvalidOperationException();
		}
	}

	private static bool ParseAndValidate(string newValue)
	{
		return bool.Parse(newValue);
	}
}
