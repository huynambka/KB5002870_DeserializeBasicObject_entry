using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.Office.Server.Search.SearchSettings.DatabaseSession;

namespace Microsoft.Office.Server.Search.Administration;

internal interface ISearchServiceApplicationAccessor
{
	SearchApi SearchApi { get; }

	SearchApi SettingsSearchApi { get; }

	string ApplicationName { get; }

	bool QueryGraph { get; set; }

	ISearchTopology ActiveTopology { get; }

	List<SearchSetting> SearchSettings { get; }

	SearchTopologyManager SearchTopologyManager { get; }

	DataTable CrawlStatisticsByContentSource { get; }

	List<int> PluggableSecurityTrimmerIds { get; set; }

	Guid SearchServiceApplicationId { get; }

	IDbSession SearchAdminDatabaseSqlSession { get; }

	DbSessionConfig SearchSettingsDbSessionConfig { get; }

	bool SearchSettingsDebugLogging { get; }

	bool QuerySuggestionsEnabled { get; }

	int HeadQueryFrequencyThreshold { get; }

	SearchService SearchService { get; }

	AbstractSystemClient GetSystemClient(IList<Uri> systemManagerLocations = null);

	int IsPaused();

	bool isNullSsa();
}
