using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Keywords
{
	internal SearchServiceApplicationProxy searchAdminProxy;

	internal Uri siteUrl;

	private Uri _owningSiteUrl;

	private Guid _siteId;

	internal KeywordCollection specialTerms;

	internal BestBetCollection bestBets;

	internal SPSite OwningSite => new SPSite(_owningSiteUrl.ToString());

	internal Guid SiteID => _siteId;

	public KeywordCollection AllKeywords => specialTerms;

	[Obsolete("This constructor is deprecated now.")]
	public Keywords(SearchContext searchContext, Uri url)
	{
		if (searchContext == null || (SPPersistedObject)(object)searchContext.SearchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentException("searchContext");
		}
		Initialize((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(searchContext.ServiceContext), url);
	}

	[Obsolete("This constructor is deprecated now.")]
	public Keywords(SearchServiceApplication searchApp, Uri url)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApp");
		}
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException();
		}
		SearchServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)local.ServiceProxies).GetValue<SearchServiceProxy>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new SearchServiceNotFoundException();
		}
		SPServiceApplicationProxyCollection applicationProxies = ((SPServiceProxy)value).ApplicationProxies;
		if (applicationProxies == null)
		{
			throw new SearchServiceNotFoundException();
		}
		SearchServiceApplicationProxy searchServiceApplicationProxy = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)applicationProxies).GetValue<SearchServiceApplicationProxy>(((SPPersistedObject)searchApp).Name);
		if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
		{
			foreach (SPServiceApplicationProxy item in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)applicationProxies)
			{
				searchServiceApplicationProxy = item as SearchServiceApplicationProxy;
				if (!((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null) && ((SPServiceApplication)searchApp).IsConnected((SPServiceApplicationProxy)(object)searchServiceApplicationProxy))
				{
					break;
				}
			}
		}
		if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
		{
			throw new SearchServiceNotFoundException();
		}
		Initialize(searchServiceApplicationProxy, url);
	}

	public Keywords(SearchServiceApplicationProxy searchAdminProxy, Uri url)
	{
		if ((SPPersistedObject)(object)searchAdminProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchAdminProxy");
		}
		Initialize(searchAdminProxy, url);
	}

	private void Initialize(SearchServiceApplicationProxy searchAdminProxy, Uri url)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		if (url == null)
		{
			throw new ArgumentNullException("url");
		}
		if ((SPPersistedObject)(object)searchAdminProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchAdminProxy");
		}
		_owningSiteUrl = url;
		SPSite val = new SPSite(url.ToString());
		try
		{
			_siteId = val.ID;
			UserVerification.ThrowIfNotSiteAuditor(val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		bestBets = new BestBetCollection(this);
		specialTerms = new KeywordCollection(this);
		siteUrl = url;
		this.searchAdminProxy = searchAdminProxy;
	}

	public BestBetCollection GetAllBestBets()
	{
		return bestBets;
	}

	public KeywordCollection GetFilteredKeywords(KeywordView view, KeywordFilter filter, string value)
	{
		return new KeywordCollection(this, view, filter, value);
	}

	public BestBetCollection GetFilteredBestBets(BestBetFilter filter, string value)
	{
		return new BestBetCollection(this, filter, value);
	}
}
