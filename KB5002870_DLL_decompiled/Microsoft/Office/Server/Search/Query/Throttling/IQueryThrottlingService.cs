using System;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Throttling;

[ServiceContract]
public interface IQueryThrottlingService
{
	Guid SearchApplicationId { get; }

	string NodeName { get; }

	bool ShouldThrottleQuery(QueryProperties properties, out string throttleErrorMessage);

	bool ShouldThrottleQuery(SearchScope searchScope, Guid ssaId, out string throttleErrorMessage);
}
