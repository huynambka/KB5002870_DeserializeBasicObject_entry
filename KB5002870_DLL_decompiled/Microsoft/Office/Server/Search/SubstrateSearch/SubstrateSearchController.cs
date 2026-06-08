using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

public class SubstrateSearchController
{
	internal static SubstrateResponse TryExecuteSubstrateSearch(SearchRequestConfig searchRequest)
	{
		SearchOperationType operationType = searchRequest.RoutingConfig.OperationType;
		SearchEvaluationMode evaluationMode = searchRequest.RoutingConfig.EvaluationMode;
		bool queryTimeThumbnailUrlsEnabled;
		List<string> propertiesToRemove = PreProcessQuery(searchRequest, out queryTimeThumbnailUrlsEnabled);
		if (evaluationMode.IsEcho())
		{
			if (!evaluationMode.IsFullEcho())
			{
				searchRequest.QueryProperties["3SEcho"] = true;
			}
			EchoInstance.RequestEchoQuery(searchRequest, Guid.NewGuid());
			return new SubstrateResponse(SearchOperationType.Local, null);
		}
		if (evaluationMode.IsBlocking())
		{
			SubstrateResponse result = SearchController.InternalExecuteSearchWithTimeout(searchRequest);
			PostProcessResult(searchRequest, propertiesToRemove, queryTimeThumbnailUrlsEnabled, result);
			return result;
		}
		throw new NotSupportedException($"{operationType},{evaluationMode}");
	}

	private static void PostProcessResult(SearchRequestConfig searchRequest, List<string> propertiesToRemove, bool queryTimeThumbnailUrlsEnabled, SubstrateResponse result)
	{
		if (!KillSwitchControl.SubstrateSearchDisablePreviewUrlProperties && result != null && result.Response != null)
		{
			ExternalUtils.GeneratePreviewUrls(searchRequest.VariantConfigurationSnapshot, propertiesToRemove, queryTimeThumbnailUrlsEnabled, result.Response);
		}
	}

	private static List<string> PreProcessQuery(SearchRequestConfig searchRequest, out bool queryTimeThumbnailUrlsEnabled)
	{
		List<string> result = null;
		queryTimeThumbnailUrlsEnabled = false;
		if (!KillSwitchControl.SubstrateSearchDisablePreviewUrlProperties)
		{
			result = ExternalUtils.PropertiesToRemove(searchRequest.QueryProperties, null, searchRequest.VariantConfigurationSnapshot, out queryTimeThumbnailUrlsEnabled);
		}
		return result;
	}
}
