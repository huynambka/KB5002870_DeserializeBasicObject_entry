using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.AppMonitoring.ApplicationPages;

public class MonitoredAppsDataSource
{
	public const string Col_Name = "Name";

	public const string Col_AppId = "AppId";

	public const string Col_AssetId = "AssetId";

	public const string Col_Source = "Source";

	public const string Col_ListItemId = "ListItemId";

	public const string Col_EntPurchased = "EntPurchased";

	public const string Col_EntUsed = "EntUsed";

	public const string Col_InstallCount = "InstallCount";

	public const string Col_Errors = "Errors";

	public const string Col_Status = "Status";

	public const string Col_ccgAppQueryStr = "ccgAppQueryStr";

	public DataView GetDisplayData()
	{
		MonitoredApps monitoredApps = HttpContext.Current.Handler as MonitoredApps;
		if (monitoredApps.servicesStatus != AppMonPagesUtil.SearchServiceStatus.SearchAndAnalytics)
		{
			return null;
		}
		return GetDisplayData(SPContext.Current.Web);
	}

	internal DataView GetDisplayData(SPWeb web)
	{
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Invalid comparison between Unknown and I4
		using DataTable dataTable = new DataTable();
		dataTable.Locale = web.Locale;
		dataTable.Columns.Add(new DataColumn("Name", typeof(string)));
		dataTable.Columns.Add(new DataColumn("AppId", typeof(string)));
		dataTable.Columns.Add(new DataColumn("AssetId", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Source", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ListItemId", typeof(string)));
		dataTable.Columns.Add(new DataColumn("EntPurchased", typeof(string)));
		dataTable.Columns.Add(new DataColumn("EntUsed", typeof(string)));
		dataTable.Columns.Add(new DataColumn("InstallCount", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Errors", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Status", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ccgAppQueryStr", typeof(string)));
		MonitoredAppsListHelper val = new MonitoredAppsListHelper(web);
		List<MonitoredAppData> displayData = val.GetDisplayData();
		uint lCID = (uint)CultureInfo.CurrentUICulture.LCID;
		foreach (MonitoredAppData item in displayData)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["Name"] = SPHttpUtility.HtmlEncode(SPHttpUtility.HtmlDecode(item.Name));
			dataRow["AppId"] = item.AppId.ToString();
			dataRow["AssetId"] = item.AssetId;
			dataRow["Source"] = SPUtility.GetLocalizedString("$Resources:core,MonitoredAppsList_Source_" + ((object)item.Source).ToString(), "core", lCID);
			dataRow["ListItemId"] = item.ListItemId;
			dataRow["ccgAppQueryStr"] = ((!string.IsNullOrEmpty(item.AssetId)) ? string.Empty : ("&isCCG=1&appName=" + SPHttpUtility.UrlKeyValueEncode(item.Name)));
			if ((int)item.Source == 1)
			{
				dataRow["EntPurchased"] = "-";
				dataRow["EntUsed"] = "-";
			}
			else if (item.EntitlementsPurchased < 0)
			{
				object value = (dataRow["EntUsed"] = SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,MonitoredApps_UnlimitedLicenseText", "core", lCID)));
				dataRow["EntPurchased"] = value;
			}
			else
			{
				dataRow["EntPurchased"] = item.EntitlementsPurchased.ToString(CultureInfo.CurrentCulture);
				dataRow["EntUsed"] = item.EntitlementsUsed.ToString(CultureInfo.CurrentCulture);
			}
			dataRow["InstallCount"] = ((item.InstallCount <= 0) ? "0" : item.InstallCount.ToString(CultureInfo.CurrentCulture));
			dataRow["Errors"] = item.RuntimeErrorCount;
			dataRow["Status"] = item.Status;
			dataTable.Rows.Add(dataRow);
		}
		return dataTable.DefaultView;
	}
}
