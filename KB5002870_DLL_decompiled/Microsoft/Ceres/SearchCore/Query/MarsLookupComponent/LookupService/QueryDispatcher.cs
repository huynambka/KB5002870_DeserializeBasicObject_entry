using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.CoreServices.Transport;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Search.QueryService;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

[ServiceBehavior(InstanceContextMode = InstanceContextMode.Single, IncludeExceptionDetailInFaults = true, ConcurrencyMode = ConcurrencyMode.Multiple)]
internal class QueryDispatcher : IIndexNodeQueryService
{
	private readonly IndexNodeQueryClients clients;

	private readonly RequestHandler requestHandler = new RequestHandler();

	private readonly MarsLookupService lookupService;

	private readonly IWcfTransportConfigurator transportConfigurator;

	private readonly string localClientEndpoint;

	public IIndexNodeQueryClient LocalClient { get; set; }

	public QueryDispatcher(MarsLookupService marsLookupService, string localClientEndpoint, IWcfTransportConfigurator transportConfigurator)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		lookupService = marsLookupService;
		this.localClientEndpoint = localClientEndpoint;
		this.transportConfigurator = transportConfigurator;
		clients = new IndexNodeQueryClients((Func<IIndexNodeQueryRequest, Tuple<IIndexNodeQueryClient, string>>)ResolveClient);
		requestHandler.DoProcessRequest = DoProcessRequest;
		RequestHandler obj = requestHandler;
		Action<IIndexNodeQueryRequest, Exception> doProcessError = delegate(IIndexNodeQueryRequest x, Exception y)
		{
			ULS.SendTraceTag(8746206u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Failure during processing: {0}", new object[1] { Logs.ExceptionInfo(y) });
			clients.SendQueryFailed(x, y);
		};
		obj.DoProcessError = doProcessError;
	}

	public void BeginExecuteQuery(List<IIndexNodeQueryRequest> requests)
	{
		if (requests == null)
		{
			return;
		}
		foreach (IIndexNodeQueryRequest request in requests)
		{
			request.QueuedForExecution();
			requestHandler.Put(request);
		}
	}

	private void DoProcessRequest(IIndexNodeQueryRequest indexNodeQueryRequest)
	{
		bool flag = false;
		try
		{
			if (ULS.CorrelationGet() != indexNodeQueryRequest.CorrelationId)
			{
				ULS.CorrelationStart(indexNodeQueryRequest.CorrelationId);
				flag = true;
			}
			ULS.SendTraceTag(9196367u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, $"IndexSystem dispatch request {indexNodeQueryRequest} received from {IndexSystemsQueryExecutor.GetClientName(indexNodeQueryRequest.IndexNodeName)}");
			if (indexNodeQueryRequest is ExecuteQueryRequest<ExecuteQueryParameters> request)
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				IndexSystemQueryResult val = lookupService.ExecuteIndexSystemQuery(request);
				stopwatch.Stop();
				val.IndexSystemTime = stopwatch.ElapsedMilliseconds;
				SendQueryCompleted(indexNodeQueryRequest, (AbstractQueryResult)(object)val);
				return;
			}
			DictionaryFrequencyRequest val2 = (DictionaryFrequencyRequest)(object)((indexNodeQueryRequest is DictionaryFrequencyRequest) ? indexNodeQueryRequest : null);
			if (val2 != null)
			{
				DictionaryFrequencyResult result = lookupService.ExecuteIndexSystemDictionaryFrequency(val2);
				SendQueryCompleted(indexNodeQueryRequest, (AbstractQueryResult)(object)result);
				return;
			}
			TermStatisticsRequest val3 = (TermStatisticsRequest)(object)((indexNodeQueryRequest is TermStatisticsRequest) ? indexNodeQueryRequest : null);
			if (val3 != null)
			{
				IndexSystemTermStatisticsResult result2 = lookupService.ExecuteIndexSystemTermStatistics(val3);
				SendQueryCompleted(indexNodeQueryRequest, (AbstractQueryResult)(object)result2);
				return;
			}
			if (indexNodeQueryRequest is ExecuteQueryRequest<ExecuteIndexSystemGraphQueryParameters> request2)
			{
				ExecuteGraphQueryResult result3 = lookupService.ExecuteIndexSystemGraphQuery(request2);
				SendQueryCompleted(indexNodeQueryRequest, (AbstractQueryResult)(object)result3);
				return;
			}
			if (indexNodeQueryRequest is ExecuteQueryRequest<ExecuteIndexSystemDescribeResultsParameters> request3)
			{
				IndexSystemDocSumResult result4 = lookupService.ExecuteIndexSystemDescribeResults(request3);
				SendQueryCompleted(indexNodeQueryRequest, (AbstractQueryResult)(object)result4);
				return;
			}
			if (indexNodeQueryRequest is ExecuteQueryRequest<ExecuteWarmupQueryParameters> request4)
			{
				IndexSystemQueryResult result5 = lookupService.ExecuteIndexSystemWarmupQuery(request4);
				SendQueryCompleted(indexNodeQueryRequest, (AbstractQueryResult)(object)result5);
				return;
			}
			throw new ArgumentException("Unknown request received: " + indexNodeQueryRequest);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8746207u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Failure during processing: {0}", new object[1] { Logs.ExceptionInfo(ex) });
			clients.SendQueryFailed(indexNodeQueryRequest, ex);
		}
		finally
		{
			if (flag)
			{
				ULS.CorrelationEnd();
			}
		}
	}

	private void SendQueryCompleted(IIndexNodeQueryRequest indexNodeQueryRequest, AbstractQueryResult result)
	{
		result.QueryRequestId = indexNodeQueryRequest.QueryRequestId;
		result.QueryServiceId = indexNodeQueryRequest.QueryServiceId;
		clients.SendQueryCompleted(indexNodeQueryRequest, (IIndexNodeQueryResult)(object)result);
	}

	public void RequestAllStatuses(Guid id)
	{
	}

	public void StartWorkers(IComponentManagerSelf manager)
	{
		requestHandler.StartWorkers(manager);
	}

	public void StopWorkers()
	{
		requestHandler.StopWorkers();
	}

	private Tuple<IIndexNodeQueryClient, string> ResolveClient(IIndexNodeQueryRequest indexNodeQueryRequest)
	{
		string clientEndpoint = IndexSystemsQueryExecutor.GetClientEndpoint(indexNodeQueryRequest.IndexNodeName);
		IIndexNodeQueryClient val;
		if (LocalClient != null && IsLocalEndpoint(clientEndpoint))
		{
			val = LocalClient;
		}
		else
		{
			RemoteIndexNodeQueryClient remoteIndexNodeQueryClient = new RemoteIndexNodeQueryClient(clientEndpoint, transportConfigurator);
			remoteIndexNodeQueryClient.Initialize();
			val = (IIndexNodeQueryClient)(object)remoteIndexNodeQueryClient;
		}
		clients.Add(val, clientEndpoint);
		return Tuple.Create<IIndexNodeQueryClient, string>(val, clientEndpoint);
	}

	private bool IsLocalEndpoint(string clientEndpoint)
	{
		return string.Equals(localClientEndpoint, clientEndpoint, StringComparison.Ordinal);
	}
}
