using System;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Administration;

internal class FloatSearchSetting : SearchSetting
{
	private float minValue;

	private float maxValue;

	internal FloatSearchSetting(SearchServiceApplication searchApplication, SearchSettingDatabaseType dbType, string paramName, float defaultVal, float minVal, float maxVal)
		: base(searchApplication, dbType, paramName, defaultVal)
	{
		minValue = minVal;
		maxValue = maxVal;
	}

	internal FloatSearchSetting(SearchServiceApplication searchApplication, SearchSettingId id, float defaultVal, float minVal, float maxVal)
		: this(searchApplication, id.DatabaseTable, id.Name, defaultVal, minVal, maxVal)
	{
	}

	protected override void SetSchemaParameter(object settingValue)
	{
		SearchAdminUtils.SetFloatSchemaParameter(base.SearchApp, base.SettingName, ValidateAndConvertSettingValue(settingValue));
	}

	protected override object GetSchemaParameter()
	{
		return SearchAdminUtils.GetFloatSchemaParameter(base.SearchApp, base.SettingName, (float)base.DefaultValue);
	}

	protected override void SetConfigParameter(object settingValue)
	{
		SearchAdminUtils.SetFloatProperty(base.SearchApp, base.SettingName, ValidateAndConvertSettingValue(settingValue));
	}

	protected override object GetConfigParameter()
	{
		return SearchAdminUtils.GetFloatProperty(base.SearchApp, base.SettingName, (float)base.DefaultValue);
	}

	private float ValidateAndConvertSettingValue(object settingValue)
	{
		if (settingValue == null)
		{
			throw new ArgumentNullException("settingValue");
		}
		float num = Convert.ToSingle(settingValue, CultureInfo.InvariantCulture);
		if (num < minValue || num > maxValue)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchSetting_InvalidValueRange), num.ToString(CultureInfo.InvariantCulture), minValue.ToString(CultureInfo.InvariantCulture), maxValue.ToString(CultureInfo.InvariantCulture), base.DisplayName));
		}
		return num;
	}
}
