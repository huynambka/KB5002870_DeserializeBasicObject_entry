using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal sealed class SearchTopologyMainSynchronizationJob : SearchTopologyMainJobDefinition
{
	private SearchTopologyMainSynchronizationJob(SearchServiceApplication application, SPServer server, SearchTopology topology, SearchTopologyOperation operation)
		: base(application, server, topology, operation)
	{
		((SPJobDefinition)this).Title = GenerateJobTitle(((SPPersistedObject)server).DisplayName);
	}

	public SearchTopologyMainSynchronizationJob()
	{
	}

	public override void Execute(Guid contentDbId)
	{
		List<Exception> list = new List<Exception>();
		try
		{
			ClearJobData();
			SearchTopology searchTopology = base.SearchTopology;
			if (searchTopology.ConstellationType == ConstellationTypes.Full)
			{
				SearchTopologyUtils.SynchronizeFullSearchTopology(searchTopology, base.SearchApplication, list, operationId);
			}
			else
			{
				SearchTopologyUtils.SynchronizeSearchTopologyCommon(searchTopology, base.SearchApplication, list, operationId, clearOperationWhenFinished: true);
			}
			ULS.SendTraceTag(20739149u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTopologyMainSynchronizationJob. Topology synchornization completed for constellation {0}, exceptions occured : {1} ", searchTopology.ConstellationName, list.Count);
			if (list.Any())
			{
				StringBuilder strExceptions = new StringBuilder();
				list.ForEach(delegate(Exception e)
				{
					strExceptions.AppendLine(e.ToString());
				});
				base.JobData.InternalException = strExceptions.ToString();
			}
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
				ULS.SendTraceTag(20739150u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTopologyMainSynchronizationJob. Topology synchronization completed successfully for constellation {0}.", constellationName);
			}
			else
			{
				ULS.SendExceptionTag(20739151u, ULSCat.msoulscat_SEARCH_Admin, null, "SearchTopologyMainSynchronizationJob. Topology synchronization failed for constellation {0} with error : {1}", constellationName, base.JobData.InternalException);
			}
		}
	}
}
