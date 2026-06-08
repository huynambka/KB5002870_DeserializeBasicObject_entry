using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Setting : ICloneable
{
	private string key;

	private SettingType type;

	private string settingValue;

	private string defaultValue;

	[XmlAttribute]
	public virtual string Key
	{
		get
		{
			return key;
		}
		set
		{
			key = value;
		}
	}

	[XmlAttribute]
	public virtual SettingType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	[XmlAttribute]
	public virtual string Value
	{
		get
		{
			return settingValue;
		}
		set
		{
			settingValue = value;
		}
	}

	[XmlAttribute]
	public virtual string DefaultValue
	{
		get
		{
			return defaultValue;
		}
		set
		{
			defaultValue = value;
		}
	}

	public Setting()
	{
	}

	public Setting(string key, SettingType type, string settingValue, string defaultValue)
	{
		this.key = key;
		this.type = type;
		this.settingValue = settingValue;
		this.defaultValue = defaultValue;
	}

	public virtual object Clone()
	{
		return MemberwiseClone();
	}

	public virtual void CopyFrom(Setting setting)
	{
		if (setting == null)
		{
			throw new ArgumentNullException("setting");
		}
		key = setting.key;
		type = setting.type;
		settingValue = setting.settingValue;
		defaultValue = setting.defaultValue;
	}

	public virtual void Validate()
	{
		if (Key == null || Key.Trim().Length == 0 || key.Length > Constants.TextLength)
		{
			string msg = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidSetting"), new object[2]
			{
				"Key",
				GetType()
			});
			throw new BpmException(msg, ErrorCode.InvalidSetting);
		}
		if (DefaultValue != null && DefaultValue.Length > Constants.TextLength)
		{
			string msg2 = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_ExtInvalidSetting"), new object[3]
			{
				"DefaultValue",
				GetType(),
				Key
			});
			throw new BpmException(msg2, ErrorCode.ExtInvalidSetting);
		}
		if (Value == null || Value.Length > Constants.TextLength)
		{
			string msg3 = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_ExtInvalidSetting"), new object[3]
			{
				"Value",
				GetType(),
				Key
			});
			throw new BpmException(msg3, ErrorCode.ExtInvalidSetting);
		}
		try
		{
			if (SettingType.Integer == Type)
			{
				Convert.ToInt32(settingValue, CultureInfo.CurrentCulture);
			}
			if (SettingType.Boolean == Type)
			{
				Convert.ToBoolean(settingValue, CultureInfo.CurrentCulture);
			}
		}
		catch
		{
			string msg4 = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidSetting"), new object[2]
			{
				"Type",
				GetType()
			});
			throw new BpmException(msg4, ErrorCode.InvalidSetting);
		}
	}
}
