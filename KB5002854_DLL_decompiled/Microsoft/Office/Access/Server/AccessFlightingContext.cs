using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Server;

internal class AccessFlightingContext
{
	public string Farm { get; private set; }

	public string Tenant { get; private set; }

	public string User { get; private set; }

	private AccessFlightingContext(string user, string tenant, string farm)
	{
		User = user;
		Tenant = tenant;
		Farm = farm;
		ULS.SendTraceTag(5275776u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AccessFlightingContext: User: {0}, Tenant: {1}, Farm: {2}", user, tenant, farm);
	}

	public static AccessFlightingContext CreateAccessFlightingContext()
	{
		return new AccessFlightingContext(GetCurrentUser(), GetCurrentTenant(), GetCurrentFarm());
	}

	private static string GetCurrentFarm()
	{
		SPFarm local = SPFarm.Local;
		return ((SPPersistedObject)local).Id.ToString();
	}

	private static string GetCurrentTenant()
	{
		Guid guid = Guid.Empty;
		if (SPServiceContext.Current != (SPServiceContext)null && SPServiceContext.Current.SiteSubscriptionId != (SPSiteSubscriptionIdentifier)null)
		{
			_ = SPServiceContext.Current.SiteSubscriptionId.Id;
			guid = SPServiceContext.Current.SiteSubscriptionId.Id;
		}
		return guid.ToString();
	}

	private static string GetCurrentUser()
	{
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
		{
			return ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName;
		}
		return string.Empty;
	}
}
