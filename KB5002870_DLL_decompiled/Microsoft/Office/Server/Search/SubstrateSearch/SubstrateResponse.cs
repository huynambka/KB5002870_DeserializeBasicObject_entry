using System;
using Microsoft.Office.Server.Search.Monitoring;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class SubstrateResponse
{
	internal bool EnableFallback { get; private set; }

	internal SearchOperationType ResultType { get; set; }

	internal ResultTableCollection Response { get; set; }

	internal SubstrateResponse(SearchOperationType operationType, ResultTableCollection result)
	{
		Response = result;
		ResultType = operationType;
	}

	internal SubstrateResponse(SearchOperationType operationType, ResultTableCollection result, bool enableFallback)
		: this(operationType, result)
	{
		EnableFallback = enableFallback;
	}

	internal SearchServiceProxyOperation GetProxyOperation()
	{
		return ResultType switch
		{
			SearchOperationType.Local => SearchServiceProxyOperation.Local, 
			SearchOperationType.PersonalRelevanceContext => SearchServiceProxyOperation.PersonalRelevanceContext, 
			SearchOperationType.MultiGeoSearch => SearchServiceProxyOperation.MultiGeoSearch, 
			SearchOperationType.SpHomeSearch => SearchServiceProxyOperation.SpHomeSearch, 
			SearchOperationType.TenantShardSearch => SearchServiceProxyOperation.TenantShardSearch, 
			SearchOperationType.UnifiedOneDriveSearch => SearchServiceProxyOperation.SubstrateSearch, 
			_ => throw new NotSupportedException(ResultType.ToString()), 
		};
	}
}
