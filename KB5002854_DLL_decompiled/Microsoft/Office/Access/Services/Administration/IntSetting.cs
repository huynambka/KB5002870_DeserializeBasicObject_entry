using System;
using System.Globalization;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Administration;

internal sealed class IntSetting : GenericSetting<int>
{
	internal IntSetting()
	{
	}

	internal IntSetting(AccessServicesWebServiceApplication applicationObject)
		: base(applicationObject)
	{
	}

	internal override void ValidateObjectValue(object value, bool throwException)
	{
		int value2;
		try
		{
			value2 = (int)value;
		}
		catch (InvalidCastException)
		{
			throw new SettingException(AccessServerMessageId.SettingValidationFailed, value.ToString());
		}
		ValidateNewValue(value2, throwException);
	}

	internal bool IsValid(int value)
	{
		return IsValidValue(value);
	}

	internal bool ValidateNewValue(int value, bool throwException)
	{
		bool flag = IsValidValue(value);
		if (!flag)
		{
			ULS.SendTraceTag(403604u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "IntSetting.ValidateNewValue: Failed updating setting {0} of group {1}. New value: {2}", base.ArgumentName, base.GroupName, value.ToString(CultureInfo.InvariantCulture));
			if (throwException)
			{
				throw new SettingException(AccessServerMessageId.SettingValidationFailed, value.ToString(CultureInfo.InvariantCulture));
			}
		}
		return flag;
	}

	protected override void ValidateValue(string value)
	{
		ParseAndValidate(value);
	}

	protected override bool SetValueInternal(string newValue)
	{
		int value = ParseAndValidate(newValue);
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
		{
			uint value = (uint)Value;
			SQM.SetDpValue(dataPoint, value);
			break;
		}
		case SqmOperation.Add:
			throw new InvalidOperationException();
		default:
			throw new InvalidOperationException();
		}
	}

	private int ParseAndValidate(string newValue)
	{
		int num = int.Parse(newValue, CultureInfo.InvariantCulture);
		ValidateNewValue(num, throwException: true);
		return num;
	}

	private bool IsValidValue(int newValue)
	{
		SettingIntValidationAttribute attribute = GetAttribute<SettingIntValidationAttribute>();
		if (newValue < attribute.Min || newValue > attribute.Max)
		{
			return newValue == attribute.Irregular;
		}
		return true;
	}
}
