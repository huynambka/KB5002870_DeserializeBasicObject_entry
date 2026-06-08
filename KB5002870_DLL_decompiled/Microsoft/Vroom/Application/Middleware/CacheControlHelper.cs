using System.Web;
using Microsoft.OneDrive.Utilities;

namespace Microsoft.Vroom.Application.Middleware;

internal static class CacheControlHelper
{
	internal static void SetCacheControlHeaders(HttpContextBase httpContext)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)httpContext, "httpContext");
		HttpResponseBase response = httpContext.Response;
		HttpCachePolicyBase cache = response.Cache;
		cache.SetCacheability(HttpCacheability.NoCache);
		if (response.Headers["ETag"] == null)
		{
			cache.SetNoStore();
		}
	}
}
