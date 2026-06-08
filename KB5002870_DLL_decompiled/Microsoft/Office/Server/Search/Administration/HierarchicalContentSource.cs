using System.Security.Permissions;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class HierarchicalContentSource : ContentSource
{
	private bool followDirs;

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

	internal HierarchicalContentSource(ContentSourceCollection parent, string name)
		: base(parent, name)
	{
		followDirs = true;
	}

	internal HierarchicalContentSource(ContentSourceCollection parent, ContentSourceInternal settings)
		: base(parent, settings.name)
	{
		RestoreState(settings);
	}

	internal new void RestoreState(ContentSourceInternal settings)
	{
		base.RestoreState(settings);
		followDirs = ((settings.pageDepth != 0) ? true : false);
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
		base.Parent.Parent.SearchApplication.SearchApi.EditContentSource(base.Id, base.Name, base.Tag, 0, FollowDirectories ? int.MaxValue : 0, followDirectories: true, base.StartAddresses.GetStartSeeds(), (base.FullCrawlSchedule == null) ? null : base.FullCrawlSchedule.GetTriggerBytes(), (base.IncrementalCrawlSchedule == null) ? null : base.IncrementalCrawlSchedule.GetTriggerBytes(), (int)base.CrawlPriority, (uint)base.HttpProtocol);
	}
}
