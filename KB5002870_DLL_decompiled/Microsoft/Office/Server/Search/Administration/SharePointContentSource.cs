using System.Security.Permissions;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SharePointContentSource : ContentSource
{
	private SharePointCrawlBehavior crawlBehavior;

	private bool followDirectories;

	private bool previousValueOfEnableContinuousCrawls;

	private static string[] sharepointProtocols = new string[10] { "http", "https", "sps3", "sps3s", "sps4", "sps4s", "sts4", "sts4s", "topicpages", "topicpagess" };

	public SharePointCrawlBehavior SharePointCrawlBehavior => crawlBehavior;

	public bool EnableContinuousCrawls { get; set; }

	public bool FollowDirectories
	{
		get
		{
			return followDirectories;
		}
		set
		{
			followDirectories = value;
		}
	}

	public override ContentSourceType Type => ContentSourceType.SharePoint;

	internal SharePointContentSource(ContentSourceCollection parent, SharePointCrawlBehavior wssCrawlStyle, string name)
		: base(parent, name)
	{
		crawlBehavior = wssCrawlStyle;
		base.AllowedProtocols = sharepointProtocols;
	}

	internal SharePointContentSource(ContentSourceCollection parent, ContentSourceInternal settings)
		: base(parent, settings.name)
	{
		RestoreState(settings);
		base.AllowedProtocols = sharepointProtocols;
		crawlBehavior = settings.wssCrawlStyle;
		previousValueOfEnableContinuousCrawls = (EnableContinuousCrawls = settings.enableContinuousCrawls);
		followDirectories = settings.followDirectories;
	}

	internal new void RestoreState(ContentSourceInternal settings)
	{
		base.RestoreState(settings);
	}

	public override void SetProperty(string propertyName, object value)
	{
		if (propertyName == "FollowDirectories")
		{
			if (value is bool)
			{
				FollowDirectories = (bool)value;
			}
			else
			{
				if (!(value is int))
				{
					return;
				}
				FollowDirectories = (int)value > 0;
			}
		}
		base.SetProperty(propertyName, value);
	}

	public override void Update()
	{
		SearchObjectAccessChecker.CheckParentFarmRights(base.Parent.Parent.SearchApplication, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		base.Parent.Parent.SearchApplication.SearchApi.EditContentSource(base.Id, base.Name, base.Tag, 0, int.MaxValue, FollowDirectories, base.StartAddresses.GetStartSeeds(), (base.FullCrawlSchedule == null) ? null : base.FullCrawlSchedule.GetTriggerBytes(), (base.IncrementalCrawlSchedule == null) ? null : base.IncrementalCrawlSchedule.GetTriggerBytes(), (int)base.CrawlPriority, (int)base.RefreshCrawls, EnableContinuousCrawls, (uint)base.HttpProtocol);
		if (!previousValueOfEnableContinuousCrawls && EnableContinuousCrawls && base.CrawlStatus == CrawlStatus.Idle)
		{
			StartIncrementalCrawl();
		}
		previousValueOfEnableContinuousCrawls = EnableContinuousCrawls;
	}

	internal static Schedule CreateDefaultIncScheduleForContinuousCrawl(SearchServiceApplication ssa)
	{
		Schedule schedule = new DailySchedule(ssa);
		schedule.RepeatDuration = 1440;
		schedule.RepeatInterval = 240;
		return schedule;
	}
}
