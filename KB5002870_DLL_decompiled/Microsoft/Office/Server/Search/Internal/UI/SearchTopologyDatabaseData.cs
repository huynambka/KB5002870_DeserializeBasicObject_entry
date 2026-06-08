using System.Data;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration.TopologyExport;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal class SearchTopologyDatabaseData
{
	internal const string DataColumnNameDatabaseName = "databaseName";

	internal const string DataColumnNameDatabaseType = "databaseType";

	internal const string DataColumnNameDatabaseServerName = "databaseServerName";

	private readonly TopologySettings topologySettings;

	private readonly DataTable topologyDatabaseDataTable;

	internal DataTable DatabaseDataTable => topologyDatabaseDataTable;

	internal SearchTopologyDatabaseData(TopologySettings topologySettings)
	{
		this.topologySettings = topologySettings;
		topologyDatabaseDataTable = new DataTable();
		topologyDatabaseDataTable.Locale = CultureInfo.InvariantCulture;
	}

	internal void PopulateDatabaseData()
	{
		topologyDatabaseDataTable.Columns.Add(new DataColumn("databaseName", typeof(string)));
		topologyDatabaseDataTable.Columns.Add(new DataColumn("databaseType", typeof(string)));
		topologyDatabaseDataTable.Columns.Add(new DataColumn("databaseServerName", typeof(string)));
		DatabaseSettings adminDatabase = topologySettings.AdminTopology.AdminDatabase;
		DataRow dataRow = topologyDatabaseDataTable.NewRow();
		dataRow["databaseName"] = adminDatabase.Name;
		dataRow["databaseType"] = StringResourceManager.GetString(LocStringId.SearchTopology_AdminDatabase_Name);
		dataRow["databaseServerName"] = adminDatabase.Server;
		topologyDatabaseDataTable.Rows.Add(dataRow);
		DatabaseSettings database = topologySettings.SearchSettingsTopology.Database;
		if (database.IsValid)
		{
			DataRow dataRow2 = topologyDatabaseDataTable.NewRow();
			dataRow2["databaseName"] = database.Name;
			dataRow2["databaseType"] = StringResourceManager.GetString(LocStringId.SearchTopology_SearchSettingsDatabase_Name);
			dataRow2["databaseServerName"] = database.Server;
			topologyDatabaseDataTable.Rows.Add(dataRow2);
		}
		foreach (AnalyticsReportingStoreSettings analyticsReportingStore in topologySettings.AnalyticsReportingStoreCollection.AnalyticsReportingStores)
		{
			AddDatabaseDataTableRow(analyticsReportingStore, StringResourceManager.GetString(LocStringId.SearchTopology_AnalyticsDatabase_Name));
		}
		foreach (CrawlStoreSettings crawlStore in topologySettings.CrawlTopology.CrawlStores)
		{
			AddDatabaseDataTableRow(crawlStore, StringResourceManager.GetString(LocStringId.SearchTopology_CrawlDatabase_Name));
		}
		foreach (LinksStoreSettings linksStore in topologySettings.CrawlTopology.LinksStores)
		{
			AddDatabaseDataTableRow(linksStore, StringResourceManager.GetString(LocStringId.SearchTopology_LinkDatabase_Name));
		}
	}

	private void AddDatabaseDataTableRow(DatabaseStoreSettings databaseSettings, string databaseType)
	{
		DataRow dataRow = topologyDatabaseDataTable.NewRow();
		dataRow["databaseName"] = databaseSettings.Database.Name;
		dataRow["databaseType"] = databaseType;
		dataRow["databaseServerName"] = databaseSettings.Database.Server;
		topologyDatabaseDataTable.Rows.Add(dataRow);
	}
}
