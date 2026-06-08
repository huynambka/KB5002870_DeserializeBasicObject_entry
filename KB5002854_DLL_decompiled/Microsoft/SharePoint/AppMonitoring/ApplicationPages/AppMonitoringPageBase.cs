using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.AppMonitoring.ApplicationPages;

public class AppMonitoringPageBase : LayoutsPageBase
{
	internal static void ValidateCurrentTenantAdmin()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between I4 and Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		SPContext current = SPContext.Current;
		if (current == null)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringPageBase:ValidateCurrentTenantAdmin SPContext is null");
			throw new InvalidOperationException();
		}
		if (current.SiteSubscription == null)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringPageBase:ValidateCurrentTenantAdmin no sitesubscription associated");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "TenantAdminNoSiteSubscription", new object[0]));
		}
		if (1 != (int)current.Site.AdministrationSiteType)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringPageBase:ValidateCurrentTenantAdmin Not a TenantAdminSite");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NonTenantAdministrationSite", new object[0]));
		}
		if (SPUtility.IsUserAnonymous)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringPageBase:ValidateCurrentTenantAdmin Anon Access");
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "TenantAdminAnonUsersAreNotAllowed", new object[0])));
		}
	}

	internal void ValidateCurrentCentralAdmin()
	{
		SPUtilityInternal.EnsureNTAuthentication(((Control)(object)this).Context);
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringPageBase:ValidateCurrentCentralAdmin No Farm Object");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "NoFarmObject", new object[0]));
		}
		if (!local.CurrentUserIsAdministrator())
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringPageBase:ValidateCurrentCentralAdmin User is not Central Admin");
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentCulture, "AdminVs401Message", new object[0])));
		}
	}

	internal static void ValidateCurrentSiteAdmin()
	{
		SPContext current = SPContext.Current;
		if (current == null)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringPageBase:ValidateCurrentSiteAdmin SPContext is null");
			throw new InvalidOperationException();
		}
		if (current.Web == null)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringPageBase:ValidateCurrentSiteAdmin No web object");
			throw new InvalidOperationException();
		}
		if (!((SPSecurableObject)current.Web).DoesUserHavePermissions((SPBasePermissions)2097152))
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringPageBase:ValidateCurrentSiteAdmin User does not have ViewUsage permissions");
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}
}
