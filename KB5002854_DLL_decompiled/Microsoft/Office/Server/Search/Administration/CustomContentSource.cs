using System.Security.Permissions;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CustomContentSource : ContentSource
{
	private bool followDirs;

	private int maxSiteDepth;

	private int maxPageDepth;

	public bool FollowDirectories
	{
		get
		{
			return followDirs;
		}
		set
		{
			followDirs = value;
		}
	}

	public int MaxSiteEnumerationDepth
	{
		get
		{
			return maxSiteDepth;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "MaxSiteEnumerationDepth", 0, int.MaxValue);
			maxSiteDepth = value;
		}
	}

	public int MaxPageEnumerationDepth
	{
		get
		{
			return maxPageDepth;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "MaxPageEnumerationDepth", 0, int.MaxValue);
			maxPageDepth = value;
		}
	}

	public override ContentSourceType Type => ContentSourceType.Custom;

	internal CustomContentSource(ContentSourceCollection parent, string name)
		: base(parent, name)
	{
		followDirs = true;
		maxSiteDepth = int.MaxValue;
		maxPageDepth = int.MaxValue;
	}

	internal CustomContentSource(ContentSourceCollection parent, ContentSourceInternal settings)
		: base(parent, settings.name)
	{
		RestoreState(settings);
	}

	internal new void RestoreState(ContentSourceInternal settings)
	{
		base.RestoreState(settings);
		followDirs = settings.followDirectories;
		maxSiteDepth = settings.siteDepth;
		maxPageDepth = settings.pageDepth;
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
		base.Parent.Parent.SearchApplication.SearchApi.EditContentSource(base.Id, base.Name, base.Tag, MaxSiteEnumerationDepth, MaxPageEnumerationDepth, FollowDirectories, base.StartAddresses.GetStartSeeds(), (base.FullCrawlSchedule == null) ? null : base.FullCrawlSchedule.GetTriggerBytes(), (base.IncrementalCrawlSchedule == null) ? null : base.IncrementalCrawlSchedule.GetTriggerBytes(), (int)base.CrawlPriority, (uint)base.HttpProtocol);
	}
}
