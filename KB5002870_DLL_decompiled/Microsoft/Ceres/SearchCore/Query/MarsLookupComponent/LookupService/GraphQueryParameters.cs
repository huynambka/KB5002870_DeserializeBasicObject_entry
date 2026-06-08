using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class GraphQueryParameters
{
	public byte[] QueryTree { get; private set; }

	public long GenerationId { get; internal set; }

	public Guid TenantId { get; private set; }

	public Guid CorrelationId { get; private set; }

	public long UserId { get; internal set; }

	public List<long> ValidActorIds { get; internal set; }

	public string RoutingId { get; private set; }

	public IDictionary<string, object> ExtendedPropertyBag { get; private set; }

	public GraphQueryParameters(byte[] queryTree, long generationId, Guid tenantId, Guid correlationId, long userId, string routingId, List<long> validActorIds, IDictionary<string, object> extendedPropertyBag = null)
	{
		QueryTree = queryTree;
		GenerationId = generationId;
		TenantId = tenantId;
		CorrelationId = correlationId;
		UserId = userId;
		RoutingId = routingId;
		ValidActorIds = validActorIds;
		ExtendedPropertyBag = extendedPropertyBag;
	}
}
