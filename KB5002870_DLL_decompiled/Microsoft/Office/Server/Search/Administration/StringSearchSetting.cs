using System;

namespace Microsoft.Office.Server.Search.Administration;

internal class StringSearchSetting : SearchSetting
{
	internal StringSearchSetting(SearchServiceApplication searchApplication, SearchSettingDatabaseType dbType, string paramName, string defaultVal)
		: base(searchApplication, dbType, paramName, defaultVal)
	{
	}

	internal StringSearchSetting(SearchServiceApplication searchApplication, SearchSettingId id, string defaultVal)
		: base(searchApplication, id, defaultVal)
	{
	}

	protected override void SetSchemaParameter(object settingValue)
	{
		SearchAdminUtils.SetStringSchemaParameter(base.SearchApp, base.SettingName, ValidateAndConvertSettingValue(settingValue));
	}

	protected override object GetSchemaParameter()
	{
		return SearchAdminUtils.GetStringSchemaParameter(base.SearchApp, base.SettingName, (string)base.DefaultValue);
	}

	protected override void SetConfigParameter(object settingValue)
	{
		SearchAdminUtils.SetStringProperty(base.SearchApp, base.SettingName, ValidateAndConvertSettingValue(settingValue));
	}

	protected override object GetConfigParameter()
	{
		return SearchAdminUtils.GetStringProperty(base.SearchApp, base.SettingName, (string)base.DefaultValue);
	}

	private string ValidateAndConvertSettingValue(object settingValue)
	{
		if (settingValue == null)
		{
			throw new ArgumentNullException("settingValue");
		}
		if (settingValue is string result)
		{
			return result;
		}
		return settingValue.ToString();
	}
}
