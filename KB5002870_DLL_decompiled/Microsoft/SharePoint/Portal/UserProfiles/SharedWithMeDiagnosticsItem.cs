using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Portal.UserProfiles;

internal class SharedWithMeDiagnosticsItem
{
	private SharedWithMeViewListItem swmViewListItem;

	[JsonProperty]
	internal Guid SiteId => GetGuidProperty("SiteId");

	[JsonProperty]
	internal Guid WebId => GetGuidProperty("WebId");

	[JsonProperty]
	internal Guid ListId => GetGuidProperty("ListId");

	[JsonProperty]
	internal Guid UniqueId => GetGuidProperty("UniqueId");

	[JsonProperty]
	internal int CountInSwmSearchItem { get; set; }

	[JsonProperty]
	internal int CountInSwmRsi { get; set; }

	[JsonProperty]
	internal int CountInSwmRemovedItem { get; set; }

	[JsonProperty]
	internal int CountInTrackedItem { get; set; }

	[JsonProperty]
	internal int CountInSwmAPI { get; set; }

	[JsonProperty]
	internal Dictionary<string, string> InvalidGuidDict { get; set; }

	internal SharedWithMeDiagnosticsItem()
	{
	}

	internal SharedWithMeDiagnosticsItem(SharedWithMeViewListItem swmItem, int CountInSwmSearchItem = 0, int CountInSwmRsi = 0, int CountInSwmRemovedItem = 0, int CountInTrackedItem = 0, int CountInSwmAPI = 0)
	{
		swmViewListItem = swmItem;
		this.CountInSwmSearchItem = CountInSwmSearchItem;
		this.CountInSwmRsi = CountInSwmRsi;
		this.CountInSwmRemovedItem = CountInSwmRemovedItem;
		this.CountInTrackedItem = CountInTrackedItem;
		this.CountInSwmAPI = CountInSwmAPI;
		InvalidGuidDict = new Dictionary<string, string>();
	}

	private Guid GetGuidProperty(string propertyName)
	{
		string value = swmViewListItem.GetValue(propertyName);
		if (!Guid.TryParse(value, out var result))
		{
			InvalidGuidDict[propertyName] = value;
		}
		return result;
	}
}
