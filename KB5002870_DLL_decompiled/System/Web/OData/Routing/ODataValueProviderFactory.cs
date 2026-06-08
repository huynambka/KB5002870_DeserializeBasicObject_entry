using System.Collections.Generic;
using System.Globalization;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.ValueProviders;
using System.Web.Http.ValueProviders.Providers;
using System.Web.OData.Extensions;

namespace System.Web.OData.Routing;

internal class ODataValueProviderFactory : ValueProviderFactory, IUriValueProviderFactory
{
	private class ODataValueProvider : NameValuePairsValueProvider
	{
		public ODataValueProvider(IDictionary<string, object> routeData)
			: base(routeData, CultureInfo.InvariantCulture)
		{
		}
	}

	public override IValueProvider GetValueProvider(HttpActionContext actionContext)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		return (IValueProvider)(object)new ODataValueProvider(actionContext.Request.ODataProperties().RoutingConventionsStore);
	}
}
