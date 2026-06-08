using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class SearchController
{
	private static readonly LogContext LogContext = new LogContext("SearchController");

	internal static SubstrateResponse TryExecuteSearch(IEnumerable<SearchRequestConfig> searchRequests)
	{
		List<SearchRequestConfig> list = new List<SearchRequestConfig>();
		List<SearchRequestConfig> list2 = new List<SearchRequestConfig>();
		List<SearchRequestConfig> list3 = new List<SearchRequestConfig>();
		List<SearchRequestConfig> list4 = new List<SearchRequestConfig>();
		foreach (SearchRequestConfig searchRequest in searchRequests)
		{
			searchRequest.QueryProperties["3SRouted"] = true;
			if (!searchRequest.RoutingConfig.EvaluationMode.IsBlocking())
			{
				RedirectToOwnerController(searchRequest);
			}
			else if (searchRequest.RoutingConfig.OperationType == SearchOperationType.PersonalRelevanceContext)
			{
				list.Add(searchRequest);
			}
			else if (searchRequest.RoutingConfig.OperationType == SearchOperationType.UnifiedOneDriveSearch)
			{
				list2.Add(searchRequest);
			}
			else if (searchRequest.RoutingConfig.OperationType == SearchOperationType.TenantShardSearch)
			{
				list3.Add(searchRequest);
			}
			else if (searchRequest.RoutingConfig.OperationType == SearchOperationType.SpHomeSearch)
			{
				list3.Add(searchRequest);
			}
			else if (searchRequest.RoutingConfig.OperationType == SearchOperationType.EnterpriseSearchCenter)
			{
				list3.Add(searchRequest);
			}
			else if (searchRequest.RoutingConfig.OperationType == SearchOperationType.SpoClient)
			{
				list3.Add(searchRequest);
			}
			else if (searchRequest.RoutingConfig.OperationType == SearchOperationType.MultiGeoSearch)
			{
				list4.Add(searchRequest);
			}
		}
		if (list.Count > 0)
		{
			return RedirectToOwnerController(list.First());
		}
		if (list2.Count > 0)
		{
			return RedirectToOwnerController(list2.First());
		}
		if (list3.Count > 0)
		{
			return RedirectToOwnerController(list3.First());
		}
		if (list4.Count > 0)
		{
			return RedirectToOwnerController(list4.First());
		}
		return new SubstrateResponse(SearchOperationType.Local, null);
	}

	internal static SubstrateResponse RedirectToOwnerController(SearchRequestConfig searchRequest)
	{
		SearchOperationType operationType = searchRequest.RoutingConfig.OperationType;
		SearchEvaluationMode evaluationMode = searchRequest.RoutingConfig.EvaluationMode;
		ULS.SendTraceTag(25041037u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogContext.Format("RedirectToOwnerController : Operation:{0},EvaluationMode:{1},Auth:{2},Debug:{3}", new object[4] { operationType, evaluationMode, searchRequest.AuthMode, searchRequest.DebugMode }));
		return operationType switch
		{
			SearchOperationType.MultiGeoSearch => MultiGeoSearchController.TryExecuteMultiGeoSearch(searchRequest), 
			SearchOperationType.UnifiedOneDriveSearch => SubstrateSearchController.TryExecuteSubstrateSearch(searchRequest), 
			SearchOperationType.TenantShardSearch => TenantShardSearchController.TryExecuteTenantShardSearch(searchRequest), 
			SearchOperationType.SpHomeSearch => SubstrateSearchController.TryExecuteSubstrateSearch(searchRequest), 
			SearchOperationType.PersonalRelevanceContext => PersonalRelevanceContextController.TryExecutePersonalRelevanceContext(searchRequest), 
			SearchOperationType.EnterpriseSearchCenter => SubstrateSearchController.TryExecuteSubstrateSearch(searchRequest), 
			SearchOperationType.SpoClient => SubstrateSearchController.TryExecuteSubstrateSearch(searchRequest), 
			_ => new SubstrateResponse(SearchOperationType.Local, null), 
		};
	}

	internal static SubstrateResponse InternalExecuteSearch(SearchRequestConfig searchRequest)
	{
		UpdateLogEventWithRequestInfo(searchRequest);
		ULS.SendTraceTag(25041038u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogContext.Format("InternalExecute : Operation:{0},EvaluationMode:{1},Auth:{2},Debug:{3}", new object[4]
		{
			searchRequest.RoutingConfig.OperationType,
			searchRequest.RoutingConfig.EvaluationMode,
			searchRequest.AuthMode,
			searchRequest.DebugMode
		}));
		return new SubstrateResponse(searchRequest.RoutingConfig.OperationType, searchRequest.RoutingConfig.QueryExecutor.ExecuteQuery(searchRequest));
	}

	internal static SubstrateResponse InternalExecuteSearchWithTimeout(SearchRequestConfig searchRequest)
	{
		if (!FlightHelper.IsFeatureEnabled(searchRequest.VariantConfigurationSnapshot, ExpFeatureId.SubstrateSearchQueryWithTimeout) && !FlightHelper.IsFeatureEnabled(searchRequest.VariantConfigurationSnapshot, ExpFeatureId.SubstrateSearchMultiGeoGA))
		{
			return InternalExecuteSearch(searchRequest);
		}
		ExecutionContext executionContext = ExecutionContext.Capture();
		SPServiceContext spServiceContext = SPServiceContext.Current;
		TimeSpan substrateSearchOperationTimeout = GetSubstrateSearchOperationTimeout(searchRequest.VariantConfigurationSnapshot);
		ULS.SendTraceTag(25041039u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogContext.Format("InternalExecuteSearchWithTimeout : Preparing to run query with timeout @ {0}s.", new object[1] { substrateSearchOperationTimeout }));
		Task<SubstrateResponse> task = Task.Run(() => ExecuteSearchWithSpContext(searchRequest, spServiceContext, executionContext));
		if (task.Wait(substrateSearchOperationTimeout))
		{
			if (task.Result != null)
			{
				return task.Result;
			}
			string text = "InternalExecuteSearchWithTimeout : Operation failed. No result recieved.";
			ULS.SendTraceTag(25041040u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, LogContext.Format(text, new object[0]));
			return new SubstrateResponse(searchRequest.RoutingConfig.OperationType, null, enableFallback: true);
		}
		string text2 = $"InternalExecuteSearchWithTimeout : Operation not completed within allocated time of {substrateSearchOperationTimeout}s.";
		ULS.SendTraceTag(25041041u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, LogContext.Format(text2, new object[0]));
		return new SubstrateResponse(searchRequest.RoutingConfig.OperationType, null, enableFallback: true);
	}

	internal static List<IRoutingSelector> GetRoutingSelectors()
	{
		List<IRoutingSelector> list = new List<IRoutingSelector>();
		list.Add(new UnifiedOneDriveSearchRoutingSelector());
		list.Add(new MultiGeoRoutingSelector());
		list.Add(new TenantShardSearchRoutingSelector());
		list.Add(new SpHomeSearchRoutingSelector());
		list.Add(new PersonalRelevanceContextRoutingSelector());
		list.Add(new EnterpriseSearchCenterRoutingSelector());
		list.Add(new SpoClientRoutingSelector());
		return list;
	}

	private static SubstrateResponse ExecuteSearchWithSpContext(SearchRequestConfig searchRequest, SPServiceContext spServiceContext, ExecutionContext executionContext)
	{
		ULS.CorrelationStart(searchRequest.QueryProperties.CorrelationId);
		SubstrateResponse response = null;
		ExecutionContext.Run(executionContext, delegate
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				SPServiceContextScope val = ((spServiceContext == (SPServiceContext)null) ? ((SPServiceContextScope)null) : new SPServiceContextScope(spServiceContext));
				try
				{
					ULS.SendTraceTag(25041042u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogContext.Format("ExecuteSearchWithSpContext : Running query under execution context.", new object[0]));
					response = InternalExecuteSearch(searchRequest);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25041043u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, LogContext.Format("ExecuteSearchWithSpContext : Failed with exception. {0}", new object[1] { Logs.ExceptionInfo(ex) }));
			}
		}, null);
		ULS.CorrelationEnd();
		return response;
	}

	private static TimeSpan GetSubstrateSearchOperationTimeout(VariantConfigurationSnapshot snapshot)
	{
		if (FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchQueryTimeout15s))
		{
			return TimeSpan.FromSeconds(15.0);
		}
		if (FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchQueryTimeout10s))
		{
			return TimeSpan.FromSeconds(10.0);
		}
		if (FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchQueryTimeout6s))
		{
			return TimeSpan.FromSeconds(6.0);
		}
		return TimeSpan.FromSeconds(8.0);
	}

	private static void UpdateLogEventWithRequestInfo(SearchRequestConfig searchRequest)
	{
		searchRequest.Telemetry.QueryMode = searchRequest.RoutingConfig.EvaluationMode.ToString();
		searchRequest.Telemetry.QueryType = searchRequest.RoutingConfig.OperationType.ToString();
		searchRequest.Telemetry.CorrelationId = ULS.CorrelationGetVisibleID().ToString();
		if (!string.IsNullOrEmpty(searchRequest.QueryProperties.ClientType))
		{
			searchRequest.Telemetry.QueryClientType = searchRequest.QueryProperties.ClientType;
		}
		if (searchRequest.QueryProperties.TryGetValue("ClientFunction", out var value) && value != null)
		{
			searchRequest.Telemetry.QueryClientFunction = value.ToString();
		}
		if (!KillSwitchControl.SubstrateSearchClientFunctionDetail)
		{
			UpdateClientFunctionDetail(searchRequest);
		}
	}

	private static void UpdateClientFunctionDetail(SearchRequestConfig searchRequest)
	{
		string empty = string.Empty;
		string arg = string.Empty;
		if (searchRequest.QueryProperties.TryGetValue("ClientFunctionDetails", out var value) && value != null)
		{
			arg = value.ToString();
		}
		empty = ((!searchRequest.RoutingConfig.EvaluationMode.IsEcho()) ? searchRequest.RoutingConfig.EvaluationMode.ToString() : (searchRequest.RoutingConfig.EvaluationMode.IsFullEcho() ? "EchoFull" : "Echo"));
		arg = $"{empty}_{searchRequest.RoutingConfig.OperationType}_{arg}";
		searchRequest.QueryProperties["ClientFunctionDetails"] = arg;
		searchRequest.Telemetry.QueryClientFunctionDetails = arg;
	}
}
