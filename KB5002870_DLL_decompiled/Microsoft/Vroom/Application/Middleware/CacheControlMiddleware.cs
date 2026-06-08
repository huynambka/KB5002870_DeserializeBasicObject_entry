using System;
using System.Threading.Tasks;
using System.Web;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.Owin;
using Microsoft.Vroom.Helpers;

namespace Microsoft.Vroom.Application.Middleware;

internal class CacheControlMiddleware : OwinMiddleware
{
	private readonly ISelma selma;

	private static readonly Guid SetCacheControlHeadersKillSwitch = Guid.Parse("95a2f3bc-a420-4342-8b2d-ba761a4fa27d");

	public CacheControlMiddleware(OwinMiddleware next, ISelma selma)
		: base(next)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		this.selma = selma;
	}

	public override async Task Invoke(IOwinContext context)
	{
		if (((OwinMiddleware)this).Next != null)
		{
			await ((OwinMiddleware)this).Next.Invoke(context);
		}
		IFeatureHelper featureHelper = selma.Get<IFeatureHelper>();
		if (!featureHelper.IsKilled(SetCacheControlHeadersKillSwitch, "20180222", "SetCacheControlHeadersKillSwitch"))
		{
			HttpContextBase httpContextBase = context.Get<HttpContextBase>("System.Web.HttpContextBase");
			if (httpContextBase != null)
			{
				CacheControlHelper.SetCacheControlHeaders(httpContextBase);
			}
		}
	}
}
