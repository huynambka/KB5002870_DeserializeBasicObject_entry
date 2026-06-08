using System;
using System.Threading.Tasks;
using System.Web;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.Owin;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Helpers;

namespace Microsoft.Vroom.Application.Middleware;

internal class InitializeSharePointMiddleware : OwinMiddleware
{
	private readonly ISelma selma;

	private static readonly Guid VroomDisallowResponseEndKillSwitch = Guid.Parse("9f2cc524-2c94-4804-b416-fd7e3fbe998c");

	public InitializeSharePointMiddleware(OwinMiddleware next, ISelma selma)
		: base(next)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		this.selma = selma;
	}

	public override async Task Invoke(IOwinContext context)
	{
		IFeatureHelper featureHelper = selma.Get<IFeatureHelper>();
		if (!featureHelper.IsKilled(VroomDisallowResponseEndKillSwitch, "20180330", "VroomDisallowResponseEndKillSwitch"))
		{
			HttpContextBase httpContextBase = context.Get<HttpContextBase>("System.Web.HttpContextBase");
			if (httpContextBase != null)
			{
				SPUtility.SetDisallowResponseEnd(httpContextBase, true);
			}
		}
		if (((OwinMiddleware)this).Next != null)
		{
			await ((OwinMiddleware)this).Next.Invoke(context);
		}
	}
}
