using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class QueryEndpointMethodFactory
{
	private static string ValidateEndpointMethod(string endpointMethod)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(endpointMethod))
		{
			ULS.SendTraceTag(25809807u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "HttpImsQueryEndpoint : Null Query endpoint method");
			throw new MethodNotFoundException($"Invalid Query endpoint method");
		}
		return endpointMethod.ToLowerInvariant().TrimEnd('/');
	}

	public static bool RequiresTokenAuthentication(string endpointMethod)
	{
		string text = ValidateEndpointMethod(endpointMethod);
		bool flag = "/query/ping".Equals(text) || "/query/gettopologystatus".Equals(text) || text.StartsWith("/query/routekey");
		return !flag;
	}

	public static bool RequiresPrimaryFarm(string endpointMethod)
	{
		return RequiresTokenAuthentication(endpointMethod);
	}

	public static IQueryEndpointMethod CreateEndpointMethod(HttpListenerContextBase context, IImsService service, Guid ssaId, string constellationName, IQuerySerializer serializer)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		string rawUrl = context.Request.RawUrl;
		string text = ValidateEndpointMethod(rawUrl);
		if ("/query/ping".Equals(text))
		{
			return (IQueryEndpointMethod)(object)new PingMethod(service, ssaId, serializer, context);
		}
		if ("/query/gettopologystatus".Equals(text))
		{
			return (IQueryEndpointMethod)new GetTopologyStatusMethod(service, ssaId, serializer, context, constellationName);
		}
		if (text.StartsWith("/query/routekey"))
		{
			return (IQueryEndpointMethod)(object)new RouteKeyMethod(service, ssaId, serializer, context);
		}
		if (text.StartsWith("/query/execute"))
		{
			return (IQueryEndpointMethod)(object)new ExecuteMethod(service, ssaId, serializer, context);
		}
		if (text.StartsWith("/query/getquerysuggestionswithresults"))
		{
			return (IQueryEndpointMethod)(object)new GetQuerySuggestionsWithResultsMethod(service, ssaId, serializer, context);
		}
		if (text.StartsWith("/query/getzerotermsquerysuggestionswithresults"))
		{
			return (IQueryEndpointMethod)(object)new GetZeroTermsQuerySuggestionsWithResultsMethod(service, ssaId, serializer, context);
		}
		if (text.StartsWith("/query/getquerycompletions"))
		{
			return (IQueryEndpointMethod)(object)new GetQueryCompletionsMethod(service, ssaId, serializer, context);
		}
		if (text.StartsWith("/query/getsearchterms"))
		{
			return (IQueryEndpointMethod)(object)new GetSearchTermsMethod(service, ssaId, serializer, context);
		}
		if (text.StartsWith("/query/getserviceproperties"))
		{
			return (IQueryEndpointMethod)(object)new GetServicePropertiesMethod(service, ssaId, serializer, context);
		}
		if (text.StartsWith("/query/getqueryparameterspecification"))
		{
			return (IQueryEndpointMethod)(object)new GetQueryParameterSpecificationMethod(service, ssaId, serializer, context);
		}
		ULS.SendTraceTag(25278208u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "HttpImsQueryEndpoint : Unrecognized HTTP Query Method: [{0}]", rawUrl);
		throw new MethodNotFoundException($"Invalid HTTP Query endpoint: {rawUrl}");
	}
}
