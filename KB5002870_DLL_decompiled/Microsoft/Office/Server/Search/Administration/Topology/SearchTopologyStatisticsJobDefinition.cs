using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using Microsoft.Ceres.CoreServices.Admin;
using Microsoft.Ceres.CoreServices.Services.Remoting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal sealed class SearchTopologyStatisticsJobDefinition : SearchJobDefinitionBase
{
	private ISearchTopologyManager manager;

	private ISearchTopologyManager Manager
	{
		get
		{
			if (manager == null)
			{
				manager = base.SearchApplication.SearchTopologyManager;
			}
			return manager;
		}
	}

	public SearchTopologyStatisticsJobDefinition()
	{
	}

	public SearchTopologyStatisticsJobDefinition(SearchServiceApplication application)
		: base(GetJobName(application), GetJobTitle(application), application, null, (SPJobLockType)0)
	{
		manager = application.SearchTopologyManager;
	}

	public static SearchTopologyStatisticsJobDefinition GetJob(SearchServiceApplication application)
	{
		return SearchJobDefinitionBase.GetJob<SearchTopologyStatisticsJobDefinition>(GetJobName(application));
	}

	private static string GetJobName(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, "SearchTopologyStatisticsJob-{0}", new object[1] { ((SPPersistedObject)application).Id.ToString() });
	}

	private static string GetJobTitle(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, "Search Topology Statistics - {0}", new object[1] { ((SPPersistedObject)application).DisplayName });
	}

	private IEnumerable<string> GetLocalNodeNames()
	{
		int num = 1;
		while (true)
		{
			try
			{
				IAdminServiceManagementAgent managementAgentClient = Manager.SystemManager.GetManagementAgentClient<IAdminServiceManagementAgent>(Manager.SystemManager.NodeName, "AdminService");
				IEnumerable<NodeInfo> source = managementAgentClient.AllNodesInfo();
				string serverName = ((SPPersistedObject)SPServer.Local).Name.ToUpper();
				return from x in source
					where x.Host.ToUpper() == serverName
					select x.Name;
			}
			catch (FaultException ex)
			{
				if (ex.Message.Contains("Admin service not on primary admin node") && num <= 3)
				{
					ULS.SendTraceTag(8255519u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Connected to AdminService which is not on the primary admin node. Reconnecting. Number of tries: {0}.", num);
					num++;
					Manager.Reconnect();
					continue;
				}
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(6673374u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Failed to obtain local node names. Number of tries: {0}. Exception: {1}", num, ex2);
				return Enumerable.Empty<string>();
			}
		}
	}

	private void LogNodeStatistics(string nodeName)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		IRemotingManagementAgent managementAgentClient = Manager.SystemManager.GetManagementAgentClient<IRemotingManagementAgent>(nodeName, "Remoting");
		RemotingStatisticsBundle val = managementAgentClient.BundleAndResetStatistics();
		SearchTopologyRemotingStatistics val2 = new SearchTopologyRemotingStatistics(val.ResetTime, nodeName, val.TotalConnectionRetries, val.TotalConnectionTimeouts, val.TotalEndpointRetries, val.TotalStaleServiceReferenceExceptions);
		((SPSimpleUsageEvent)val2).WriteLog();
		foreach (InvocationInfo invocationStatistic in val.InvocationStatistics)
		{
			if (!invocationStatistic.Identifier.EndsWith("*"))
			{
				SearchTopologyInvocationStatistics val3 = new SearchTopologyInvocationStatistics(val.ResetTime, nodeName, invocationStatistic.Identifier, (int)invocationStatistic.TotalExecutionCount, invocationStatistic.MinExecutionTime, invocationStatistic.MaxExecutionTime, invocationStatistic.AverageExecutionTime, invocationStatistic.AverageNetworkTime, invocationStatistic.MinTransmittedDataSize, invocationStatistic.MaxTransmittedDataSize, invocationStatistic.AverageTransmittedDataSize, invocationStatistic.TotalTransmittedDataSize, invocationStatistic.MinReceivedDataSize, invocationStatistic.MaxReceivedDataSize, invocationStatistic.AverageReceivedDataSize);
				((SPSimpleUsageEvent)val3).WriteLog();
			}
		}
	}

	protected override void ExecuteTimerJob()
	{
		try
		{
			foreach (string localNodeName in GetLocalNodeNames())
			{
				LogNodeStatistics(localNodeName);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6673375u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search Topology Statistics Job failed: {0}", ex);
		}
	}

	protected override void SetSchedule()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		((SPJobDefinition)this).Schedule = (SPSchedule)new SPHourlySchedule();
	}

	public static void EnsureJob(SearchServiceApplication application)
	{
		SearchJobDefinitionBase.EnsureSearchTimerJob(application, GetJobName(application), () => new SearchTopologyStatisticsJobDefinition(application));
	}
}
