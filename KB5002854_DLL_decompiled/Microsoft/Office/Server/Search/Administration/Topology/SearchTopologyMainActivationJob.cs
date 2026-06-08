using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal sealed class SearchTopologyMainActivationJob : SearchTopologyMainJobDefinition
{
	private SearchTopologyMainActivationJob(SearchServiceApplication application, SPServer server, SearchTopology topology, SearchTopologyOperation operation)
		: base(application, server, topology, operation)
	{
		((SPJobDefinition)this).Title = GenerateJobTitle(((SPPersistedObject)server).DisplayName);
	}

	public SearchTopologyMainActivationJob()
	{
	}

	public override void Execute(Guid contentDbId)
	{
		try
		{
			ClearJobData();
			SearchTopology searchTopology = base.SearchTopology;
			searchTopology.RunActivate(operationId);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			ReportException(ex2.Message + " (at " + ex2.StackTrace + ")");
		}
		finally
		{
			if (string.IsNullOrWhiteSpace(base.JobData.InternalException))
			{
				ULS.SendTraceTag(20739139u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTopologyMainActivationJob. Topology activation completed successfully for constellation {0}.", constellationName);
			}
			else
			{
				ULS.SendExceptionTag(20739140u, ULSCat.msoulscat_SEARCH_Admin, null, "SearchTopologyMainActivationJob.  Topology activation failed for constellation {0} with error : {1}", constellationName, base.JobData.InternalException);
			}
		}
	}
}
