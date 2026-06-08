using System.Collections.Generic;

namespace System.Web.Http.Routing;

public static class HttpRouteDataExtensions
{
	public static void RemoveOptionalRoutingParameters(this IHttpRouteData routeData)
	{
		RemoveOptionalRoutingParameters(routeData.Values);
		IEnumerable<IHttpRouteData> subRoutes = routeData.GetSubRoutes();
		if (subRoutes == null)
		{
			return;
		}
		foreach (IHttpRouteData item in subRoutes)
		{
			item.RemoveOptionalRoutingParameters();
		}
	}

	private static void RemoveOptionalRoutingParameters(IDictionary<string, object> routeValueDictionary)
	{
		int count = routeValueDictionary.Count;
		int num = 0;
		string[] array = new string[count];
		foreach (KeyValuePair<string, object> item in routeValueDictionary)
		{
			if (item.Value == RouteParameter.Optional)
			{
				array[num] = item.Key;
				num++;
			}
		}
		for (int i = 0; i < num; i++)
		{
			string key = array[i];
			routeValueDictionary.Remove(key);
		}
	}

	public static IEnumerable<IHttpRouteData> GetSubRoutes(this IHttpRouteData routeData)
	{
		IHttpRouteData[] value = null;
		if (routeData.Values.TryGetValue<IHttpRouteData[]>("MS_SubRoutes", out value))
		{
			return value;
		}
		return null;
	}

	internal static CandidateAction[] GetDirectRouteCandidates(this IHttpRouteData routeData)
	{
		IEnumerable<IHttpRouteData> subRoutes = routeData.GetSubRoutes();
		if (subRoutes == null)
		{
			if (routeData.Route == null)
			{
				return null;
			}
			return routeData.Route.GetDirectRouteCandidates();
		}
		List<CandidateAction> list = new List<CandidateAction>();
		foreach (IHttpRouteData item in subRoutes)
		{
			CandidateAction[] directRouteCandidates = item.Route.GetDirectRouteCandidates();
			if (directRouteCandidates != null)
			{
				list.AddRange(directRouteCandidates);
			}
		}
		return list.ToArray();
	}
}
