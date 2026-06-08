using System;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[DebuggerDisplay("{DebugText}")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class CachedAreaLookupBase
{
	private readonly SPSite site;

	private readonly bool webIdIsInput;

	private Guid? webId = null;

	private readonly bool areaIdIsInput;

	private string areaId;

	private readonly bool cachedAreaIsInput;

	private ICachedArea cachedArea;

	private bool performedLookup;

	public SPSite Site => site;

	public Guid SiteId => site.ID;

	public Guid SubscriptionId => CommonUtilities.GetSubscriptionIdForSite(Site);

	public bool WebIdIsInput => webIdIsInput;

	public bool AreaIdIsInput => areaIdIsInput;

	public bool CachedAreaIsInput => cachedAreaIsInput;

	public bool PerformedLookup => performedLookup;

	public bool LookupFailed
	{
		get
		{
			if (performedLookup && (!webId.HasValue || areaId == null || cachedArea == null))
			{
				return true;
			}
			return false;
		}
	}

	public string DebugText
	{
		get
		{
			string text = ((areaId != null) ? ("AreaId=" + areaId) : ((!webId.HasValue) ? "(invalid)" : ("WebId=" + webId)));
			return text + (PerformedLookup ? " (resolved)" : " (unresolved)");
		}
	}

	private CachedAreaLookupBase(SPSite site)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		this.site = site;
	}

	public CachedAreaLookupBase(SPSite site, Guid webId)
		: this(site)
	{
		webIdIsInput = true;
		this.webId = webId;
	}

	public CachedAreaLookupBase(SPSite site, string areaId)
		: this(site)
	{
		CommonUtilities.ConfirmNotNull(areaId, "areaId");
		this.site = site;
		areaIdIsInput = true;
		this.areaId = areaId;
	}

	public CachedAreaLookupBase(SPSite site, ICachedArea cachedArea)
		: this(site)
	{
		CommonUtilities.ConfirmNotNull(cachedArea, "cachedArea");
		ICacheManager cacheManager = cachedArea.ObjectFactory.CacheManager;
		CommonUtilities.ConfirmNotNull(cachedArea, "cacheManager");
		if (cacheManager.SiteId != Site.ID)
		{
			throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState"));
		}
		webIdIsInput = true;
		webId = cachedArea.WebId;
		areaIdIsInput = true;
		areaId = cachedArea.ID;
		cachedAreaIsInput = true;
		this.cachedArea = cachedArea;
		performedLookup = true;
	}

	public CachedAreaLookupBase(SPWeb web)
		: this(web.Site)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		webIdIsInput = true;
		webId = web.ID;
	}

	public Guid? GetWebId()
	{
		if (!webIdIsInput)
		{
			EnsureLookup(errorsAsExceptions: true);
		}
		return webId;
	}

	public string GetAreaId()
	{
		if (!areaIdIsInput)
		{
			EnsureLookup(errorsAsExceptions: true);
		}
		return areaId;
	}

	public ICachedArea GetCachedAreaOrNull()
	{
		try
		{
			EnsureLookup(errorsAsExceptions: false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6369473u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CachedAreaReference: Lookup for " + DebugText + " failed due to an unexpected exception: " + ex.Message);
		}
		return cachedArea;
	}

	public ICachedArea GetCachedAreaOrException()
	{
		EnsureLookup(errorsAsExceptions: true);
		return cachedArea;
	}

	private void EnsureLookup(bool errorsAsExceptions)
	{
		if (performedLookup)
		{
			return;
		}
		performedLookup = true;
		ICacheManager manager = CacheManagerFactory.GetManager(Site);
		if (manager == null)
		{
			ULS.SendTraceTag(6369474u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CachedAreaLookupBase: Lookup for " + DebugText + " failed to find the SPSite " + SiteId.ToString());
			if (!errorsAsExceptions)
			{
				return;
			}
			throw new InvalidOperationException(Resources.GetFormattedString("CachedAreaLookupCannotFindSPSite", DebugText));
		}
		ICachedArea cachedArea;
		if (areaIdIsInput)
		{
			ULS.SendTraceTag(6369476u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "CachedAreaLookupBase: Looking up URL {0}", areaId.ToString());
			cachedArea = manager.ObjectFactory.CreateWebFromUrl(areaId);
		}
		else
		{
			ULS.SendTraceTag(6369478u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "CachedAreaLookupBase: Looking up GUID {0}", webId.Value.ToString());
			cachedArea = manager.ObjectFactory.CreateWebFromWebId(webId.Value);
		}
		if (cachedArea == null)
		{
			ULS.SendTraceTag(6369479u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CachedAreaLookupBase: Lookup for {0} failed to find a web", DebugText);
			if (!errorsAsExceptions)
			{
				return;
			}
			throw new InvalidOperationException(Resources.GetFormattedString("CachedAreaLookupCannotFindArea", DebugText));
		}
		if (!webIdIsInput)
		{
			webId = cachedArea.WebId;
		}
		else if (webId != cachedArea.WebId)
		{
			ULS.SendTraceTag(6369480u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CachedAreaLookupBase: Lookup for {0} failed to obtain ICachedArea because its WebId GUID was reassigned.", DebugText);
			if (errorsAsExceptions)
			{
				throw new InvalidOperationException(Resources.GetFormattedString("CachedAreaLookupReassignedId", DebugText));
			}
			return;
		}
		if (!areaIdIsInput)
		{
			areaId = cachedArea.ID;
		}
		this.cachedArea = cachedArea;
	}

	public CachedAreaLookupBase GetCleanLookup()
	{
		if (!PerformedLookup)
		{
			return this;
		}
		if (webIdIsInput)
		{
			return new CachedAreaLookupBase(site, webId.Value);
		}
		ULS.ShipAssertTag(6369481u, ULSCat.msoulscat_CMS_Publishing, areaIdIsInput);
		return new CachedAreaLookupBase(site, areaId);
	}

	public override string ToString()
	{
		return "CachedAreaLookupBase: " + DebugText;
	}
}
