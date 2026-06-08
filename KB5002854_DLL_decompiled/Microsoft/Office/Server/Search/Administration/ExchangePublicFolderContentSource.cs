using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Connector;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ExchangePublicFolderContentSource : HierarchicalContentSource
{
	private static string exchange14Scheme = "exchange";

	private static string[] exchangeProtocols = new string[3] { "http", "https", exchange14Scheme };

	public override ContentSourceType Type => ContentSourceType.Exchange;

	internal ExchangePublicFolderContentSource(ContentSourceCollection parent, string name)
		: base(parent, name)
	{
		base.AllowedProtocols = exchangeProtocols;
		base.FollowDirectories = true;
	}

	internal ExchangePublicFolderContentSource(ContentSourceCollection parent, ContentSourceInternal settings)
		: base(parent, settings.name)
	{
		RestoreState(settings);
		base.AllowedProtocols = exchangeProtocols;
	}

	internal new void RestoreState(ContentSourceInternal settings)
	{
		base.RestoreState(settings);
		base.FollowDirectories = settings.pageDepth != 1;
	}

	public override void Update()
	{
		base.Parent.Parent.SearchApplication.SearchApi.EditContentSource(base.Id, base.Name, base.Tag, 0, (!base.FollowDirectories) ? 1 : int.MaxValue, followDirectories: true, base.StartAddresses.GetStartSeeds(), (base.FullCrawlSchedule == null) ? null : base.FullCrawlSchedule.GetTriggerBytes(), (base.IncrementalCrawlSchedule == null) ? null : base.IncrementalCrawlSchedule.GetTriggerBytes(), (int)base.CrawlPriority, (uint)base.HttpProtocol);
	}

	public static string ConstructExchangeStartAddress(string startAddress)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		string text = startAddress;
		Uri uri = new Uri(text);
		string[] segments = uri.Segments;
		bool flag = false;
		string[] array = segments;
		foreach (string text2 in array)
		{
			if (text2.Contains("owa"))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			UriParser val = new UriParser(uri, false);
			val.QueryStringParameters.Add("s_p", val.Scheme);
			val.Scheme = exchange14Scheme;
			text = val.ToUri(true, true).OriginalString;
		}
		return text;
	}

	internal static string GetOriginalExchangeStartAddress(Uri startAddress)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		if (!exchange14Scheme.Equals(startAddress.Scheme, StringComparison.OrdinalIgnoreCase))
		{
			return startAddress.OriginalString;
		}
		UriParser val = new UriParser(startAddress, true);
		string text = val.QueryStringParameters.Get("s_p");
		if (!string.IsNullOrEmpty(text))
		{
			val.Scheme = text;
		}
		else
		{
			ULS.SendTraceTag(1718564460u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "The exchange start address url " + startAddress.OriginalString + " does not have a scheme query string parameter");
		}
		val.QueryStringParameters.Remove("s_p");
		return val.ToUri(false).OriginalString;
	}
}
