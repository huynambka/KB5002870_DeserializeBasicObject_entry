using System.Security.Permissions;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class WebContentSource : ContentSource
{
	private int maxSiteDepth;

	private int maxPageDepth;

	private static string[] webProtocols = new string[2] { "http", "https" };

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

	public override ContentSourceType Type => ContentSourceType.Web;

	internal WebContentSource(ContentSourceCollection parent, string name)
		: base(parent, name)
	{
		maxSiteDepth = int.MaxValue;
		maxPageDepth = int.MaxValue;
		base.AllowedProtocols = webProtocols;
	}

	internal WebContentSource(ContentSourceCollection parent, ContentSourceInternal settings)
		: base(parent, settings.name)
	{
		RestoreState(settings);
		base.AllowedProtocols = webProtocols;
	}

	internal new void RestoreState(ContentSourceInternal settings)
	{
		base.RestoreState(settings);
		maxSiteDepth = settings.siteDepth;
		maxPageDepth = settings.pageDepth;
	}

	public override void Update()
	{
		base.Parent.Parent.SearchApplication.SearchApi.EditContentSource(base.Id, base.Name, base.Tag, MaxSiteEnumerationDepth, MaxPageEnumerationDepth, followDirectories: false, base.StartAddresses.GetStartSeeds(), (base.FullCrawlSchedule == null) ? null : base.FullCrawlSchedule.GetTriggerBytes(), (base.IncrementalCrawlSchedule == null) ? null : base.IncrementalCrawlSchedule.GetTriggerBytes(), (int)base.CrawlPriority, (uint)base.HttpProtocol);
	}
}
