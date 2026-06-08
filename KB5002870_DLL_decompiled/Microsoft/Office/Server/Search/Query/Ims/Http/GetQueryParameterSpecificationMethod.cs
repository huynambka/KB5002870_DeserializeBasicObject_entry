using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class GetQueryParameterSpecificationMethod : AbstractQueryEndpointMethod
{
	public GetQueryParameterSpecificationMethod(IImsService service, Guid ssaId, IQuerySerializer serializer, HttpListenerContextBase context)
		: base(service, ssaId, serializer, context)
	{
	}

	public override object ExecuteEndpointMethodWithParameter(QueryTimer timer, SearchScope searchScope, object parameters)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		SearchObjectFilter val = (SearchObjectFilter)((parameters is SearchObjectFilter) ? parameters : null);
		if (val == null)
		{
			throw new BadRequestException("GetQueryParameterSpecificationMethod got invalid parameters", (Exception)null);
		}
		ClaimsUtils.VerifyPartitionId(((AbstractQueryEndpointMethod)this).Context, val.Owner.SPSiteSubscriptionId, searchScope);
		timer.Sample("gqps-setup");
		List<QueryParameterSpecification> queryParameterSpecification = ((AbstractQueryEndpointMethod)this).Service.GetQueryParameterSpecification(val);
		timer.Sample("gqps");
		return queryParameterSpecification;
	}
}
