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

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AppTileCollection", ServerTypeId = "{8DD21099-80DB-4719-B12A-555456F8930C}", CollectionChildItemType = typeof(SPAppTile), SampleUrl = "{apiroot}/web/apptiles")]
internal sealed class SPAppTileCollection : IEnumerable<SPAppTile>, IEnumerable, IDisposable
{
	private SPWeb web;

	private bool initialized;

	private SPOutOfBoxAppCatalog appCatalog;

	private bool tenantCorporateCatalogAccessorInitialized;

	private bool siteCollectionCorporateCatalogAccessorInitialized;

	private ISPCorporateCatalogAccessor tenantCorporateCatalogAccessor;

	private ISPCorporateCatalogAccessor siteCollectionCorporateCatalogAccessor;

	private bool isCorpSite;

	private SortedSet<SPAppTile> apps;

	internal SPWeb Web => web;

	internal SPOutOfBoxAppCatalog AppCatalog
	{
		get
		{
			if (appCatalog == null)
			{
				appCatalog = new SPOutOfBoxAppCatalog(Web);
			}
			return appCatalog;
		}
	}

	private ISPCorporateCatalogAccessor SiteCollectionCorporateCatalogAccessor
	{
		get
		{
			if (!siteCollectionCorporateCatalogAccessorInitialized)
			{
				try
				{
					siteCollectionCorporateCatalogAccessorInitialized = true;
					siteCollectionCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(Web);
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(20726240u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in acquiring the CorporateCatalogAccessor: " + ex.ToString());
					siteCollectionCorporateCatalogAccessor = null;
				}
			}
			return siteCollectionCorporateCatalogAccessor;
		}
	}

	private ISPCorporateCatalogAccessor TenantCorporateCatalogAccessor
	{
		get
		{
			if (!tenantCorporateCatalogAccessorInitialized)
			{
				try
				{
					tenantCorporateCatalogAccessorInitialized = true;
					tenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(Web);
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(5269126u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in acquiring the CorporateCatalogAccess: " + ex.ToString());
					tenantCorporateCatalogAccessor = null;
				}
			}
			return tenantCorporateCatalogAccessor;
		}
	}

	internal bool IsCorpSite => isCorpSite;

	private SortedSet<SPAppTile> Apps
	{
		get
		{
			if (apps == null)
			{
				apps = new SortedSet<SPAppTile>();
			}
			return apps;
		}
	}

	internal SPAppTileCollection(SPWeb web)
	{
		ULS.SendTraceTag(5269124u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "AppTileCollection instantiated.");
		this.web = web;
		if (web == null)
		{
			ULS.SendTraceTag(5269125u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AppTileCollection instantiated with a NULL web.");
			throw new ArgumentException(null, "web");
		}
	}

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
			return SiteCollectionCorporateCatalogAccessor;
		}
		return TenantCorporateCatalogAccessor;
	}

	private void InitializeListAndDoclibApps()
	{
		ULS.SendTraceTag(5269127u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Acquiring lists and doclibs.");
		int num = 0;
		try
		{
			SPListCollection listsOfType = Web.GetListsOfType(SPBaseType.UnspecifiedBaseType, SPBaseType.UnspecifiedBaseType, bGetRecycleBinCount: true);
			if (SPContext.Current != null)
			{
				HttpContext current = HttpContext.Current;
				if (SPMobileUtility.IsMobilePageRequest(current, current.Request.Browser))
				{
					listsOfType.IncludeMobileDefaultViewUrl = true;
				}
			}
			foreach (SPList item in listsOfType)
			{
				if (!item.Hidden)
				{
					if (item.BaseTemplate == SPListTemplateType.DocumentLibrary)
					{
						Apps.Add(new SPDocLibTile(item, this));
					}
					else if (item.BaseTemplate == SPListTemplateType.GenericList)
					{
						Apps.Add(new SPListTile(item, this));
					}
					else
					{
						Apps.Add(new SPCommonListTile(item, this));
					}
					num++;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5269128u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in acquiring the lists and doclibs: " + ex.ToString());
			throw;
		}
		ULS.SendTraceTag(5269129u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Done acquiring " + num.ToString(CultureInfo.InvariantCulture) + " lists and doclibs.");
	}

	private void InitializeTenantApps()
	{
		ULS.SendTraceTag(5269130u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Acquiring tenant apps.");
		int num = 0;
		try
		{
			Dictionary<string, TenantAppRecord> tenantApps = null;
			if (SPAppAdministrationSecurityContext.UserHasTenantAppAccess(Web))
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					SPCorporateCuratedGallerySettingsBase sPCorporateCuratedGallerySettingsBase = null;
					Guid guid = Guid.Empty;
					try
					{
						sPCorporateCuratedGallerySettingsBase = SPCorporateCuratedGallerySettingsFactory.GetSettings(Web);
						guid = sPCorporateCuratedGallerySettingsBase.HostSiteId;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(5269131u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in acquiring the corporate curated gallery settings: " + ex2.ToString());
					}
					if (sPCorporateCuratedGallerySettingsBase != null)
					{
						isCorpSite = guid == Web.Site.ID && Web.IsRootWeb;
						if (guid != Guid.Empty && !isCorpSite)
						{
							using (SPSite sPSite = new SPSite(guid, Web.Site.Zone))
							{
								try
								{
									SqlSession sqlSession = sPSite.ContentDatabase.SqlSession;
									int lCID = Thread.CurrentThread.CurrentUICulture.LCID;
									uint hash = 0u;
									using (new SPSimpleUsageMonitoredScope("SPAppTileCollection.InitializeTenantApps"))
									{
										tenantApps = SprocWrappers.GetTenantAppInfo(sqlSession, sPSite, Web, lCID, onlyUIVisibleApps: true, out hash);
									}
								}
								finally
								{
									sPSite.RootWeb.Close();
									sPSite.Close();
								}
							}
						}
					}
					else
					{
						ULS.SendTraceTag(5269132u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The corporate curated gallery settings object is null.");
					}
				});
			}
			if (tenantApps != null)
			{
				foreach (TenantAppRecord value in tenantApps.Values)
				{
					Apps.Add(new SPTenantAppTile(value, this));
					num++;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5269133u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in acquiring tenant apps: " + ex.ToString());
			throw;
		}
		ULS.SendTraceTag(5269134u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Done acquiring " + num.ToString(CultureInfo.InvariantCulture) + " tenant apps.");
	}

	private void InitializeWebInstanceApps()
	{
		ULS.SendTraceTag(5269135u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Acquiring web instance apps.");
		int num = 0;
		try
		{
			IList<SPAppInstance> appInstances = SPAppCatalog.GetAppInstances(Web);
			foreach (SPAppInstance item in appInstances)
			{
				Apps.Add(new SPInstanceAppTile(item, this));
				num++;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5269136u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in acquiring instance apps: " + ex.ToString());
		}
		ULS.SendTraceTag(5269137u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Done acquiring " + num.ToString(CultureInfo.InvariantCulture) + " web instance apps.");
	}

	private void InitializeFeatureApps()
	{
		ULS.SendTraceTag(5269138u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Acquiring feature apps.");
		int num = 0;
		try
		{
			foreach (SPFeature item in (IEnumerable<SPFeature>)Web.Features)
			{
				if (item.Definition != null && item.Definition.ShowInStoreFront)
				{
					Apps.Add(new SPFeatureAppTile(item, this));
					num++;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5269139u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in acquiring feature apps: " + ex.ToString());
			throw;
		}
		ULS.SendTraceTag(5269140u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Done acquiring " + num.ToString(CultureInfo.InvariantCulture) + " feature apps.");
	}

	private void InitializeApps()
	{
		if (initialized)
		{
			return;
		}
		ULS.SendTraceTag(5269141u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Acquiring apps.");
		uint startTag = TaggingUtilities.ReserveTag(5269142u);
		uint successTag = TaggingUtilities.ReserveTag(5269143u);
		uint unexpectedFailureTag = TaggingUtilities.ReserveTag(5269144u);
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Fetching Web APPs", startTag, successTag, unexpectedFailureTag))
		{
			try
			{
				InitializeTenantApps();
				InitializeListAndDoclibApps();
				InitializeWebInstanceApps();
				InitializeFeatureApps();
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex.ToString());
				throw;
			}
		}
		initialized = true;
		ULS.SendTraceTag(5269145u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Done acquiring " + Apps.Count.ToString(CultureInfo.InvariantCulture) + " apps.");
	}

	IEnumerator<SPAppTile> IEnumerable<SPAppTile>.GetEnumerator()
	{
		InitializeApps();
		foreach (SPAppTile app in Apps)
		{
			yield return app;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<SPAppTile>)this).GetEnumerator();
	}

	void IDisposable.Dispose()
	{
		if (tenantCorporateCatalogAccessor != null)
		{
			tenantCorporateCatalogAccessor.Dispose();
			tenantCorporateCatalogAccessor = null;
		}
		if (siteCollectionCorporateCatalogAccessor != null)
		{
			siteCollectionCorporateCatalogAccessor.Dispose();
			siteCollectionCorporateCatalogAccessor = null;
		}
	}
}
