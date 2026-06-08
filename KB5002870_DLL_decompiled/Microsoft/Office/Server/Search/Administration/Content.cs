using System;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Content
{
	private SearchServiceApplication parent;

	private ContentSourceCollection contentSources;

	private ExtensionCollection extensionList;

	private CrawlRuleCollection crawlRules;

	private CrawlMappingCollection crawlMappings;

	private ContentStateInternal state;

	private DateTime lastRefresh;

	private SearchContext searchContext;

	private static readonly TimeSpan GauranteedFreshInterval = new TimeSpan(0, 0, 5);

	private ContentStateInternal State
	{
		get
		{
			if (state == null)
			{
				state = SearchApplication.SearchApi.GetContentState();
			}
			return state;
		}
	}

	public string DefaultGatheringAccount
	{
		get
		{
			RefreshIfNeeded();
			string text = State.defaultGatheringAccount;
			if (string.IsNullOrEmpty(text))
			{
				SearchService service = SearchService.GetService(((SPPersistedObject)parent).Farm);
				text = ((SPWindowsService)service).ProcessIdentity.Username;
			}
			return text;
		}
	}

	public string[] ClientCertificateNames
	{
		get
		{
			RefreshIfNeeded();
			return State.clientCertificateNames;
		}
	}

	public ContentSourceCollection ContentSources
	{
		get
		{
			if (contentSources == null)
			{
				contentSources = new ContentSourceCollection(this);
			}
			return contentSources;
		}
	}

	public ExtensionCollection ExtensionList
	{
		get
		{
			if (extensionList == null)
			{
				extensionList = new ExtensionCollection(this);
			}
			return extensionList;
		}
	}

	public CrawlRuleCollection CrawlRules
	{
		get
		{
			if (crawlRules == null)
			{
				crawlRules = new CrawlRuleCollection(this);
			}
			return crawlRules;
		}
	}

	public CrawlMappingCollection CrawlMappings
	{
		get
		{
			if (crawlMappings == null)
			{
				crawlMappings = new CrawlMappingCollection(this);
			}
			return crawlMappings;
		}
	}

	[Obsolete("This property is deprecated.")]
	public SearchContext Parent
	{
		get
		{
			if (searchContext == null)
			{
				searchContext = SearchContext.GetContext(SearchApplication);
			}
			return searchContext;
		}
	}

	public SearchServiceApplication SearchApplication => parent;

	public string[] ActiveDocuments
	{
		get
		{
			RefreshIfNeeded();
			return State.activeDocuments;
		}
	}

	public int RetryLimit
	{
		get
		{
			return State.retryLimit;
		}
		set
		{
			SearchObjectAccessChecker.CheckParentFarmRights(parent, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
			DataVerification.ThrowIfOutOfRange(value, "RetryLimit", 0, int.MaxValue);
			SearchApplication.SearchApi.SetRetryLimit(value);
			State.retryLimit = value;
		}
	}

	public bool LotusNotesConfigured
	{
		get
		{
			RefreshIfNeeded();
			return State.lotusNotesConfigured;
		}
	}

	public string[] ListKnownLotusNotesServers
	{
		get
		{
			RefreshIfNeeded();
			return State.listKnownLotusNotesServers;
		}
	}

	private void Initialize(SearchServiceApplication searchApp)
	{
		parent = searchApp;
		lastRefresh = DateTime.Now - TimeSpan.FromHours(1.0);
	}

	private void RefreshIfNeeded()
	{
		if ((DateTime.Now - lastRefresh).CompareTo(GauranteedFreshInterval) > 0)
		{
			state = SearchApplication.SearchApi.GetContentState();
			lastRefresh = DateTime.Now;
		}
	}

	[Obsolete("This constructor is deprecated now.")]
	public Content(SearchContext searchContext)
	{
		if (searchContext == null || (SPPersistedObject)(object)searchContext.SearchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentException("searchContext");
		}
		Initialize(searchContext.SearchApplication);
		SearchObjectAccessChecker.CheckParentFarmRights(parent, SearchObjectLevel.Ssa, SearchObjectRight.Read, throwException: true);
	}

	public Content(SearchServiceApplication searchApp)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApp");
		}
		Initialize(searchApp);
		SearchObjectAccessChecker.CheckParentFarmRights(parent, SearchObjectLevel.Ssa, SearchObjectRight.Read, throwException: true);
	}

	public void SetDefaultGatheringAccount(string account, SecureString password)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(parent, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		SearchApplication.SearchApi.SetDefaultGatheringAccount(account, SearchAdminUtils.SecureStringToString(password));
		State.defaultGatheringAccount = account;
	}

	public string[] ListKnownLotusNotesDatabases(string serverName)
	{
		return SearchApplication.SearchApi.ListKnownLotusNotesDatabases(serverName);
	}

	public bool DeleteCrawlInProgress()
	{
		return SearchApplication.SearchApi.IsDeleteCrawlInProgress();
	}

	public void PauseBackgroundActivity()
	{
		SearchObjectAccessChecker.CheckParentFarmRights(parent, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		SearchApplication.SearchApi.PauseSearchApplication(SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_FOR_EXTERNAL_REQUEST);
	}

	public void ResumeBackgroundActivity()
	{
		SearchObjectAccessChecker.CheckParentFarmRights(parent, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		SearchApplication.SearchApi.SetRequestToResumeSearchApplication(128, canWait: true);
		bool flag = false;
		while (!flag)
		{
			Thread.Sleep(10000);
			flag = SearchApplication.SearchApi.IsSearchApplicationResumed(128);
		}
	}
}
