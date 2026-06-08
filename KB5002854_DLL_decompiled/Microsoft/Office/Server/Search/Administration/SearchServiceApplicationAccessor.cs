using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.Office.Server.Search.SearchSettings.DatabaseSession;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class SearchServiceApplicationAccessor : ISearchServiceApplicationAccessor
{
	private readonly Guid ssaId;

	private readonly SearchServiceApplication ssa;

	public SearchApi SearchApi => Ssa.SearchApi;

	public SearchApi SettingsSearchApi => Ssa.SettingsSearchApi;

	public string ApplicationName => Ssa.ApplicationName;

	public bool QueryGraph
	{
		get
		{
			return Ssa.QueryGraph;
		}
		set
		{
			Ssa.QueryGraph = value;
		}
	}

	public ISearchTopology ActiveTopology => Ssa.ActiveTopology;

	public List<SearchSetting> SearchSettings => Ssa.SearchSettings;

	public SearchTopologyManager SearchTopologyManager => Ssa.SearchTopologyManager;

	public DataTable CrawlStatisticsByContentSource => new CrawlLog(Ssa).GetCrawlStatisticsByContentSource();

	public List<int> PluggableSecurityTrimmerIds
	{
		get
		{
			return Ssa.PluggableSecurityTrimmerIds;
		}
		set
		{
			Ssa.PluggableSecurityTrimmerIds = value;
		}
	}

	private SearchServiceApplication Ssa => SearchServiceApplication.GetApplication(ssaId) ?? ssa;

	public Guid SearchServiceApplicationId => ssaId;

	public IDbSession SearchAdminDatabaseSqlSession => Ssa.SearchAdminDatabase.FailoverSqlSession;

	public DbSessionConfig SearchSettingsDbSessionConfig
	{
		get
		{
			if (SearchAdminUtils.IsSpo())
			{
				return new DbSessionConfig(DbSessionType.FailoverSqlSession, Ssa.SearchSettingsDatabaseConnectionString);
			}
			return new DbSessionConfig(DbSessionType.FailoverSqlSession, Ssa.SearchAdminDatabaseConnectionString);
		}
	}

	public bool SearchSettingsDebugLogging => Ssa.SearchSettingsDebugLogging;

	bool ISearchServiceApplicationAccessor.QuerySuggestionsEnabled => Ssa.QuerySuggestionsEnabled;

	int ISearchServiceApplicationAccessor.HeadQueryFrequencyThreshold => Ssa.HeadQueryFrequencyThreshold;

	SearchService ISearchServiceApplicationAccessor.SearchService => Ssa.SearchService;

	internal SearchServiceApplicationAccessor(SearchServiceApplication ssa)
	{
		ssaId = ((SPPersistedObject)ssa).Id;
		this.ssa = ssa;
	}

	public AbstractSystemClient GetSystemClient(IList<Uri> systemManagerLocations = null)
	{
		return (AbstractSystemClient)(object)Ssa.GetSystemClient(systemManagerLocations);
	}

	public int IsPaused()
	{
		return Ssa.IsPaused();
	}

	public bool isNullSsa()
	{
		return (SPPersistedObject)(object)Ssa == (SPPersistedObject)null;
	}
}
