using System.Collections.Generic;
using System.Globalization;
using System.Web.Http.Controllers;
using System.Web.Http.Routing;

namespace System.Web.Http.ValueProviders.Providers;

public class RouteDataValueProvider : NameValuePairsValueProvider
{
	public RouteDataValueProvider(HttpActionContext actionContext, CultureInfo culture)
		: base(GetRouteValues(actionContext.ControllerContext.RouteData), culture)
	{
	}

	internal static IEnumerable<KeyValuePair<string, string>> GetRouteValues(IHttpRouteData routeData)
	{
		foreach (KeyValuePair<string, object> pair in routeData.Values)
		{
			KeyValuePair<string, object> keyValuePair = pair;
			object obj;
			if (keyValuePair.Value != null)
			{
				KeyValuePair<string, object> keyValuePair2 = pair;
				obj = keyValuePair2.Value.ToString();
			}
			else
			{
				obj = null;
			}
			string value = (string)obj;
			KeyValuePair<string, object> keyValuePair3 = pair;
			yield return new KeyValuePair<string, string>(keyValuePair3.Key, value);
		}
	}
}
