using System.Web;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Helpers;

namespace Microsoft.Vroom.Wrappers;

[PerRequestLifetime]
[ServiceImplementation(typeof(ISPWeb), Name = "ResourceHandle")]
internal class SPWebWrapperFromResourceHandle : SPWebWrapper
{
	private bool shouldRemoveFromContext;

	public SPWebWrapperFromResourceHandle(SPWeb underlying, ISelma selma, IVroomULS vroomULS, IFeatureHelper featureHelper)
		: base(underlying, selma, vroomULS, featureHelper)
	{
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			if (SPSecurity.ApplicationPrincipal == null)
			{
				underlying.Site.InitUserToken(underlying.Request);
			}
			if (SPControl.TryGetContextWeb(current) == null)
			{
				SPControl.SetContextWeb(current, underlying);
				shouldRemoveFromContext = true;
			}
		}
	}

	protected override void Dispose(bool isDisposing)
	{
		base.Dispose(isDisposing);
		if (shouldRemoveFromContext)
		{
			SPControl.SetContextWeb(HttpContext.Current, (SPWeb)null);
			shouldRemoveFromContext = false;
		}
	}
}
