using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CustomConnectorContentSource : ContentSource
{
	public override ContentSourceType Type => ContentSourceType.CustomRepository;

	internal CustomConnectorContentSource(ContentSourceCollection parent, string name)
		: base(parent, name)
	{
	}

	internal CustomConnectorContentSource(ContentSourceCollection parent, ContentSourceInternal settings)
		: base(parent, settings.name)
	{
		RestoreState(settings);
	}

	internal new void RestoreState(ContentSourceInternal settings)
	{
		base.RestoreState(settings);
	}

	public static IDictionary<string, string> GetRegisteredConnectorsInfo(SearchServiceApplication searchApp)
	{
		IDictionary<string, string> dictionary = new Dictionary<string, string>();
		string stringProperty = SearchAdminUtils.GetStringProperty(searchApp, "ConnectorFramework_RegisteredProtocols");
		if (string.IsNullOrEmpty(stringProperty))
		{
			return dictionary;
		}
		string[] array = stringProperty.Split(';');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string stringProperty2 = SearchAdminUtils.GetStringProperty(searchApp, "ConnectorFramework_ProtocolDisplayName_" + text.Trim());
			if (!string.IsNullOrEmpty(stringProperty2))
			{
				dictionary.Add(text.Trim().ToLower(), stringProperty2.Trim());
			}
		}
		return dictionary;
	}

	public static string GetConnectorModelFilePath(SearchServiceApplication searchApp, string protocolName)
	{
		return SearchAdminUtils.GetStringProperty(searchApp, "ConnectorFramework_ProtocolModelFilePath_" + protocolName.Trim());
	}

	public override void Update()
	{
		base.Parent.Parent.SearchApplication.SearchApi.EditContentSource(base.Id, base.Name, base.Tag, 0, int.MaxValue, followDirectories: true, base.StartAddresses.GetStartSeeds(), (base.FullCrawlSchedule == null) ? null : base.FullCrawlSchedule.GetTriggerBytes(), (base.IncrementalCrawlSchedule == null) ? null : base.IncrementalCrawlSchedule.GetTriggerBytes(), (int)base.CrawlPriority, (uint)base.HttpProtocol);
	}
}
