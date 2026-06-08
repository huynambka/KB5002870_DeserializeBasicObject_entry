using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001280 RID: 4736
	[ClientCallableType(Name = "AppTileCollection", ServerTypeId = "{8DD21099-80DB-4719-B12A-555456F8930C}", CollectionChildItemType = typeof(SPAppTile), SampleUrl = "{apiroot}/web/apptiles")]
	internal sealed class SPAppTileCollection : IEnumerable<SPAppTile>, IEnumerable, IDisposable
	{
		// Token: 0x0600BBC4 RID: 48068 RVA: 0x004C279C File Offset: 0x004C099C
		internal SPAppTileCollection(SPWeb web)
		{
			ULS.SendTraceTag(5269124U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "AppTileCollection instantiated.");
			this.web = web;
			if (web == null)
			{
				ULS.SendTraceTag(5269125U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AppTileCollection instantiated with a NULL web.");
				throw new ArgumentException(null, "web");
			}
		}

		// Token: 0x1700380D RID: 14349
		// (get) Token: 0x0600BBC5 RID: 48069 RVA: 0x004C27F1 File Offset: 0x004C09F1
		internal SPWeb Web
		{
			get
			{
				return this.web;
			}
		}

		// Token: 0x1700380E RID: 14350
		// (get) Token: 0x0600BBC6 RID: 48070 RVA: 0x004C27F9 File Offset: 0x004C09F9
		internal SPOutOfBoxAppCatalog AppCatalog
		{
			get
			{
				if (this.appCatalog == null)
				{
					this.appCatalog = new SPOutOfBoxAppCatalog(this.Web);
				}
				return this.appCatalog;
			}
		}

		// Token: 0x0600BBC7 RID: 48071 RVA: 0x004C281C File Offset: 0x004C0A1C
		internal ISPCorporateCatalogAccessor GetCorporateCatalogAccessor(SPAppInstance appInstance)
		{
			if (appInstance == null)
			{
				throw new ArgumentException("appInstance");
			}
			if (appInstance.App == null)
			{
				throw new ArgumentException("appInstance.App");
			}
			if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog") && appInstance.App.Source == SPAppSource.SiteCollectionCorporateCatalog)
			{
				return this.SiteCollectionCorporateCatalogAccessor;
			}
			return this.TenantCorporateCatalogAccessor;
		}

		// Token: 0x1700380F RID: 14351
		// (get) Token: 0x0600BBC8 RID: 48072 RVA: 0x004C287C File Offset: 0x004C0A7C
		private ISPCorporateCatalogAccessor SiteCollectionCorporateCatalogAccessor
		{
			get
			{
				if (!this.siteCollectionCorporateCatalogAccessorInitialized)
				{
					try
					{
						this.siteCollectionCorporateCatalogAccessorInitialized = true;
						this.siteCollectionCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(this.Web);
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(20726240U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in acquiring the CorporateCatalogAccessor: " + ex.ToString());
						this.siteCollectionCorporateCatalogAccessor = null;
					}
				}
				return this.siteCollectionCorporateCatalogAccessor;
			}
		}

		// Token: 0x17003810 RID: 14352
		// (get) Token: 0x0600BBC9 RID: 48073 RVA: 0x004C28EC File Offset: 0x004C0AEC
		private ISPCorporateCatalogAccessor TenantCorporateCatalogAccessor
		{
			get
			{
				if (!this.tenantCorporateCatalogAccessorInitialized)
				{
					try
					{
						this.tenantCorporateCatalogAccessorInitialized = true;
						this.tenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(this.Web);
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(5269126U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in acquiring the CorporateCatalogAccess: " + ex.ToString());
						this.tenantCorporateCatalogAccessor = null;
					}
				}
				return this.tenantCorporateCatalogAccessor;
			}
		}

		// Token: 0x17003811 RID: 14353
		// (get) Token: 0x0600BBCA RID: 48074 RVA: 0x004C295C File Offset: 0x004C0B5C
		internal bool IsCorpSite
		{
			get
			{
				return this.isCorpSite;
			}
		}

		// Token: 0x0600BBCB RID: 48075 RVA: 0x004C2964 File Offset: 0x004C0B64
		private void InitializeListAndDoclibApps()
		{
			ULS.SendTraceTag(5269127U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Acquiring lists and doclibs.");
			int num = 0;
			try
			{
				SPListCollection listsOfType = this.Web.GetListsOfType(SPBaseType.UnspecifiedBaseType, SPBaseType.UnspecifiedBaseType, true);
				if (SPContext.Current != null)
				{
					HttpContext httpContext = HttpContext.Current;
					if (SPMobileUtility.IsMobilePageRequest(httpContext, httpContext.Request.Browser))
					{
						listsOfType.IncludeMobileDefaultViewUrl = true;
					}
				}
				foreach (object obj in listsOfType)
				{
					SPList splist = (SPList)obj;
					if (!splist.Hidden)
					{
						if (splist.BaseTemplate == SPListTemplateType.DocumentLibrary)
						{
							this.Apps.Add(new SPDocLibTile(splist, this));
						}
						else if (splist.BaseTemplate == SPListTemplateType.GenericList)
						{
							this.Apps.Add(new SPListTile(splist, this));
						}
						else
						{
							this.Apps.Add(new SPCommonListTile(splist, this));
						}
						num++;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5269128U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in acquiring the lists and doclibs: " + ex.ToString());
				throw;
			}
			ULS.SendTraceTag(5269129U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Done acquiring " + num.ToString(CultureInfo.InvariantCulture) + " lists and doclibs.");
		}

		// Token: 0x0600BBCC RID: 48076 RVA: 0x004C2C60 File Offset: 0x004C0E60
		private void InitializeTenantApps()
		{
			ULS.SendTraceTag(5269130U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Acquiring tenant apps.");
			int num = 0;
			try
			{
				Dictionary<string, TenantAppRecord> tenantApps = null;
				if (SPAppAdministrationSecurityContext.UserHasTenantAppAccess(this.Web))
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						SPCorporateCuratedGallerySettingsBase spcorporateCuratedGallerySettingsBase = null;
						Guid guid = Guid.Empty;
						try
						{
							spcorporateCuratedGallerySettingsBase = SPCorporateCuratedGallerySettingsFactory.GetSettings(this.Web);
							guid = spcorporateCuratedGallerySettingsBase.HostSiteId;
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(5269131U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in acquiring the corporate curated gallery settings: " + ex2.ToString());
						}
						if (spcorporateCuratedGallerySettingsBase != null)
						{
							this.isCorpSite = guid == this.Web.Site.ID && this.Web.IsRootWeb;
							if (!(guid != Guid.Empty) || this.isCorpSite)
							{
								return;
							}
							using (SPSite spsite = new SPSite(guid, this.Web.Site.Zone))
							{
								try
								{
									SqlSession sqlSession = spsite.ContentDatabase.SqlSession;
									int lcid = Thread.CurrentThread.CurrentUICulture.LCID;
									uint num2 = 0U;
									using (new SPSimpleUsageMonitoredScope("SPAppTileCollection.InitializeTenantApps"))
									{
										tenantApps = SprocWrappers.GetTenantAppInfo(sqlSession, spsite, this.Web, lcid, true, out num2);
									}
								}
								finally
								{
									spsite.RootWeb.Close();
									spsite.Close();
								}
								return;
							}
						}
						ULS.SendTraceTag(5269132U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The corporate curated gallery settings object is null.");
					});
				}
				if (tenantApps != null)
				{
					foreach (TenantAppRecord tenantAppRecord in tenantApps.Values)
					{
						this.Apps.Add(new SPTenantAppTile(tenantAppRecord, this));
						num++;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5269133U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in acquiring tenant apps: " + ex.ToString());
				throw;
			}
			ULS.SendTraceTag(5269134U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Done acquiring " + num.ToString(CultureInfo.InvariantCulture) + " tenant apps.");
		}

		// Token: 0x0600BBCD RID: 48077 RVA: 0x004C2D84 File Offset: 0x004C0F84
		private void InitializeWebInstanceApps()
		{
			ULS.SendTraceTag(5269135U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Acquiring web instance apps.");
			int num = 0;
			try
			{
				IList<SPAppInstance> appInstances = SPAppCatalog.GetAppInstances(this.Web);
				foreach (SPAppInstance spappInstance in appInstances)
				{
					this.Apps.Add(new SPInstanceAppTile(spappInstance, this));
					num++;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5269136U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in acquiring instance apps: " + ex.ToString());
			}
			ULS.SendTraceTag(5269137U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Done acquiring " + num.ToString(CultureInfo.InvariantCulture) + " web instance apps.");
		}

		// Token: 0x0600BBCE RID: 48078 RVA: 0x004C2E64 File Offset: 0x004C1064
		private void InitializeFeatureApps()
		{
			ULS.SendTraceTag(5269138U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Acquiring feature apps.");
			int num = 0;
			try
			{
				foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)this.Web.Features))
				{
					if (spfeature.Definition != null && spfeature.Definition.ShowInStoreFront)
					{
						this.Apps.Add(new SPFeatureAppTile(spfeature, this));
						num++;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5269139U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in acquiring feature apps: " + ex.ToString());
				throw;
			}
			ULS.SendTraceTag(5269140U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Done acquiring " + num.ToString(CultureInfo.InvariantCulture) + " feature apps.");
		}

		// Token: 0x0600BBCF RID: 48079 RVA: 0x004C2F58 File Offset: 0x004C1158
		private void InitializeApps()
		{
			if (!this.initialized)
			{
				ULS.SendTraceTag(5269141U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Acquiring apps.");
				uint num = TaggingUtilities.ReserveTag(5269142U);
				uint num2 = TaggingUtilities.ReserveTag(5269143U);
				uint num3 = TaggingUtilities.ReserveTag(5269144U);
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Fetching Web APPs", num, num2, num3, SPLogType.Engagement, null))
				{
					try
					{
						this.InitializeTenantApps();
						this.InitializeListAndDoclibApps();
						this.InitializeWebInstanceApps();
						this.InitializeFeatureApps();
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(ex.ToString(), null);
						throw;
					}
				}
				this.initialized = true;
				ULS.SendTraceTag(5269145U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Done acquiring " + this.Apps.Count.ToString(CultureInfo.InvariantCulture) + " apps.");
			}
		}

		// Token: 0x17003812 RID: 14354
		// (get) Token: 0x0600BBD0 RID: 48080 RVA: 0x004C3054 File Offset: 0x004C1254
		private SortedSet<SPAppTile> Apps
		{
			get
			{
				if (this.apps == null)
				{
					this.apps = new SortedSet<SPAppTile>();
				}
				return this.apps;
			}
		}

		// Token: 0x0600BBD1 RID: 48081 RVA: 0x004C31AC File Offset: 0x004C13AC
		IEnumerator<SPAppTile> IEnumerable<SPAppTile>.GetEnumerator()
		{
			this.InitializeApps();
			foreach (SPAppTile app in this.Apps)
			{
				yield return app;
			}
			yield break;
		}

		// Token: 0x0600BBD2 RID: 48082 RVA: 0x004C31C8 File Offset: 0x004C13C8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<SPAppTile>)this).GetEnumerator();
		}

		// Token: 0x0600BBD3 RID: 48083 RVA: 0x004C31D0 File Offset: 0x004C13D0
		void IDisposable.Dispose()
		{
			if (this.tenantCorporateCatalogAccessor != null)
			{
				this.tenantCorporateCatalogAccessor.Dispose();
				this.tenantCorporateCatalogAccessor = null;
			}
			if (this.siteCollectionCorporateCatalogAccessor != null)
			{
				this.siteCollectionCorporateCatalogAccessor.Dispose();
				this.siteCollectionCorporateCatalogAccessor = null;
			}
		}

		// Token: 0x04006E98 RID: 28312
		private SPWeb web;

		// Token: 0x04006E99 RID: 28313
		private bool initialized;

		// Token: 0x04006E9A RID: 28314
		private SPOutOfBoxAppCatalog appCatalog;

		// Token: 0x04006E9B RID: 28315
		private bool tenantCorporateCatalogAccessorInitialized;

		// Token: 0x04006E9C RID: 28316
		private bool siteCollectionCorporateCatalogAccessorInitialized;

		// Token: 0x04006E9D RID: 28317
		private ISPCorporateCatalogAccessor tenantCorporateCatalogAccessor;

		// Token: 0x04006E9E RID: 28318
		private ISPCorporateCatalogAccessor siteCollectionCorporateCatalogAccessor;

		// Token: 0x04006E9F RID: 28319
		private bool isCorpSite;

		// Token: 0x04006EA0 RID: 28320
		private SortedSet<SPAppTile> apps;
	}
}
