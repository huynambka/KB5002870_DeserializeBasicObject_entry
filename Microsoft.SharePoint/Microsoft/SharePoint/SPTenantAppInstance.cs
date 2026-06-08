using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint
{
	// Token: 0x020016B6 RID: 5814
	[ClientCallableType(Name = "TenantAppInstance", ServerTypeId = "{729F09B7-A266-4D40-8689-0A1490156244}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
	internal sealed class SPTenantAppInstance
	{
		// Token: 0x0600EC97 RID: 60567 RVA: 0x005C9418 File Offset: 0x005C7618
		internal SPTenantAppInstance(Guid id, Guid webId, Guid siteId)
		{
			this.Id = id;
			this.WebId = webId;
			this.SiteId = siteId;
		}

		// Token: 0x1700486C RID: 18540
		// (get) Token: 0x0600EC98 RID: 60568 RVA: 0x005C9435 File Offset: 0x005C7635
		// (set) Token: 0x0600EC99 RID: 60569 RVA: 0x005C943D File Offset: 0x005C763D
		[ClientCallableProperty(SetProperty = false)]
		internal Guid Id { get; private set; }

		// Token: 0x1700486D RID: 18541
		// (get) Token: 0x0600EC9A RID: 60570 RVA: 0x005C9446 File Offset: 0x005C7646
		// (set) Token: 0x0600EC9B RID: 60571 RVA: 0x005C944E File Offset: 0x005C764E
		[ClientCallableProperty(SetProperty = false)]
		internal Guid WebId { get; private set; }

		// Token: 0x1700486E RID: 18542
		// (get) Token: 0x0600EC9C RID: 60572 RVA: 0x005C9457 File Offset: 0x005C7657
		// (set) Token: 0x0600EC9D RID: 60573 RVA: 0x005C945F File Offset: 0x005C765F
		[ClientCallableProperty(SetProperty = false)]
		internal Guid SiteId { get; private set; }

		// Token: 0x1700486F RID: 18543
		// (get) Token: 0x0600EC9E RID: 60574 RVA: 0x005C9468 File Offset: 0x005C7668
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetTenantAppInstanceCanonicalId(this.Id, this.WebId, this.SiteId);
			}
		}

		// Token: 0x0600EC9F RID: 60575 RVA: 0x005C94CC File Offset: 0x005C76CC
		internal SPAppManifest GetAppManifest(SPWeb web)
		{
			this.EnsureUserHasPermissions(web);
			if (this.m_appManifest != null)
			{
				return this.m_appManifest;
			}
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				this.FetchTenantAppInstance(web, delegate(SPWeb corpCatalogWeb, SPAppInstance appInstance)
				{
					if (appInstance.App != null)
					{
						this.m_appManifest = appInstance.App.GetAppManifest(corpCatalogWeb);
					}
				});
			});
			return this.m_appManifest;
		}

		// Token: 0x0600ECA0 RID: 60576 RVA: 0x005C9568 File Offset: 0x005C7768
		internal SPAppMetadataDetail GetAppDetails(SPWeb web)
		{
			this.EnsureUserHasPermissions(web);
			if (this.m_fetechAppDetails)
			{
				return this.m_appDetails;
			}
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				this.FetchTenantAppInstance(web, delegate(SPWeb corpCatalogWeb, SPAppInstance appInstance)
				{
					this.m_appDetails = appInstance.GetAppDetails(corpCatalogWeb);
					this.m_fetechAppDetails = true;
				});
			});
			return this.m_appDetails;
		}

		// Token: 0x0600ECA1 RID: 60577 RVA: 0x005C95BC File Offset: 0x005C77BC
		private void FetchTenantAppInstance(SPWeb web, SPTenantAppInstance.FetchTenantAppInstanceCallback callback)
		{
			SPCorporateCatalogUtils spcorporateCatalogUtils = new SPCorporateCatalogUtils();
			using (SPSite tenantCorporateCatalogSite = spcorporateCatalogUtils.GetTenantCorporateCatalogSite(web))
			{
				if (tenantCorporateCatalogSite == null)
				{
					ULS.SendTraceTag(6411595U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "No corporate catalog for web id: {0}.", new object[] { web.ID });
				}
				else
				{
					SPWeb rootWeb = tenantCorporateCatalogSite.RootWeb;
					if (this.m_appInstance == null)
					{
						this.m_appInstance = SPAppCatalog.GetAppInstance(rootWeb, this.Id);
					}
					if (this.m_appInstance == null)
					{
						ULS.SendTraceTag(6411596U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "No appInstance {0} installed on web id: {1}.", new object[] { this.Id, web.ID });
					}
					else
					{
						callback(rootWeb, this.m_appInstance);
					}
				}
			}
		}

		// Token: 0x0600ECA2 RID: 60578 RVA: 0x005C969C File Offset: 0x005C789C
		private void EnsureUserHasPermissions(SPWeb web)
		{
			if (!SPAppAdministrationSecurityContext.UserHasTenantAppAccess(web))
			{
				ULS.SendTraceTag(6411594U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "User has no permission to access tenant apps of the site with id: {0}.", new object[] { web.ID });
				throw new UnauthorizedAccessException();
			}
		}

		// Token: 0x0400949B RID: 38043
		private SPAppMetadataDetail m_appDetails;

		// Token: 0x0400949C RID: 38044
		private bool m_fetechAppDetails;

		// Token: 0x0400949D RID: 38045
		private SPAppManifest m_appManifest;

		// Token: 0x0400949E RID: 38046
		private SPAppInstance m_appInstance;

		// Token: 0x020016B7 RID: 5815
		// (Invoke) Token: 0x0600ECA4 RID: 60580
		private delegate void FetchTenantAppInstanceCallback(SPWeb web, SPAppInstance instance);
	}
}
