using System;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class RouteKeyMethod : AbstractQueryEndpointMethod
{
	public RouteKeyMethod(IImsService service, Guid ssaId, IQuerySerializer serializer, HttpListenerContextBase context)
		: base(service, ssaId, serializer, context)
	{
	}

	public override object ExecuteEndpointMethodWithParameter(QueryTimer timer, SearchScope searchScope, object parameters)
	{
		string text = ((AbstractQueryEndpointMethod)this).Context.Request.QueryString.Get("key");
		if (!string.IsNullOrEmpty(text))
		{
			if (!text.EndsWith(".sponlinesearch.com"))
			{
				ULS.SendTraceTag(25261965u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "HttpImsQueryEndpoint : Invalid RouteKey {0}", text);
				throw BadRequestException.WrapNewInvalidOperationException("invalid route key");
			}
			timer.Sample("rk-setup");
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			ULS.SendTraceTag(25261967u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "HttpImsQueryEndpoint : RouteKey retrieved for {0}", text);
			timer.Sample("rk");
			return bytes;
		}
		ULS.SendTraceTag(25261966u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "HttpImsQueryEndpoint : RouteKey cannot be null or empty");
		throw BadRequestException.WrapNewInvalidOperationException("key cannot be null or empty");
	}

	public override byte[] PackResult(object payload)
	{
		return payload as byte[];
	}

	public override object UnpackParameters(byte[] payload)
	{
		return string.Empty;
	}
}
