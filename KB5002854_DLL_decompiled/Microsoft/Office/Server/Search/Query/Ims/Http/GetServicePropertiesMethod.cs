using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class GetServicePropertiesMethod : AbstractQueryEndpointMethod
{
	public GetServicePropertiesMethod(IImsService service, Guid ssaId, IQuerySerializer serializer, HttpListenerContextBase context)
		: base(service, ssaId, serializer, context)
	{
	}

	public override object ExecuteEndpointMethodWithParameter(QueryTimer timer, SearchScope searchScope, object parameters)
	{
		timer.Sample("gsp-setup");
		IDictionary<string, string> serviceProperties = ((AbstractQueryEndpointMethod)this).Service.GetServiceProperties();
		timer.Sample("gsp");
		return serviceProperties;
	}
}
