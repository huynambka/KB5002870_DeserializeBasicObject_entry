using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class QueryRequestDispatcher
{
	private readonly IndexNodeQueryServices services;

	private readonly bool encodedNodeName;

	public QueryRequestDispatcher(IndexNodeQueryServices services, bool encodedNodeName)
	{
		this.services = services;
		this.encodedNodeName = encodedNodeName;
	}

	public void DispatchQuerySession(QuerySession session, RequestLoadMap loadMap)
	{
		try
		{
			foreach (IQueryTask item in new List<IQueryTask>(session.AllTasks))
			{
				if (!item.SkipTask)
				{
					string indexNode = (encodedNodeName ? IndexSystemsQueryExecutor.GetServiceEndpoint(item.Request.IndexNodeName) : item.Request.IndexNodeName);
					QueryServiceProxy service = services.GetService(indexNode);
					session.IssuingRequest(item);
					loadMap?.AddTask(item);
					service.Run(item);
				}
			}
		}
		finally
		{
			session.AllRequestsIssued();
		}
	}

	public void DispatchQueryTask(IQueryTask queryTask, RequestLoadMap loadMap)
	{
		if (!queryTask.SkipTask)
		{
			IIndexNodeQueryRequest request = queryTask.Request;
			string indexNode = (encodedNodeName ? IndexSystemsQueryExecutor.GetServiceEndpoint(request.IndexNodeName) : request.IndexNodeName);
			QueryServiceProxy service = services.GetService(indexNode);
			queryTask.Session.IssuingRequest(queryTask);
			loadMap?.AddTask(queryTask);
			service.Run(queryTask);
		}
	}
}
