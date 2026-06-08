using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

[Guid("CFC3FF58-BA0C-4FAF-88DA-7751C38A7327")]
internal sealed class SearchTopologyRemoveAllNodesJobDefinition : SPJobDefinition
{
	[Persisted]
	private string systemName;

	[Persisted]
	private Guid applicationId;

	private SearchServiceApplication application;

	private SearchServiceApplication SearchApplication => application ?? (application = ((SPPersistedObject)this).Farm.GetObject(applicationId) as SearchServiceApplication);

	public SearchTopologyRemoveAllNodesJobDefinition()
	{
	}

	public SearchTopologyRemoveAllNodesJobDefinition(SearchServiceApplication application, string systemName, SPServer server)
		: base(GetJobName(systemName), (SPService)(object)SearchService.Service, server, (SPJobLockType)0)
	{
		this.systemName = systemName;
		applicationId = ((SPPersistedObject)application).Id;
		((SPJobDefinition)this).Title = GetJobTitle(systemName);
		((SPPersistedObject)this).Name = GetJobName(systemName);
	}

	public override void Execute(Guid contentDbId)
	{
		IEnumerable<SPServer> searchTopologyServers = SearchTopologyUtils.GetSearchTopologyServers(SearchApplication, systemName);
		bool flag = SearchTopologyUtils.RemoveAllNodes(searchTopologyServers, systemName);
		SearchTopologyRemoveAllNodesReturnValueData instance = SearchTopologyRemoveAllNodesReturnValueData.GetInstance(SearchApplication, systemName);
		instance.ReturnValue = flag;
		((SPPersistedObject)instance).Update();
		ULS.SendTraceTag(19011220u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Job {0} executing finished. Cleanup was successful : {1}.", GetJobName(systemName), flag);
	}

	public static SearchTopologyRemoveAllNodesJobDefinition GetJob(string systemName)
	{
		return ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)SearchService.Service).JobDefinitions).GetValue<SearchTopologyRemoveAllNodesJobDefinition>(GetJobName(systemName));
	}

	public void DeleteJob()
	{
		((SPPersistedObject)this).Delete();
		((SPPersistedObject)this).Unprovision();
		((SPPersistedObject)this).Uncache();
	}

	public static string GetJobName(string systemName)
	{
		return "Search-Topology-RemoveAllNodesJob-" + systemName;
	}

	public static string GetJobTitle(string systemName)
	{
		return "Search-Topology-RemoveAllNodesTimerJobName-" + systemName;
	}
}
