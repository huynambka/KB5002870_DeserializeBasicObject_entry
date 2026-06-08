using System.Collections.Generic;
using System.Globalization;
using System.Web.Http.Controllers;

namespace System.Web.Http.ValueProviders.Providers;

public class QueryStringValueProviderFactory : ValueProviderFactory, IUriValueProviderFactory
{
	private const string RequestLocalStorageKey = "{8572540D-3BD9-46DA-B112-A1E6C9086003}";

	public override IValueProvider GetValueProvider(HttpActionContext actionContext)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		IDictionary<string, object> properties = actionContext.Request.Properties;
		if (!properties.TryGetValue<QueryStringValueProvider>("{8572540D-3BD9-46DA-B112-A1E6C9086003}", out var value))
		{
			value = (QueryStringValueProvider)(properties["{8572540D-3BD9-46DA-B112-A1E6C9086003}"] = new QueryStringValueProvider(actionContext, CultureInfo.InvariantCulture));
		}
		return value;
	}
}
