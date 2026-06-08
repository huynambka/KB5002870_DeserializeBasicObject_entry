using System;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class PingMethod : AbstractQueryEndpointMethod
{
	public PingMethod(IImsService service, Guid ssaId, IQuerySerializer serializer, HttpListenerContextBase context)
		: base(service, ssaId, serializer, context)
	{
	}

	public override object ExecuteEndpointMethodWithParameter(QueryTimer timer, SearchScope searchScope, object parameters)
	{
		return string.Empty;
	}

	public override byte[] PackResult(object payload)
	{
		return new byte[0];
	}

	public override object UnpackParameters(byte[] payload)
	{
		return string.Empty;
	}
}
