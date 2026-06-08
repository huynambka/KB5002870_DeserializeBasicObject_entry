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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200069E RID: 1694
	[ClientCallableType(Name = "AppCatalog", ServerTypeId = "{79CDEE9F-257E-423b-9E94-E6404659F7EA}", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class SPAppCatalog
	{
		// Token: 0x060042C2 RID: 17090 RVA: 0x002118C4 File Offset: 0x0020FAC4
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

		// Token: 0x060042C3 RID: 17091 RVA: 0x00211917 File Offset: 0x0020FB17
		internal static bool TryGetAppInstance(SPWeb web, SPApp app, out SPAppInstance instance)
		{
			instance = SPAppCatalog.GetAppInstance(web, app, false);
			return instance != null;
		}

		// Token: 0x060042C4 RID: 17092 RVA: 0x0021192B File Offset: 0x0020FB2B
		public static SPAppInstance GetAppInstance(SPWeb web, SPApp app)
		{
			return SPAppCatalog.GetAppInstance(web, app, true);
		}

		// Token: 0x060042C5 RID: 17093 RVA: 0x00211938 File Offset: 0x0020FB38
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
			SPAppInstance appInstance;
			if (throwIfNotFound)
			{
				appInstance = SprocWrappers.GetAppInstance(sqlSession, web.ID, web.Site.ID, app.SourceInfoId, Thread.CurrentThread.CurrentUICulture.LCID);
			}
			else
			{
				SprocWrappers.TryGetAppInstance(sqlSession, web.ID, web.Site.ID, app.SourceInfoId, Thread.CurrentThread.CurrentUICulture.LCID, out appInstance);
			}
			return appInstance;
		}

		// Token: 0x060042C6 RID: 17094 RVA: 0x002119D8 File Offset: 0x0020FBD8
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

		// Token: 0x060042C7 RID: 17095 RVA: 0x00211A2C File Offset: 0x0020FC2C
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

		// Token: 0x060042C8 RID: 17096 RVA: 0x00211AA4 File Offset: 0x0020FCA4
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

		// Token: 0x060042C9 RID: 17097 RVA: 0x00211AE8 File Offset: 0x0020FCE8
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

		// Token: 0x060042CA RID: 17098 RVA: 0x00211B3C File Offset: 0x0020FD3C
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
			if (appInstanceIds.Length > SPAppCatalog.MaxAppInstancesBatchSize)
			{
				throw new ArgumentOutOfRangeException("appInstanceIds", SPResource.GetString(CultureInfo.CurrentCulture, "MaxGetAppInstancesLimitExceeded", new object[] { SPAppCatalog.MaxAppInstancesBatchSize }));
			}
			SPAppAdministrationSecurityContext.DemandReadRights(site.RootWeb);
			SqlSession sqlSession = site.SqlSession;
			return SprocWrappers.GetAppInstancesByIds(sqlSession, site.ID, Thread.CurrentThread.CurrentUICulture.LCID, appInstanceIds);
		}

		// Token: 0x060042CB RID: 17099 RVA: 0x00211BD0 File Offset: 0x0020FDD0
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
			if (appInstanceIds.Length > SPAppCatalog.MaxAppInstancesBatchSize)
			{
				throw new ArgumentOutOfRangeException("appInstanceIds", SPResource.GetString(CultureInfo.CurrentCulture, "MaxGetAppInstancesLimitExceeded", new object[] { SPAppCatalog.MaxAppInstancesBatchSize }));
			}
			if (!SPDeveloperData.IsDeveloperSite(site))
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "InvalidDeveloperSite", new object[0]));
			}
			SPAppAdministrationSecurityContext.DemandInstallRights(site.RootWeb);
			SqlSession sqlSession = site.SqlSession;
			return SprocWrappers.GetAppInstancesByIds(sqlSession, site.ID, Thread.CurrentThread.CurrentUICulture.LCID, appInstanceIds);
		}

		// Token: 0x060042CC RID: 17100 RVA: 0x00211C84 File Offset: 0x0020FE84
		[ClientCallable]
		public static bool IsAppSideloadingEnabled()
		{
			return SPAppCatalog.IsAppSideloadingEnabled(SPContext.Current.Site);
		}

		// Token: 0x060042CD RID: 17101 RVA: 0x00211C98 File Offset: 0x0020FE98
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
			return flag || flag2;
		}

		// Token: 0x060042CE RID: 17102 RVA: 0x00211D0C File Offset: 0x0020FF0C
		internal static Dictionary<Guid, string> GetProductIdToAssetIdMapping(IEnumerable<Guid> productIds, SPContentDatabase database)
		{
			SqlSession sqlSession = database.SqlSession;
			SPAppAdministrationSecurityContext.DemandContentDatabaseMetadataReadRights();
			return SprocWrappers.GetAssetIdsFromProductIds(sqlSession, productIds);
		}

		// Token: 0x060042CF RID: 17103 RVA: 0x00211D2C File Offset: 0x0020FF2C
		internal static SPApp GetAppBySourceInfoId(SPWeb web, Guid sourceInfoId)
		{
			SPAppAdministrationSecurityContext.DemandReadRights(web);
			SPSite site = web.Site;
			return SprocWrappers.GetAppBySourceInfoId(site.SqlSession, site.ID, sourceInfoId);
		}

		// Token: 0x060042D0 RID: 17104 RVA: 0x00211D58 File Offset: 0x0020FF58
		internal static SPAppIcon GetAppInstanceIcon(SPWeb web, Guid appinstanceId, bool isTenantApp, byte[] packageFingerprint)
		{
			IconFormat iconFormat = IconFormat.Invalid;
			byte[] array = null;
			using (Stream appInstanceIconStream = SPAppCatalog.GetAppInstanceIconStream(web, appinstanceId, packageFingerprint, isTenantApp, out iconFormat))
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					appInstanceIconStream.CopyTo(memoryStream);
					array = memoryStream.ToArray();
				}
			}
			return new SPAppIcon
			{
				Content = array,
				MimeType = SPAppCatalog.GetMimeTypeforIconFormat(iconFormat)
			};
		}

		// Token: 0x060042D1 RID: 17105 RVA: 0x00211DDC File Offset: 0x0020FFDC
		internal static Stream GetAppInstanceIconStream(SPWeb web, Guid appinstanceId, byte[] packageFingerprint, bool isTenantApp, out IconFormat format)
		{
			format = IconFormat.Invalid;
			Stream stream = null;
			if (isTenantApp)
			{
				ULS.SendTraceTag(6112277U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Trying to get the icon from corp gallery site.");
				Guid guid = Guid.Empty;
				SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(web);
				guid = settings.HostSiteId;
				if (!(guid != Guid.Empty))
				{
					return stream;
				}
				using (SPSite spsite = new SPSite(guid, web.Site.Zone))
				{
					ULS.SendTraceTag(6112278U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Trying to get Icon stream from the corporate gallery to the stream.");
					return SPAppCatalog.GetAppIcon(appinstanceId, spsite.RootWeb, packageFingerprint, out format);
				}
			}
			ULS.SendTraceTag(6112279U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Trying to get Icon stream from the current site to the stream.");
			stream = SPAppCatalog.GetAppIcon(appinstanceId, web, packageFingerprint, out format);
			return stream;
		}

		// Token: 0x060042D2 RID: 17106 RVA: 0x00211EA4 File Offset: 0x002100A4
		internal static Stream GetAppIcon(Guid instanceId, SPWeb hostWeb, byte[] fingerprint, out IconFormat format)
		{
			SPAppAdministrationSecurityContext.DemandReadRights(hostWeb);
			SPSite site = hostWeb.Site;
			return SprocWrappers.GetAppIcon(site.SqlSession, site.ID, instanceId, fingerprint, out format);
		}

		// Token: 0x060042D3 RID: 17107 RVA: 0x00211ED4 File Offset: 0x002100D4
		internal static string GetMimeTypeforIconFormat(IconFormat format)
		{
			string text = string.Empty;
			switch (format)
			{
			case IconFormat.BMP:
				text = "image/bmp";
				break;
			case IconFormat.JPEG:
				text = "image/jpeg";
				break;
			case IconFormat.GIF:
				text = "image/gif";
				break;
			case IconFormat.PNG:
				text = "image/png";
				break;
			default:
				ULS.SendTraceTag(6112280U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Unknown IconFormat in GetMimeTypeforIconFormat");
				break;
			}
			return text;
		}

		// Token: 0x060042D4 RID: 17108 RVA: 0x00211F3C File Offset: 0x0021013C
		[ClientCallable]
		internal static SPAppDetails GetAppDetails(SPWeb web, SPAppInstance appInstance)
		{
			if (web == null)
			{
				ULS.SendTraceTag(6411591U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null web passed to SPAppCatalog.GetAppDetails.");
				throw new ArgumentNullException("web");
			}
			if (appInstance == null)
			{
				ULS.SendTraceTag(6411592U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null appInstance passed to SPAppCatalog.GetAppDetails.");
				throw new ArgumentNullException("appInstance");
			}
			SPAppMetadataDetail appDetails = appInstance.GetAppDetails(web);
			if (appDetails != null)
			{
				return new SPAppDetails(appDetails);
			}
			return null;
		}

		// Token: 0x060042D5 RID: 17109 RVA: 0x00211FA4 File Offset: 0x002101A4
		[ClientCallable]
		internal static string[] GetAppPermissionDescriptions(SPWeb web, SPAppInstance appInstance)
		{
			if (web == null)
			{
				ULS.SendTraceTag(6688963U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null web passed to SPAppCatalog.GetAppPermissionDescriptions.");
				throw new ArgumentNullException("web");
			}
			if (appInstance == null)
			{
				ULS.SendTraceTag(6688964U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "null appInstance passed to SPAppCatalog.GetAppPermissionDescriptions.");
				throw new ArgumentNullException("appInstance");
			}
			string[] array = null;
			SPAppManifest spappManifest = ((appInstance.App != null) ? appInstance.App.GetAppManifest(web) : null);
			if (spappManifest != null)
			{
				XElement effectivePermissions = spappManifest.GetEffectivePermissions();
				if (effectivePermissions != null)
				{
					array = SPAppPermissionProvider.GenerateDescriptionStringsForPermissionRequestXml(effectivePermissions);
				}
				else
				{
					ULS.SendTraceTag(6688965U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "There is no permission xml for appinstance {0}.", new object[] { appInstance.Id });
				}
			}
			else
			{
				ULS.SendTraceTag(6873612U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "There is no appManifest for appinstance {0}", new object[] { appInstance.Id });
			}
			return array;
		}

		// Token: 0x04002AAB RID: 10923
		internal static readonly int MaxAppInstancesBatchSize = 100;
	}
}
