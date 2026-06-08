using System.Globalization;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.ValueProviders.Providers;

public class QueryStringValueProvider : NameValuePairsValueProvider
{
	public QueryStringValueProvider(HttpActionContext actionContext, CultureInfo culture)
		: base(actionContext.ControllerContext.Request.GetQueryNameValuePairs(), culture)
	{
	}
}
