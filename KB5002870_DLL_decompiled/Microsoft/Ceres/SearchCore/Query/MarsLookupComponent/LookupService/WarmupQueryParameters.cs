using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class WarmupQueryParameters
{
	public byte[] QueryTree { get; private set; }

	public long GenerationId { get; internal set; }

	public string RoutingId { get; private set; }

	public Guid TenantId { get; private set; }

	public Guid CorrelationId { get; private set; }

	public int WarmupSpecification { get; private set; }

	public string IndexScope { get; private set; }

	public IDictionary<string, object> ExtendedPropertyBag { get; private set; }

	public WarmupQueryParameters(byte[] queryTree, long generationId, string routingId, Guid tenantId, Guid correlationId, int warmupSpecification, string indexScope, IDictionary<string, object> extendedPropertyBag = null)
	{
		QueryTree = queryTree;
		GenerationId = generationId;
		RoutingId = routingId;
		TenantId = tenantId;
		CorrelationId = correlationId;
		WarmupSpecification = warmupSpecification;
		IndexScope = indexScope;
		ExtendedPropertyBag = extendedPropertyBag;
	}
}
