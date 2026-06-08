using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration.TopologyExport;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class SearchDatabaseTopologySettings
{
	internal List<DatabaseSettings> CrawlDatabaseSettingsList { get; private set; }

	internal List<DatabaseSettings> LinkDatabaseSettingsList { get; private set; }

	internal List<DatabaseSettings> AnalyticsReportingDatabaseSettingsList { get; private set; }

	internal List<DatabaseSettings> PropertyDatabaseSettingsList { get; private set; }

	internal DatabaseSettings AdminSearchDatabaseSettings { get; set; }

	internal DatabaseSettings SearchSettingsDatabaseSettings { get; set; }

	internal SearchDatabaseTopologySettings()
	{
		CrawlDatabaseSettingsList = new List<DatabaseSettings>();
		LinkDatabaseSettingsList = new List<DatabaseSettings>();
		AnalyticsReportingDatabaseSettingsList = new List<DatabaseSettings>();
		PropertyDatabaseSettingsList = new List<DatabaseSettings>();
	}
}
