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

namespace Microsoft.SharePoint
{
	// Token: 0x02001758 RID: 5976
	[ClientCallableType(ServerTypeId = "A7E15A67-957E-459b-8903-E1E42FA52AB1", Name = "TenantAppUtility")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class TenantAppUtility
	{
		// Token: 0x0600F7B9 RID: 63417 RVA: 0x0060A614 File Offset: 0x00608814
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
				ULS.SendTraceTag(4244682U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "User has no permission to access tenant apps of the site with id: {0}.", new object[] { web.ID });
				throw new UnauthorizedAccessException();
			}
			ULS.SendTraceTag(4244683U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Elevate to access corporate gallery site collection with id: {0}.", new object[] { web.Site.ID });
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				try
				{
					settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(web);
					corpSiteId = settings.HostSiteId;
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(4244684U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to get corporate gallery site id.  siteid:{0}, webid:{1} message:{2}", new object[]
					{
						web.Site.ID,
						web.ID,
						ex.ToString()
					});
				}
				if (corpSiteId != Guid.Empty)
				{
					using (SPSite spsite = new SPSite(corpSiteId, web.Site.Zone))
					{
						SqlSession sqlSession = spsite.ContentDatabase.SqlSession;
						string connectionString = sqlSession.ConnectionString;
						ULS.SendTraceTag(4244685U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Open corporate gallery content database with connection string: {0}.", new object[] { connectionString });
						uint num = 0U;
						apps = SprocWrappers.GetTenantAppInfo(sqlSession, spsite, web, lcid, false, out num);
						spsite.RootWeb.Close();
						spsite.Close();
						return;
					}
				}
				ULS.SendTraceTag(4244686U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The corporate gallery is not enabled in this site or this site is a subsite of the corporate gallery site.  site id: {0} site collection id: {1} .", new object[]
				{
					web.ID,
					web.Site.ID
				});
			});
			if (apps != null)
			{
				foreach (KeyValuePair<string, TenantAppRecord> keyValuePair in apps)
				{
					TenantAppRecord value = keyValuePair.Value;
					value.LaunchUrl = SPTenantAppUtils.GetAppRedirect(web, value.OAuthId, SPTenantAppUtils.ResolveAppLaunchUrl(value.LaunchUrl, value.RemoteAppUrl, value.AppWebFullUrl), true);
					list.Add(new SPTenantAppInformation(value));
				}
			}
			return list;
		}

		// Token: 0x0600F7BA RID: 63418 RVA: 0x0060A7BC File Offset: 0x006089BC
		[ClientCallable]
		internal static SPAppIcon GetAppIcon(SPWeb web, Guid appInstanceId, byte[] packageFingerprint)
		{
			bool flag = true;
			return SPAppCatalog.GetAppInstanceIcon(web, appInstanceId, flag, packageFingerprint);
		}

		// Token: 0x0600F7BB RID: 63419 RVA: 0x0060A7D4 File Offset: 0x006089D4
		[ClientCallableMethod(OperationType = OperationType.Read, RESTfulExtensionMethod = true)]
		internal static SPTenantAppInstance GetTenantAppInstance(SPWeb web, Guid appInstance)
		{
			List<SPTenantAppInformation> tenantAppInformationCollection = TenantAppUtility.GetTenantAppInformationCollection(web, 0);
			if (tenantAppInformationCollection != null)
			{
				foreach (SPTenantAppInformation sptenantAppInformation in tenantAppInformationCollection)
				{
					if (sptenantAppInformation.Id.Equals(appInstance))
					{
						return new SPTenantAppInstance(sptenantAppInformation.Id, web.ID, web.Site.ID);
					}
				}
			}
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppNotInstalledOnSite", new object[0]));
		}

		// Token: 0x0600F7BC RID: 63420 RVA: 0x0060A874 File Offset: 0x00608A74
		[ClientCallable]
		internal static SPAppDetails GetAppDetails(SPWeb web, SPTenantAppInstance tenantAppInstance)
		{
			if (web == null)
			{
				ULS.SendTraceTag(6411597U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null web passed to SPAppDetails.GetAppDetails.");
				throw new ArgumentNullException("web");
			}
			if (tenantAppInstance == null)
			{
				ULS.SendTraceTag(6411598U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null tenantAppInstance passed to SPAppDetails.GetAppDetails.");
				throw new ArgumentNullException("tenantAppInstance");
			}
			SPAppDetails spappDetails = null;
			SPAppMetadataDetail appDetails = tenantAppInstance.GetAppDetails(web);
			if (appDetails != null)
			{
				spappDetails = new SPAppDetails(appDetails);
			}
			return spappDetails;
		}

		// Token: 0x0600F7BD RID: 63421 RVA: 0x0060A8E0 File Offset: 0x00608AE0
		[ClientCallable]
		internal static string[] GetAppPermissionDescriptions(SPWeb web, SPTenantAppInstance tenantAppInstance)
		{
			if (web == null)
			{
				ULS.SendTraceTag(6688967U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null web passed to TenantAppUtility.GetAppPermissionDescriptions.");
				throw new ArgumentNullException("web");
			}
			if (tenantAppInstance == null)
			{
				ULS.SendTraceTag(6688968U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null tenantAppInstance passed to TenantAppUtility.GetAppPermissionDescriptions.");
				throw new ArgumentNullException("tenantAppInstance");
			}
			string[] array = null;
			SPAppManifest appManifest = tenantAppInstance.GetAppManifest(web);
			if (appManifest != null)
			{
				XElement effectivePermissions = appManifest.GetEffectivePermissions();
				if (effectivePermissions != null)
				{
					array = SPAppPermissionProvider.GenerateDescriptionStringsForPermissionRequestXml(effectivePermissions);
				}
				else
				{
					ULS.SendTraceTag(6688969U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "There is no permission xml for the tenantAppInstance {0}", new object[] { tenantAppInstance.Id });
				}
			}
			else
			{
				ULS.SendTraceTag(6873613U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "There is no appManifest for the tenantAppInstance {0}", new object[] { tenantAppInstance.Id });
			}
			return array;
		}
	}
}
