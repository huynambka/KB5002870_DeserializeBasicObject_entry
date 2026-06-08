using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.MSSITLB;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ContentSource
{
	private int id;

	private bool systemCreated;

	private string name;

	private string tag;

	private Schedule fullSchedule;

	private Schedule incSchedule;

	private ContentSourceCollection parent;

	private StartAddressCollection startSeeds;

	private string[] allowedProtocols;

	private bool onlyVirtualServersAllowed;

	private HttpVersion httpProtocol;

	private DateTime lastRefresh;

	private CrawlStatus crawlStatus;

	private ContinuousCrawlStatus continuousCrawlStatus;

	private DateTime crawlStarted;

	private DateTime crawlCompleted;

	private int crawlPriority;

	private int refreshCrawls;

	private int deleteCount;

	private int errorCount;

	private int levelHighErrorCount;

	private int levelImportantRecurringErrorCount;

	private int levelHighRecurringErrorCount;

	private int successCount;

	private int warningCount;

	private int levelHighTotalCount;

	private int levelImportantTotalCount;

	private static char[] invalidNameChars = new char[1] { '"' };

	private static readonly TimeSpan GauranteedFreshInterval = new TimeSpan(0, 0, 5);

	internal string[] AllowedProtocols
	{
		get
		{
			return allowedProtocols;
		}
		set
		{
			allowedProtocols = value;
		}
	}

	internal bool OnlyVirtualServersAllowed
	{
		get
		{
			return onlyVirtualServersAllowed;
		}
		set
		{
			onlyVirtualServersAllowed = value;
		}
	}

	public int DeleteCount
	{
		get
		{
			RefreshIfNeeded();
			return deleteCount;
		}
	}

	public int ErrorCount
	{
		get
		{
			RefreshIfNeeded();
			return errorCount;
		}
	}

	public int LevelHighErrorCount
	{
		get
		{
			RefreshIfNeeded();
			return levelHighErrorCount;
		}
	}

	public int LevelImportantRecurringErrorCount
	{
		get
		{
			RefreshIfNeeded();
			return levelImportantRecurringErrorCount;
		}
	}

	public int LevelHighRecurringErrorCount
	{
		get
		{
			RefreshIfNeeded();
			return levelHighRecurringErrorCount;
		}
	}

	public int SuccessCount
	{
		get
		{
			RefreshIfNeeded();
			return successCount;
		}
	}

	public int WarningCount
	{
		get
		{
			RefreshIfNeeded();
			return warningCount;
		}
	}

	public int LevelHighTotalCount
	{
		get
		{
			RefreshIfNeeded();
			return levelHighTotalCount;
		}
	}

	public int LevelImportantTotalCount
	{
		get
		{
			RefreshIfNeeded();
			return levelImportantTotalCount;
		}
	}

	public ContentSourceCollection Parent => parent;

	public StartAddressCollection StartAddresses => startSeeds;

	public int Id => id;

	internal bool SystemCreated => systemCreated;

	public string Tag
	{
		get
		{
			return tag;
		}
		set
		{
			ThrowIfSystemCreated();
			DataVerification.ThrowIfInvalidString(value, "Tag", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeTooLong, 1024);
			tag = value;
		}
	}

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			ThrowIfSystemCreated();
			DataVerification.ThrowIfInvalidString(value, "Name", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeTooLong, 255);
			if (string.Compare(name, value, StringComparison.CurrentCultureIgnoreCase) != 0 && parent.Exists(value))
			{
				ULS.SendTraceTag(1684812910u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Content Source {0} already exists.", value);
				throw new ArgumentException("Name", string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectAlreadyExistsExceptionMessage), new object[1] { value }));
			}
			name = value;
		}
	}

	public Schedule FullCrawlSchedule
	{
		get
		{
			return fullSchedule;
		}
		set
		{
			fullSchedule = value;
		}
	}

	public Schedule IncrementalCrawlSchedule
	{
		get
		{
			return incSchedule;
		}
		set
		{
			incSchedule = value;
		}
	}

	public CrawlStatus CrawlStatus
	{
		get
		{
			RefreshIfNeeded();
			return crawlStatus;
		}
	}

	public ContinuousCrawlStatus ContinuousCrawlStatus
	{
		get
		{
			RefreshIfNeeded();
			return continuousCrawlStatus;
		}
	}

	public DateTime CrawlStarted
	{
		get
		{
			RefreshIfNeeded();
			return crawlStarted;
		}
	}

	public DateTime CrawlCompleted
	{
		get
		{
			RefreshIfNeeded();
			return crawlCompleted;
		}
	}

	public CrawlPriority CrawlPriority
	{
		get
		{
			return (CrawlPriority)crawlPriority;
		}
		set
		{
			crawlPriority = (int)value;
		}
	}

	public HttpVersion HttpProtocol
	{
		get
		{
			return httpProtocol;
		}
		set
		{
			httpProtocol = value;
		}
	}

	public RefreshCrawls RefreshCrawls
	{
		get
		{
			return (RefreshCrawls)refreshCrawls;
		}
		set
		{
			refreshCrawls = (int)value;
		}
	}

	public abstract ContentSourceType Type { get; }

	private void RefreshIfNeeded()
	{
		if ((DateTime.Now - lastRefresh).CompareTo(GauranteedFreshInterval) > 0)
		{
			ContentSourceDynamicPropsInternal dynamicProps = Parent.Parent.SearchApplication.SearchApi.RefreshContentSource(Id);
			SetDynamicProps(dynamicProps);
			lastRefresh = DateTime.Now;
		}
	}

	private void SetDynamicProps(ContentSourceDynamicPropsInternal csi)
	{
		crawlStatus = (CrawlStatus)csi.crawlStatus;
		continuousCrawlStatus = (ContinuousCrawlStatus)csi.continuousCrawlStatus;
		crawlStarted = csi.crawlStarted;
		crawlCompleted = csi.crawlCompleted;
		deleteCount = csi.deleteCount;
		errorCount = csi.errorCount;
		levelHighErrorCount = csi.levelHighErrorCount;
		levelImportantRecurringErrorCount = csi.levelImportantRecurringErrorCount;
		levelHighRecurringErrorCount = csi.levelHighRecurringErrorCount;
		successCount = csi.successCount;
		warningCount = csi.warningCount;
		levelHighTotalCount = csi.levelHighTotalCount;
		levelImportantTotalCount = csi.levelImportantTotalCount;
	}

	protected ContentSource()
	{
	}

	protected internal ContentSource(ContentSourceCollection parent, string name)
	{
		id = 0;
		systemCreated = false;
		tag = "";
		startSeeds = new StartAddressCollection(this);
		fullSchedule = null;
		incSchedule = null;
		crawlStatus = CrawlStatus.Idle;
		continuousCrawlStatus = ContinuousCrawlStatus.Idle;
		crawlStarted = DateTime.MaxValue;
		crawlCompleted = DateTime.MaxValue;
		this.parent = parent;
		Name = name;
		crawlPriority = 1;
		refreshCrawls = 1;
	}

	internal void RestoreState(ContentSourceInternal settings)
	{
		id = settings.id;
		systemCreated = settings.systemCreated;
		tag = settings.metadata;
		name = settings.name;
		startSeeds.RestoreState(settings.startAddresses);
		fullSchedule = Schedule.GetSchedule(Parent.Parent.SearchApplication, settings.fullCrawlTrigger, settings.fullScheduleDescription, settings.nextFullCrawlStart);
		incSchedule = Schedule.GetSchedule(Parent.Parent.SearchApplication, settings.incCrawlTrigger, settings.incScheduleDescription, settings.nextIncCrawlStart);
		crawlStatus = (CrawlStatus)settings.dynamic.crawlStatus;
		continuousCrawlStatus = (ContinuousCrawlStatus)settings.dynamic.continuousCrawlStatus;
		crawlStarted = settings.dynamic.crawlStarted;
		crawlCompleted = settings.dynamic.crawlCompleted;
		deleteCount = settings.dynamic.deleteCount;
		errorCount = settings.dynamic.errorCount;
		levelHighErrorCount = settings.dynamic.levelHighErrorCount;
		levelImportantRecurringErrorCount = settings.dynamic.levelImportantRecurringErrorCount;
		levelHighRecurringErrorCount = settings.dynamic.levelHighRecurringErrorCount;
		successCount = settings.dynamic.successCount;
		warningCount = settings.dynamic.warningCount;
		levelHighTotalCount = settings.dynamic.levelHighTotalCount;
		levelImportantTotalCount = settings.dynamic.levelImportantTotalCount;
		lastRefresh = DateTime.Now;
		crawlPriority = settings.crawlPriority;
		refreshCrawls = settings.refreshCrawls;
		httpProtocol = (HttpVersion)settings.httpProtocol;
	}

	internal void SetId(int csid)
	{
		id = csid;
	}

	internal void ThrowIfSystemCreated()
	{
		if (systemCreated)
		{
			ULS.SendTraceTag(1684812909u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Tried to modify a system created content source {0}.", Id);
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.ModifyReadOnlyContentSource));
		}
	}

	public void StartFullCrawl()
	{
		ContentSourceDynamicPropsInternal dynamicProps = Parent.Parent.SearchApplication.SearchApi.StartCrawl(Id, 0);
		SetDynamicProps(dynamicProps);
	}

	public virtual void SetProperty(string propertyName, object value)
	{
		ContentSourceDynamicPropsInternal dynamicProps = Parent.Parent.SearchApplication.SearchApi.SetProperty(Id, propertyName, value);
		SetDynamicProps(dynamicProps);
	}

	public object GetProperty(string propertyName)
	{
		return Parent.Parent.SearchApplication.SearchApi.GetProperty(Id, propertyName);
	}

	public void StartIncrementalCrawl()
	{
		ContentSourceDynamicPropsInternal dynamicProps = Parent.Parent.SearchApplication.SearchApi.StartCrawl(Id, 1);
		SetDynamicProps(dynamicProps);
	}

	public void StopCrawl()
	{
		ContentSourceDynamicPropsInternal dynamicProps = Parent.Parent.SearchApplication.SearchApi.StopCrawl(Id);
		SetDynamicProps(dynamicProps);
	}

	public void PauseCrawl()
	{
		ContentSourceDynamicPropsInternal dynamicProps = Parent.Parent.SearchApplication.SearchApi.PauseCrawl(Id);
		SetDynamicProps(dynamicProps);
	}

	public void ResumeCrawl()
	{
		ContentSourceDynamicPropsInternal dynamicProps = Parent.Parent.SearchApplication.SearchApi.ResumeCrawl(Id);
		SetDynamicProps(dynamicProps);
	}

	public void Delete()
	{
		ThrowIfSystemCreated();
		if (ContinuousCrawlStatus != ContinuousCrawlStatus.Idle && CrawlStatus != CrawlStatus.Idle)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.ModifyCrawlingContentSource));
		}
		Parent.Remove(this);
	}

	public virtual void Update()
	{
	}

	public void UpdatePartitionNameOfStartAddresses()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		IContentSource iContentSourceById = Parent.Parent.SearchApplication.SearchApi.GetIContentSourceById(Id);
		foreach (IStartAddress startAddress in iContentSourceById.StartAddresses)
		{
			IStartAddress partitionNameOfStartAddress = startAddress;
			Parent.Parent.SearchApplication.SearchApi.SetPartitionNameOfStartAddress(partitionNameOfStartAddress);
		}
	}
}
