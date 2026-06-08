using System;
using System.Threading.Tasks;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.Owin;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.Vroom.Helpers;

namespace Microsoft.Vroom.Application.Middleware;

internal class InitializeVroomSPContextMiddleware : OwinMiddleware
{
	private readonly ISelma selma;

	private readonly Guid CurrentSiteKillswitch = new Guid("108D7586-F90C-4D82-A9CF-6C6330AC0117");

	public InitializeVroomSPContextMiddleware(OwinMiddleware next, ISelma selma)
		: base(next)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		this.selma = selma;
	}

	public override async Task Invoke(IOwinContext context)
	{
		IFeatureHelper perRequestFeatureHelper = selma.Get<IFeatureHelper>();
		if (perRequestFeatureHelper.IsEnabled(ExpFeatureId.FileServiceV2DeprecateVroomSPContext))
		{
			if (((OwinMiddleware)this).Next != null)
			{
				await ((OwinMiddleware)this).Next.Invoke(context);
			}
			return;
		}
		VroomSPContext vroomSPContext = selma.Get<VroomSPContext>();
		vroomSPContext.SPAppRequestContext = SPAppRequestContext.Current;
		vroomSPContext.Request = context.Request;
		Uri contextUri = context.Request.Uri;
		vroomSPContext.SPUserToken = SPContext.Current.Web.CurrentUser.UserToken;
		if (!perRequestFeatureHelper.IsKilled(CurrentSiteKillswitch, "08/30/2017", "CurrentSiteKillswitch"))
		{
			SPSite val = (vroomSPContext.SPSite = SPContext.Current.Site);
			SPSite val2 = val;
			try
			{
				vroomSPContext.SPServiceContext = SPServiceContext.GetContext(vroomSPContext.SPSite);
				if (((OwinMiddleware)this).Next != null)
				{
					await ((OwinMiddleware)this).Next.Invoke(context);
				}
				return;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		SPSite val3 = new SPSite(contextUri.ToString(), vroomSPContext.SPUserToken);
		SPSite val4 = val3;
		vroomSPContext.SPSite = val3;
		SPSite val5 = val4;
		try
		{
			vroomSPContext.SPServiceContext = SPServiceContext.GetContext(vroomSPContext.SPSite);
			if (((OwinMiddleware)this).Next != null)
			{
				await ((OwinMiddleware)this).Next.Invoke(context);
			}
		}
		finally
		{
			((IDisposable)val5)?.Dispose();
		}
	}
}
