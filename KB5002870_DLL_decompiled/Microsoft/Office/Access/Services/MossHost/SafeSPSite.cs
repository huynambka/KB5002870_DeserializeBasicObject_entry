using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Access.Services.MossHost;

internal class SafeSPSite : IDisposable
{
	internal delegate SafeSPSite CreateFromWeb(SPSite siteTrusted);

	private SPSite m_siteDontUse;

	private SPSite Site => m_siteDontUse;

	internal Guid ID => m_siteDontUse.ID;

	internal SPUserToken UserToken => Site.UserToken;

	internal SPWorkflowManager WorkflowManager => Site.WorkflowManager;

	internal SafeSPWeb RootWeb => SafeSPWeb.GetSiteRootWeb(this);

	internal SPWebCollection AllWebs => Site.AllWebs;

	internal string Url => Site.Url;

	internal bool ReadOnly => Site.ReadOnly;

	internal int CompatibilityLevel => Site.CompatibilityLevel;

	internal SPWebApplication WebApplication => Site.WebApplication;

	internal SPUrlZone Zone => Site.Zone;

	internal SPSiteSubscription SiteSubscription => Site.SiteSubscription;

	internal bool AllowUnsafeUpdates
	{
		get
		{
			return Site.AllowUnsafeUpdates;
		}
		set
		{
			Site.AllowUnsafeUpdates = value;
		}
	}

	internal SPUser SystemAccount => Site.SystemAccount;

	internal bool IsReadLocked => Site.IsReadLocked;

	private static SafeSPSite CreateSiteFromWeb(SPSite siteTrusted)
	{
		return new SafeSPSite(siteTrusted);
	}

	internal static SafeSPSite GetSiteFromWeb(SafeSPWeb safeweb)
	{
		return safeweb.GetSite(CreateSiteFromWeb);
	}

	private SafeSPSite(SPSite site)
	{
		m_siteDontUse = site;
	}

	internal SafeSPSite(SafeSPSite safesite)
	{
		m_siteDontUse = safesite.Site;
	}

	internal SafeSPSite(SPContext context)
	{
		m_siteDontUse = context.Site;
	}

	internal SafeSPSite(string container)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		m_siteDontUse = new SPSite(container);
	}

	internal SafeSPSite(Guid compareSiteId)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		m_siteDontUse = new SPSite(compareSiteId);
	}

	internal SafeSPSite(Guid compareSiteId, SPUserToken userToken)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		m_siteDontUse = new SPSite(compareSiteId, userToken);
	}

	internal SafeSPSite(string requestUrl, SPUserToken userToken)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		m_siteDontUse = new SPSite(requestUrl, userToken);
	}

	internal SafeSPSite(Guid siteId, SPUrlZone siteZone, SPUserToken userToken)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		m_siteDontUse = new SPSite(siteId, siteZone, userToken);
	}

	internal SafeSPWeb GetRootWeb(SafeSPWeb.CreateFromWeb funcCreateSafeWeb)
	{
		return funcCreateSafeWeb(Site.RootWeb);
	}

	internal ReadOnlyCollection<SPColor> ColorPalettesFromSite()
	{
		return SPColor.GetColorPalettesFromFolder(Site, SPUtility.CurrentThemeFolderName, false);
	}

	internal string MakeFullUrl(string url)
	{
		return Site.MakeFullUrl(url);
	}

	internal SafeSPWeb OpenWeb()
	{
		return SafeSPWeb.GetSiteOpenWeb(this);
	}

	internal SafeSPWeb OpenSafeWeb(SafeSPWeb.CreateFromWeb funcCreateSafeWeb)
	{
		return funcCreateSafeWeb(Site.OpenWeb());
	}

	internal SafeSPWeb OpenWeb(Guid guid)
	{
		return SafeSPWeb.GetSiteOpenWeb(this, guid);
	}

	internal SafeSPWeb OpenSafeWeb(SafeSPWeb.CreateFromWeb funcCreateSafeWeb, Guid guid)
	{
		return funcCreateSafeWeb(Site.OpenWeb(guid));
	}

	internal SafeSPWeb OpenWeb(string url)
	{
		return SafeSPWeb.GetSiteOpenWeb(this, url);
	}

	internal SafeSPWeb OpenSafeWeb(SafeSPWeb.CreateFromWeb funcCreateSafeWeb, string url)
	{
		return funcCreateSafeWeb(Site.OpenWeb(url));
	}

	internal SafeSPWeb OpenWeb(SPAppInstance appInstance)
	{
		string url = HttpUtility.UrlDecode(appInstance.AppWebFullUrl.AbsolutePath);
		return OpenWeb(url);
	}

	internal static bool ValidateDomainCompatibility(SafeSPSite site1, SafeSPSite site2)
	{
		return SPSite.ValidateDomainCompatibility(site1.Site, site2.Site);
	}

	internal SPServiceContext GetContext()
	{
		return SPServiceContext.GetContext(Site);
	}

	internal SPAppInstance GetAppInstance(Guid instanceId)
	{
		if (!TryGetAppInstance(instanceId, out var appInstance))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not retrieve appInstance with ID '{0}' for site '{1}'", new object[2] { instanceId, Site.ID }));
		}
		return appInstance;
	}

	internal bool TryGetAppInstance(Guid instanceId, out SPAppInstance appInstance)
	{
		return SPAppCatalog.TryGetAppInstance(Site, instanceId, ref appInstance);
	}

	internal bool TryGetWeb(SPAppInstance appInstance, out SafeSPWeb web)
	{
		web = null;
		if (appInstance == null)
		{
			return false;
		}
		try
		{
			web = OpenWeb(appInstance);
			return web != null;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5023314u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "SafeSPSite.TryGetWeb: Failed to get web for app Instance '{0}'. Exception: {{{1}}}", appInstance.Id, ex);
		}
		return false;
	}

	public void Dispose()
	{
		m_siteDontUse.Dispose();
	}
}
