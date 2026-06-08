using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal sealed class SearchTopologyMainRemoveAllNodesJob : SearchTopologyMainJobDefinition
{
	private SearchTopologyMainRemoveAllNodesJob(SearchServiceApplication application, SPServer server, SearchTopology topology, SearchTopologyOperation operation)
		: base(application, server, topology, operation)
	{
		((SPJobDefinition)this).Title = GenerateJobTitle(((SPPersistedObject)server).DisplayName);
	}

	public SearchTopologyMainRemoveAllNodesJob()
	{
	}

	public override void Execute(Guid contentDbId)
	{
		try
		{
			ClearJobData();
			SearchTopology searchTopology = base.SearchTopology;
			IEnumerable<SPServer> searchTopologyServers = SearchTopologyUtils.GetSearchTopologyServers(base.SearchApplication, searchTopology.ConstellationName);
			bool flag = SearchTopologyUtils.RemoveAllNodes(operationId, base.SearchApplication, searchTopologyServers, searchTopology.ConstellationName);
			base.JobData.PutJobResult("cleanupCompletelySuccessful", flag);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			base.JobData.PutJobResult("cleanupCompletelySuccessful", false);
			ReportException(ex2.Message + " (at " + ex2.StackTrace + ")");
		}
		finally
		{
			if (string.IsNullOrWhiteSpace(base.JobData.InternalException))
			{
				ULS.SendTraceTag(20739147u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTopologyMainRemoveAllNodesJob. Topology removal completed successfully for constellation {0}.", constellationName);
			}
			else
			{
				ULS.SendExceptionTag(20739148u, ULSCat.msoulscat_SEARCH_Admin, null, "SearchTopologyMainRemoveAllNodesJob.  Topology removal failed for constellation {0} with error : {1}", constellationName, base.JobData.InternalException);
			}
		}
	}
}
