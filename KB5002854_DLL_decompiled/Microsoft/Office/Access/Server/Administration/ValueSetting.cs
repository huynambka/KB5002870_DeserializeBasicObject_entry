using System;
using Microsoft.Office.Access.Server.MossHost;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Administration;

internal abstract class ValueSetting : SettingBase
{
	internal enum UIControlType
	{
		TextBox,
		RadioButton,
		CheckBox
	}

	internal enum SqmOperation
	{
		Clear,
		Add,
		Set
	}

	internal readonly char[] Space = new char[1] { ' ' };

	internal abstract object ValueAsObject { get; }

	internal virtual UIControlType ControlType => UIControlType.TextBox;

	internal ValueSetting()
	{
	}

	internal ValueSetting(AccessServerWebServiceApplication applicationObject)
		: base(applicationObject)
	{
	}

	internal abstract void SetValueDirect(object newValue);

	internal abstract void InitializeValue();

	internal abstract void UpdateValue();

	internal abstract void ValidateObjectValue(object value, bool throwException);

	internal bool IsValid(string value)
	{
		try
		{
			ValidateValue(value.TrimEnd(Space));
			ULS.SendTraceTag(963457381u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "ValueSetting.IsValid: Validation succeeded for setting {0} of group {1}", base.ArgumentName, base.GroupName);
			return true;
		}
		catch (Exception ex)
		{
			if (ex is FormatException || ex is OverflowException || ex is ArgumentException || ex is UriFormatException || ex is SettingException)
			{
				ULS.SendTraceTag(963457382u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "ValueSetting.IsValid: Validation failed for setting {0} of group {1}. The value validated was: {2}", base.ArgumentName, base.GroupName, value);
				return false;
			}
			throw;
		}
	}

	internal void SetValue(string newValue)
	{
		try
		{
			if (SetValueInternal(newValue.TrimEnd(Space)))
			{
				SetDirty();
				ULS.SendTraceTag(963457383u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "ValueSetting.SetValue: Successfully update in memory setting {0} of group {1}. New value='{2}'.", base.ArgumentName, base.GroupName, newValue);
			}
			else
			{
				ULS.SendTraceTag(963457384u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "ValueSetting.SetValue: Setting {0} of group {1} not updated since setting original value matches the new value being set. Value='{2}'.", base.ArgumentName, base.GroupName, newValue);
			}
		}
		catch (Exception ex)
		{
			if (ex is FormatException || ex is OverflowException || ex is ArgumentException || ex is UriFormatException)
			{
				ULS.SendTraceTag(963457385u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "ValueSetting.SetValue: Failed updating setting {0} of group {1}. New value: {2}", base.ArgumentName, base.GroupName, newValue);
				throw new SettingException(AccessServerMessageId.SettingValidationFailed, newValue);
			}
			ULS.SendTraceTag(963457386u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Unexpected, "ValueSetting.SetValue: Failed. The following unexpected exception was caught: {0}", ex);
			throw;
		}
	}

	internal override void SetDefaultValue()
	{
		SettingDefaultValueAttribute attribute = GetAttribute<SettingDefaultValueAttribute>();
		SetValue(attribute.Default);
	}

	internal abstract string Serialize();

	internal abstract void Deserialize(string context);

	internal void ReportToSqm(SqmOperation sqmOperation)
	{
		if (TryGetAttribute<SettingSqmAttribute>(out var attribute))
		{
			ReportToSqm(sqmOperation, attribute);
		}
	}

	internal override void ReportToSqm()
	{
		ReportToSqm(SqmOperation.Set);
	}

	protected abstract void ValidateValue(string value);

	protected abstract bool SetValueInternal(string newValue);

	protected virtual void ReportToSqm(SqmOperation sqmOperation, SettingSqmAttribute sqmAttribute)
	{
	}
}
