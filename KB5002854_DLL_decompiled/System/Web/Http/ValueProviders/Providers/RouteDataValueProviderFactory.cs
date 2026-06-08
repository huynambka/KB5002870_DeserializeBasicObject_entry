using System.Collections.Generic;
using System.Globalization;
using System.Web.Http.Controllers;

namespace System.Web.Http.ValueProviders.Providers;

public class RouteDataValueProviderFactory : ValueProviderFactory, IUriValueProviderFactory
{
	private const string RequestLocalStorageKey = "{C0E50671-A1D4-429E-93C9-2AA63779924F}";

	public override IValueProvider GetValueProvider(HttpActionContext actionContext)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		IDictionary<string, object> properties = actionContext.Request.Properties;
		if (!properties.TryGetValue<RouteDataValueProvider>("{C0E50671-A1D4-429E-93C9-2AA63779924F}", out var value))
		{
			value = (RouteDataValueProvider)(properties["{C0E50671-A1D4-429E-93C9-2AA63779924F}"] = new RouteDataValueProvider(actionContext, CultureInfo.InvariantCulture));
		}
		return value;
	}
}
