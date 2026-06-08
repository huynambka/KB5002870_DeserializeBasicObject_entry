using System;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Administration;

internal class BooleanSearchSetting : SearchSetting
{
	internal BooleanSearchSetting(SearchServiceApplication searchApplication, SearchSettingDatabaseType dbType, string paramName, bool defaultVal)
		: base(searchApplication, dbType, paramName, defaultVal)
	{
	}

	internal BooleanSearchSetting(SearchServiceApplication searchApplication, SearchSettingId id, bool defaultVal)
		: base(searchApplication, id, defaultVal)
	{
	}

	protected override void SetSchemaParameter(object settingValue)
	{
		SearchAdminUtils.SetBoolSchemaParameter(base.SearchApp, base.SettingName, ValidateAndConvertSettingValue(settingValue));
	}

	protected override object GetSchemaParameter()
	{
		return SearchAdminUtils.GetBoolSchemaParameter(base.SearchApp, base.SettingName, (bool)base.DefaultValue);
	}

	protected override void SetConfigParameter(object settingValue)
	{
		SearchAdminUtils.SetBoolProperty(base.SearchApp, base.SettingName, ValidateAndConvertSettingValue(settingValue));
	}

	protected override object GetConfigParameter()
	{
		return SearchAdminUtils.GetBoolProperty(base.SearchApp, base.SettingName, (bool)base.DefaultValue);
	}

	private static bool ValidateAndConvertSettingValue(object settingValue)
	{
		if (settingValue == null)
		{
			throw new ArgumentNullException("settingValue");
		}
		return Convert.ToBoolean(settingValue, CultureInfo.InvariantCulture);
	}
}
