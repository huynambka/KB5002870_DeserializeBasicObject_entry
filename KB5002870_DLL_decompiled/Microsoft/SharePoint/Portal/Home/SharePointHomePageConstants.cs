using System;

namespace Microsoft.SharePoint.Portal.Home;

internal static class SharePointHomePageConstants
{
	public const string MicroserviceOverrideParam = "ms";

	public const string MicroserviceFlightsOverrideParam = "msflights";

	public const string MicroserviceSlotOverrideParam = "slot";

	public const string SharePointHomeCacheListName = "SharePointHomeCacheList";

	public const string SharePointHomeCacheFieldValue = "Value";

	public const string SharePointHomeCacheFieldHashCode = "HashCode";

	public const string SharePointHomeCacheFieldVersion = "CacheVersion";

	public static string[] SharePointHomeCacheKeys = new string[9] { "SPHomeWeb:activities", "SPHomeWeb:links/promoted", "SPHomeWeb:orglinks", "SPHomeWeb:sites/feed", "SPHomeWeb:sites/followed", "SPHomeWeb:sites/recent", "SPHomeWeb:sites/suggested", "SPHomeWeb:suggestedactivities", "SPHomeWeb:news" };

	public static Guid SharePointHomeSettingsFeatureId = new Guid("48A2A858-00C6-43BD-B574-32D1B6A790FF");

	public static Guid SharePointHomeCacheFeatureId = new Guid("94280101-DC63-4B83-842A-8707B1AFB62D");
}
