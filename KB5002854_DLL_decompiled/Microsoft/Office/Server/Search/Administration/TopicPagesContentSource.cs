using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class TopicPagesContentSource : HierarchicalContentSource
{
	internal const string TopicPagesConnectorSuffix = " - Topic Pages";

	private static string topicPagesProtocolScheme = "topicpages";

	private static string[] topicPagesProtocols = new string[3] { "http", "https", topicPagesProtocolScheme };

	public override ContentSourceType Type => ContentSourceType.Exchange;

	internal static string GetAssociatedContentSourceName(string wssContentSourceName)
	{
		return wssContentSourceName + " - Topic Pages";
	}

	internal static ContentSource GetAssociatedContentSource(ContentSourceCollection contentSources, string wssContentSourceName)
	{
		ContentSource result = null;
		string associatedContentSourceName = GetAssociatedContentSourceName(wssContentSourceName);
		try
		{
			result = contentSources[associatedContentSourceName];
		}
		catch (KeyNotFoundException)
		{
			ULS.SendTraceTag(795524u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Unable to find content source - '{0}'", associatedContentSourceName);
		}
		return result;
	}

	internal TopicPagesContentSource(ContentSourceCollection parent, string name)
		: base(parent, name)
	{
		base.AllowedProtocols = topicPagesProtocols;
		base.FollowDirectories = true;
	}

	internal TopicPagesContentSource(ContentSourceCollection parent, ContentSourceInternal settings)
		: base(parent, settings.name)
	{
		RestoreState(settings);
		base.AllowedProtocols = topicPagesProtocols;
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

	public static string ConstructTopicPagesStartAddress(string startAddress)
	{
		string text = startAddress;
		Uri uri = new Uri(text);
		if (!uri.Scheme.Equals(topicPagesProtocolScheme, StringComparison.Ordinal))
		{
			string text2 = uri.Scheme.ToLower();
			if (!ContainsString(topicPagesProtocols, text2))
			{
				ULS.SendTraceTag(795525u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ConstructTopicPagesStartAddress : Invalid scheme '{0}' for startAddres '{1}'", text2, startAddress);
				throw new ArgumentOutOfRangeException();
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("s_p");
			stringBuilder.Append("=");
			stringBuilder.Append(text2);
			UriBuilder uriBuilder = new UriBuilder(uri);
			uriBuilder.Scheme = topicPagesProtocolScheme;
			uriBuilder.Query = stringBuilder.ToString();
			text = uriBuilder.Uri.ToString();
		}
		return text;
	}

	private static bool ContainsString(string[] strArray, string str)
	{
		bool result = false;
		if ((strArray != null) & !string.IsNullOrEmpty(str))
		{
			for (int i = 0; i < strArray.Length; i++)
			{
				if (str.Equals(strArray[i], StringComparison.Ordinal))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	internal static string GetOriginalTopicPagesStartAddress(Uri startAddress)
	{
		if (!topicPagesProtocolScheme.Equals(startAddress.Scheme, StringComparison.OrdinalIgnoreCase))
		{
			return startAddress.OriginalString;
		}
		string result = startAddress.ToString();
		UriBuilder uriBuilder = new UriBuilder(startAddress);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
		string text = nameValueCollection["s_p"];
		if (!string.IsNullOrEmpty(text))
		{
			if (!ContainsString(topicPagesProtocols, text))
			{
				ULS.SendTraceTag(795526u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetOriginalTopicPagesStartAddress : Invalid scheme '{0}' for startAddres '{1}'", text, startAddress.ToString());
				throw new ArgumentOutOfRangeException();
			}
			uriBuilder.Scheme = text;
			uriBuilder.Query = string.Empty;
			result = uriBuilder.ToString();
		}
		return result;
	}
}
