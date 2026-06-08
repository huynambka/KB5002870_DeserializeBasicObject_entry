using System.Collections.Generic;
using System.Data;
using System.Web;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.AppMonitoring.ApplicationPages;

public class AddMonitoredAppDataSource
{
	public const string Col_Name = "Name";

	public const string Col_ProductId = "ProductId";

	public const string Col_Source = "Source";

	public const string Col_IsCCG = "ISCCG";

	public const string Col_AssetId = "AssetId";

	public const string Col_Market = "Market";

	public DataView GetDisplayData(string searchWord)
	{
		AddMonitoredApp addMonitoredApp = HttpContext.Current.Handler as AddMonitoredApp;
		using DataTable dataTable = new DataTable();
		dataTable.Locale = SPContext.Current.Web.Locale;
		dataTable.Columns.Add(new DataColumn("Name", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ProductId", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Source", typeof(string)));
		dataTable.Columns.Add(new DataColumn("AssetId", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ISCCG", typeof(bool)));
		dataTable.Columns.Add(new DataColumn("Market", typeof(string)));
		if (!addMonitoredApp.MonitoredAppsReachedLimit)
		{
			List<MonitoredAppInfo> combinedAppList = addMonitoredApp.GetCombinedAppList(searchWord);
			foreach (MonitoredAppInfo item in combinedAppList)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Name"] = SPHttpUtility.HtmlEncode(item.AppName);
				dataRow["ProductId"] = item.ProductId.ToString();
				dataRow["Source"] = (item.CCGApp ? AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "multipages_CorporateCatalog") : AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "multipages_MarketPlace"));
				dataRow["ISCCG"] = item.CCGApp;
				dataRow["AssetId"] = (item.CCGApp ? string.Empty : item.AssetId);
				dataRow["Market"] = item.Market;
				dataTable.Rows.Add(dataRow);
			}
		}
		return dataTable.DefaultView;
	}
}
