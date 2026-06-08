using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Xml.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[ClientCallableType(Name = "AppCatalog", ServerTypeId = "{79CDEE9F-257E-423b-9E94-E6404659F7EA}", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPAppCatalog
{
	internal static readonly int MaxAppInstancesBatchSize = 100;

	[ClientCallable]
	public static IList<SPAppInstance> GetAppInstances(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPAppAdministrationSecurityContext.DemandReadRights(web);
		SqlSession sqlSession = web.Site.SqlSession;
		return SprocWrappers.GetAppInstances(sqlSession, web.ID, web.Site.ID, Thread.CurrentThread.CurrentUICulture.LCID);
	}

	internal static bool TryGetAppInstance(SPWeb web, SPApp app, out SPAppInstance instance)
	{
		instance = GetAppInstance(web, app, throwIfNotFound: false);
		return instance != null;
	}

	public static SPAppInstance GetAppInstance(SPWeb web, SPApp app)
	{
		return GetAppInstance(web, app, throwIfNotFound: true);
	}

	private static SPAppInstance GetAppInstance(SPWeb web, SPApp app, bool throwIfNotFound)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		SPAppAdministrationSecurityContext.DemandReadRights(web);
		SqlSession sqlSession = web.Site.SqlSession;
		if (throwIfNotFound)
		{
			return SprocWrappers.GetAppInstance(sqlSession, web.ID, web.Site.ID, app.SourceInfoId, Thread.CurrentThread.CurrentUICulture.LCID);
		}
		SprocWrappers.TryGetAppInstance(sqlSession, web.ID, web.Site.ID, app.SourceInfoId, Thread.CurrentThread.CurrentUICulture.LCID, out var instance);
		return instance;
	}

	[ClientCallable]
	public static SPAppInstance GetAppInstance(SPWeb web, Guid appInstanceId)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPAppAdministrationSecurityContext.DemandReadRights(web);
		SPSite site = web.Site;
		SqlSession sqlSession = site.SqlSession;
		return SprocWrappers.GetAppInstanceById(sqlSession, site.ID, web.ID, appInstanceId, Thread.CurrentThread.CurrentUICulture.LCID);
	}

	public static SPAppInstance GetAppInstanceForAppWeb(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (!web.IsAppWeb)
		{
			throw new ArgumentException("WebIsNotAppWeb", "web");
		}
		SPAppAdministrationSecurityContext.DemandReadRights(web);
		SPWeb parentWeb = web.ParentWeb;
		SPSite site = parentWeb.Site;
		SqlSession sqlSession = site.SqlSession;
		Guid appInstanceId = web.AppInstanceId;
		return SprocWrappers.GetAppInstanceById(sqlSession, site.ID, parentWeb.ID, appInstanceId, Thread.CurrentThread.CurrentUICulture.LCID);
	}

	public static bool TryGetAppInstance(SPSite site, Guid appInstanceId, out SPAppInstance instance)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SPAppAdministrationSecurityContext.DemandFarmAdminRights();
		SqlSession sqlSession = site.SqlSession;
		return SprocWrappers.TryGetAppInstanceBySiteAndAppInstanceId(sqlSession, site.ID, appInstanceId, Thread.CurrentThread.CurrentUICulture.LCID, out instance);
	}

	public static IList<SPAppInstance> GetAppInstancesByProductId(SPWeb web, Guid productId)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPAppAdministrationSecurityContext.DemandReadRights(web);
		SPSite site = web.Site;
		SqlSession sqlSession = site.SqlSession;
		return SprocWrappers.GetAppInstancesForApp(sqlSession, site.ID, web.ID, productId, Thread.CurrentThread.CurrentUICulture.LCID);
	}

	internal static IList<SPAppInstance> GetAppInstancesByIds(SPSite site, Guid[] appInstanceIds)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (appInstanceIds == null || appInstanceIds.Length == 0)
		{
			return new List<SPAppInstance>(1);
		}
		if (appInstanceIds.Length > MaxAppInstancesBatchSize)
		{
			throw new ArgumentOutOfRangeException("appInstanceIds", SPResource.GetString(CultureInfo.CurrentCulture, "MaxGetAppInstancesLimitExceeded", MaxAppInstancesBatchSize));
		}
		SPAppAdministrationSecurityContext.DemandReadRights(site.RootWeb);
		SqlSession sqlSession = site.SqlSession;
		return SprocWrappers.GetAppInstancesByIds(sqlSession, site.ID, Thread.CurrentThread.CurrentUICulture.LCID, appInstanceIds);
	}

	[ClientCallable]
	public static IList<SPAppInstance> GetDeveloperSiteAppInstancesByIds(SPSite site, Guid[] appInstanceIds)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (appInstanceIds == null || appInstanceIds.Length == 0)
		{
			return new List<SPAppInstance>(1);
		}
		if (appInstanceIds.Length > MaxAppInstancesBatchSize)
		{
			throw new ArgumentOutOfRangeException("appInstanceIds", SPResource.GetString(CultureInfo.CurrentCulture, "MaxGetAppInstancesLimitExceeded", MaxAppInstancesBatchSize));
		}
		if (!SPDeveloperData.IsDeveloperSite(site))
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "InvalidDeveloperSite"));
		}
		SPAppAdministrationSecurityContext.DemandInstallRights(site.RootWeb);
		SqlSession sqlSession = site.SqlSession;
		return SprocWrappers.GetAppInstancesByIds(sqlSession, site.ID, Thread.CurrentThread.CurrentUICulture.LCID, appInstanceIds);
	}

	[ClientCallable]
	public static bool IsAppSideloadingEnabled()
	{
		return IsAppSideloadingEnabled(SPContext.Current.Site);
	}

	internal static bool IsAppSideloadingEnabled(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		bool flag = SPDeveloperData.IsDeveloperSite(site);
		bool flag2 = site.Features[FeatureIds.EnableAppSideLoading] != null;
		SPUserEngagement.WriteLog("SideLoadingEnabled", new Dictionary<string, object>
		{
			{ "IsDeveloperSite", flag },
			{ "IsAppSideLoadingEnabled", flag2 }
		});
		if (!flag)
		{
			return flag2;
		}
		return true;
	}

	internal static Dictionary<Guid, string> GetProductIdToAssetIdMapping(IEnumerable<Guid> productIds, SPContentDatabase database)
	{
		SqlSession sqlSession = database.SqlSession;
		SPAppAdministrationSecurityContext.DemandContentDatabaseMetadataReadRights();
		return SprocWrappers.GetAssetIdsFromProductIds(sqlSession, productIds);
	}

	internal static SPApp GetAppBySourceInfoId(SPWeb web, Guid sourceInfoId)
	{
		SPAppAdministrationSecurityContext.DemandReadRights(web);
		SPSite site = web.Site;
		return SprocWrappers.GetAppBySourceInfoId(site.SqlSession, site.ID, sourceInfoId);
	}

	internal static SPAppIcon GetAppInstanceIcon(SPWeb web, Guid appinstanceId, bool isTenantApp, byte[] packageFingerprint)
	{
		IconFormat format = IconFormat.Invalid;
		byte[] content = null;
		using (Stream stream = GetAppInstanceIconStream(web, appinstanceId, packageFingerprint, isTenantApp, out format))
		{
			using MemoryStream memoryStream = new MemoryStream();
			stream.CopyTo(memoryStream);
			content = memoryStream.ToArray();
		}
		SPAppIcon sPAppIcon = new SPAppIcon();
		sPAppIcon.Content = content;
		sPAppIcon.MimeType = GetMimeTypeforIconFormat(format);
		return sPAppIcon;
	}

	internal static Stream GetAppInstanceIconStream(SPWeb web, Guid appinstanceId, byte[] packageFingerprint, bool isTenantApp, out IconFormat format)
	{
		format = IconFormat.Invalid;
		Stream result = null;
		if (isTenantApp)
		{
			ULS.SendTraceTag(6112277u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Trying to get the icon from corp gallery site.");
			SPCorporateCuratedGallerySettingsBase sPCorporateCuratedGallerySettingsBase = null;
			Guid empty = Guid.Empty;
			sPCorporateCuratedGallerySettingsBase = SPCorporateCuratedGallerySettingsFactory.GetSettings(web);
			empty = sPCorporateCuratedGallerySettingsBase.HostSiteId;
			if (empty != Guid.Empty)
			{
				using SPSite sPSite = new SPSite(empty, web.Site.Zone);
				ULS.SendTraceTag(6112278u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Trying to get Icon stream from the corporate gallery to the stream.");
				result = GetAppIcon(appinstanceId, sPSite.RootWeb, packageFingerprint, out format);
			}
		}
		else
		{
			ULS.SendTraceTag(6112279u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Trying to get Icon stream from the current site to the stream.");
			result = GetAppIcon(appinstanceId, web, packageFingerprint, out format);
		}
		return result;
	}

	internal static Stream GetAppIcon(Guid instanceId, SPWeb hostWeb, byte[] fingerprint, out IconFormat format)
	{
		SPAppAdministrationSecurityContext.DemandReadRights(hostWeb);
		SPSite site = hostWeb.Site;
		return SprocWrappers.GetAppIcon(site.SqlSession, site.ID, instanceId, fingerprint, out format);
	}

	internal static string GetMimeTypeforIconFormat(IconFormat format)
	{
		string result = string.Empty;
		switch (format)
		{
		case IconFormat.BMP:
			result = "image/bmp";
			break;
		case IconFormat.GIF:
			result = "image/gif";
			break;
		case IconFormat.JPEG:
			result = "image/jpeg";
			break;
		case IconFormat.PNG:
			result = "image/png";
			break;
		default:
			ULS.SendTraceTag(6112280u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Unknown IconFormat in GetMimeTypeforIconFormat");
			break;
		}
		return result;
	}

	[ClientCallable]
	internal static SPAppDetails GetAppDetails(SPWeb web, SPAppInstance appInstance)
	{
		if (web == null)
		{
			ULS.SendTraceTag(6411591u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null web passed to SPAppCatalog.GetAppDetails.");
			throw new ArgumentNullException("web");
		}
		if (appInstance == null)
		{
			ULS.SendTraceTag(6411592u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null appInstance passed to SPAppCatalog.GetAppDetails.");
			throw new ArgumentNullException("appInstance");
		}
		SPAppMetadataDetail appDetails = appInstance.GetAppDetails(web);
		if (appDetails != null)
		{
			return new SPAppDetails(appDetails);
		}
		return null;
	}

	[ClientCallable]
	internal static string[] GetAppPermissionDescriptions(SPWeb web, SPAppInstance appInstance)
	{
		if (web == null)
		{
			ULS.SendTraceTag(6688963u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null web passed to SPAppCatalog.GetAppPermissionDescriptions.");
			throw new ArgumentNullException("web");
		}
		if (appInstance == null)
		{
			ULS.SendTraceTag(6688964u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null appInstance passed to SPAppCatalog.GetAppPermissionDescriptions.");
			throw new ArgumentNullException("appInstance");
		}
		string[] result = null;
		SPAppManifest sPAppManifest = ((appInstance.App != null) ? appInstance.App.GetAppManifest(web) : null);
		if (sPAppManifest != null)
		{
			XElement effectivePermissions = sPAppManifest.GetEffectivePermissions();
			if (effectivePermissions != null)
			{
				result = SPAppPermissionProvider.GenerateDescriptionStringsForPermissionRequestXml(effectivePermissions);
			}
			else
			{
				ULS.SendTraceTag(6688965u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "There is no permission xml for appinstance {0}.", appInstance.Id);
			}
		}
		else
		{
			ULS.SendTraceTag(6873612u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "There is no appManifest for appinstance {0}", appInstance.Id);
		}
		return result;
	}
}
