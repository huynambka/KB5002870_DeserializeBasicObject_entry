using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "A7E15A67-957E-459b-8903-E1E42FA52AB1", Name = "TenantAppUtility")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class TenantAppUtility
{
	[ClientCallableMethod(OperationType = OperationType.Read, RESTfulExtensionMethod = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public static List<SPTenantAppInformation> GetTenantAppInformationCollection(SPWeb web, int lcid)
	{
		List<SPTenantAppInformation> list = new List<SPTenantAppInformation>();
		Dictionary<string, TenantAppRecord> apps = null;
		SPCorporateCuratedGallerySettingsBase settings = null;
		Guid corpSiteId = Guid.Empty;
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (lcid <= 0)
		{
			lcid = Thread.CurrentThread.CurrentUICulture.LCID;
		}
		if (!SPAppAdministrationSecurityContext.UserHasTenantAppAccess(web))
		{
			ULS.SendTraceTag(4244682u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "User has no permission to access tenant apps of the site with id: {0}.", web.ID);
			throw new UnauthorizedAccessException();
		}
		ULS.SendTraceTag(4244683u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Elevate to access corporate gallery site collection with id: {0}.", web.Site.ID);
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			try
			{
				settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(web);
				corpSiteId = settings.HostSiteId;
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(4244684u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to get corporate gallery site id.  siteid:{0}, webid:{1} message:{2}", web.Site.ID, web.ID, ex.ToString());
			}
			if (corpSiteId != Guid.Empty)
			{
				using (SPSite sPSite = new SPSite(corpSiteId, web.Site.Zone))
				{
					SqlSession sqlSession = sPSite.ContentDatabase.SqlSession;
					string connectionString = sqlSession.ConnectionString;
					ULS.SendTraceTag(4244685u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Open corporate gallery content database with connection string: {0}.", connectionString);
					uint hash = 0u;
					apps = SprocWrappers.GetTenantAppInfo(sqlSession, sPSite, web, lcid, onlyUIVisibleApps: false, out hash);
					sPSite.RootWeb.Close();
					sPSite.Close();
					return;
				}
			}
			ULS.SendTraceTag(4244686u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The corporate gallery is not enabled in this site or this site is a subsite of the corporate gallery site.  site id: {0} site collection id: {1} .", web.ID, web.Site.ID);
		});
		if (apps != null)
		{
			foreach (KeyValuePair<string, TenantAppRecord> item in apps)
			{
				TenantAppRecord value = item.Value;
				value.LaunchUrl = SPTenantAppUtils.GetAppRedirect(web, value.OAuthId, SPTenantAppUtils.ResolveAppLaunchUrl(value.LaunchUrl, value.RemoteAppUrl, value.AppWebFullUrl), isTenantScopedApp: true);
				list.Add(new SPTenantAppInformation(value));
			}
		}
		return list;
	}

	[ClientCallable]
	internal static SPAppIcon GetAppIcon(SPWeb web, Guid appInstanceId, byte[] packageFingerprint)
	{
		bool isTenantApp = true;
		return SPAppCatalog.GetAppInstanceIcon(web, appInstanceId, isTenantApp, packageFingerprint);
	}

	[ClientCallableMethod(OperationType = OperationType.Read, RESTfulExtensionMethod = true)]
	internal static SPTenantAppInstance GetTenantAppInstance(SPWeb web, Guid appInstance)
	{
		List<SPTenantAppInformation> tenantAppInformationCollection = GetTenantAppInformationCollection(web, 0);
		if (tenantAppInformationCollection != null)
		{
			foreach (SPTenantAppInformation item in tenantAppInformationCollection)
			{
				if (item.Id.Equals(appInstance))
				{
					return new SPTenantAppInstance(item.Id, web.ID, web.Site.ID);
				}
			}
		}
		throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppNotInstalledOnSite"));
	}

	[ClientCallable]
	internal static SPAppDetails GetAppDetails(SPWeb web, SPTenantAppInstance tenantAppInstance)
	{
		if (web == null)
		{
			ULS.SendTraceTag(6411597u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null web passed to SPAppDetails.GetAppDetails.");
			throw new ArgumentNullException("web");
		}
		if (tenantAppInstance == null)
		{
			ULS.SendTraceTag(6411598u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null tenantAppInstance passed to SPAppDetails.GetAppDetails.");
			throw new ArgumentNullException("tenantAppInstance");
		}
		SPAppDetails result = null;
		SPAppMetadataDetail appDetails = tenantAppInstance.GetAppDetails(web);
		if (appDetails != null)
		{
			result = new SPAppDetails(appDetails);
		}
		return result;
	}

	[ClientCallable]
	internal static string[] GetAppPermissionDescriptions(SPWeb web, SPTenantAppInstance tenantAppInstance)
	{
		if (web == null)
		{
			ULS.SendTraceTag(6688967u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null web passed to TenantAppUtility.GetAppPermissionDescriptions.");
			throw new ArgumentNullException("web");
		}
		if (tenantAppInstance == null)
		{
			ULS.SendTraceTag(6688968u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null tenantAppInstance passed to TenantAppUtility.GetAppPermissionDescriptions.");
			throw new ArgumentNullException("tenantAppInstance");
		}
		string[] result = null;
		SPAppManifest appManifest = tenantAppInstance.GetAppManifest(web);
		if (appManifest != null)
		{
			XElement effectivePermissions = appManifest.GetEffectivePermissions();
			if (effectivePermissions != null)
			{
				result = SPAppPermissionProvider.GenerateDescriptionStringsForPermissionRequestXml(effectivePermissions);
			}
			else
			{
				ULS.SendTraceTag(6688969u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "There is no permission xml for the tenantAppInstance {0}", tenantAppInstance.Id);
			}
		}
		else
		{
			ULS.SendTraceTag(6873613u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "There is no appManifest for the tenantAppInstance {0}", tenantAppInstance.Id);
		}
		return result;
	}
}
