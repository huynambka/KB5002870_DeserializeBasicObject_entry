using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Access.Services.DataServer.WebService;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.SharedClient;

namespace Microsoft.Office.Access.Services.DataServer.RequestHandler;

internal static class NavBarSettingsHelper
{
	public static NavBarSettings AddFormToNavBar(NavBarSettingsObject persistedSettings, string formName)
	{
		NavBarSettings navBarSettings = BuildNavBarSettingsFromAccessObject(persistedSettings);
		List<DataSourceInfo> list = navBarSettings.DataSourceInfos.ToList();
		list.AddRange(CreateNewDataSourceInfos(formName));
		navBarSettings.DataSourceInfos = list.ToArray();
		return navBarSettings;
	}

	public static List<DataSourceInfo> CreateNewDataSourceInfos(string formName)
	{
		CultureInfo culture = ContextScope.Current.Application.Culture;
		List<DataSourceInfo> list = new List<DataSourceInfo>();
		DataSourceInfo dataSourceInfo = new DataSourceInfo();
		dataSourceInfo.InternalName = formName;
		bool flag = string.Equals(formName, StringManager.GetString(StringManager.StringId.AlchemyDefaultFormNameForServer), StringComparison.Ordinal);
		dataSourceInfo.DisplayName = (flag ? StringManager.GetString(StringManager.StringId.AlchemyEntryFormNameForServer) : formName);
		dataSourceInfo.Hidden = false;
		dataSourceInfo.Forms = new FormInfo[1];
		dataSourceInfo.Forms[0] = GetNewFormInfo(formName, formName, 3, hidden: false);
		list.Add(dataSourceInfo);
		DataSourceInfo dataSourceInfo2 = new DataSourceInfo();
		dataSourceInfo2.InternalName = string.Format(culture, StringManager.GetString(StringManager.StringId.AlchemyListViewNameSuffixForServer), new object[1] { formName });
		dataSourceInfo2.DisplayName = (flag ? StringManager.GetString(StringManager.StringId.AlchemyListDisplayNameForServer) : string.Format(culture, StringManager.GetString(StringManager.StringId.AlchemyListDisplayNameSuffixForServer), new object[1] { formName }));
		dataSourceInfo2.Hidden = false;
		dataSourceInfo2.Forms = new FormInfo[2];
		dataSourceInfo2.Forms[0] = GetNewFormInfo(string.Format(culture, StringManager.GetString(StringManager.StringId.AlchemyListDisplayNameSuffixForServer), new object[1] { formName }), string.Format(culture, StringManager.GetString(StringManager.StringId.AlchemyListViewNameSuffixForServer), new object[1] { formName }), 0, hidden: false);
		dataSourceInfo2.Forms[1] = GetNewFormInfo("", string.Format(culture, StringManager.GetString(StringManager.StringId.AlchemyDatasheetViewNameSuffixForServer), new object[1] { formName }), 1, hidden: true);
		list.Add(dataSourceInfo2);
		return list;
	}

	private static FormInfo GetNewFormInfo(string displayName, string internalName, int viewType, bool hidden)
	{
		FormInfo formInfo = new FormInfo();
		formInfo.DisplayName = displayName;
		formInfo.Name = internalName;
		formInfo.FormType = viewType;
		formInfo.Hidden = hidden;
		formInfo.IsAlchemyForm = true;
		return formInfo;
	}

	private static NavBarSettings BuildNavBarSettingsFromAccessObject(NavBarSettingsObject settingsObject)
	{
		NavBarSettings navBarSettings = new NavBarSettings();
		bool hasOnStartMacro = false;
		DataSourceInfo[] array = null;
		if (settingsObject != null)
		{
			List<DataSourceInfo> infos = null;
			AccessObjectSprocHelper.ParseNavBarSettings(settingsObject.Definition, out infos, out hasOnStartMacro);
			array = infos.ToArray();
			navBarSettings.Version = settingsObject.Version;
			navBarSettings.ID = settingsObject.ID;
		}
		else
		{
			array = new DataSourceInfo[0];
			navBarSettings.Version = "";
			navBarSettings.ID = -1;
		}
		navBarSettings.DataSourceInfos = array;
		navBarSettings.HasOnStartMacro = hasOnStartMacro;
		return navBarSettings;
	}
}
