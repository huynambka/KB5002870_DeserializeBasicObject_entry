using System;
using System.Globalization;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

public class OsiMockSetting<T> : AOsiSetting<T>
{
	private T _mockedValue;

	public T MockedValue
	{
		get
		{
			return _mockedValue;
		}
		set
		{
			_mockedValue = value;
			OnChanged?.Invoke(this, new SettingChangedEventArgs(base.BrsName));
		}
	}

	public override T CurrentValue
	{
		get
		{
			if (ShouldThrowSettingNotDefined)
			{
				throw new SettingNotDefinedException(string.Format(CultureInfo.InvariantCulture, "Mocked setting '{0}' not defined or of the wrong type.", new object[1] { base.BrsName }));
			}
			return _mockedValue;
		}
		set
		{
			MockedValue = value;
		}
	}

	public bool ShouldThrowSettingNotDefined { get; set; }

	public override event EventHandler<SettingChangedEventArgs> OnChanged;

	public OsiMockSetting(string brsName, string codeName, string description, T defaultValue, string defaultValueString, bool brsEnabled = true, bool iniEnabled = false, bool isSecret = false)
		: base(brsName, codeName, description, defaultValue, defaultValueString, brsEnabled, iniEnabled, isSecret)
	{
		_mockedValue = defaultValue;
	}
}
