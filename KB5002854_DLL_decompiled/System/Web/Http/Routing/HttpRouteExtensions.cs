using System.Collections.Generic;
using System.Web.Http.Controllers;

namespace System.Web.Http.Routing;

internal static class HttpRouteExtensions
{
	public static CandidateAction[] GetDirectRouteCandidates(this IHttpRoute route)
	{
		IDictionary<string, object> dataTokens = route.DataTokens;
		if (dataTokens == null)
		{
			return null;
		}
		List<CandidateAction> list = new List<CandidateAction>();
		HttpActionDescriptor[] array = null;
		if (dataTokens.TryGetValue<HttpActionDescriptor[]>("actions", out var value) && value != null && value.Length > 0)
		{
			array = value;
		}
		if (array == null)
		{
			return null;
		}
		int order = 0;
		if (dataTokens.TryGetValue<int>("order", out var value2))
		{
			order = value2;
		}
		decimal precedence = 0m;
		if (dataTokens.TryGetValue<decimal>("precedence", out var value3))
		{
			precedence = value3;
		}
		HttpActionDescriptor[] array2 = array;
		foreach (HttpActionDescriptor actionDescriptor in array2)
		{
			list.Add(new CandidateAction
			{
				ActionDescriptor = actionDescriptor,
				Order = order,
				Precedence = precedence
			});
		}
		return list.ToArray();
	}

	public static HttpActionDescriptor[] GetTargetActionDescriptors(this IHttpRoute route)
	{
		IDictionary<string, object> dataTokens = route.DataTokens;
		if (dataTokens == null)
		{
			return null;
		}
		if (!dataTokens.TryGetValue<HttpActionDescriptor[]>("actions", out var value))
		{
			return null;
		}
		return value;
	}

	public static HttpControllerDescriptor GetTargetControllerDescriptor(this IHttpRoute route)
	{
		IDictionary<string, object> dataTokens = route.DataTokens;
		if (dataTokens == null)
		{
			return null;
		}
		if (!dataTokens.TryGetValue<HttpControllerDescriptor>("controller", out var value))
		{
			return null;
		}
		return value;
	}
}
