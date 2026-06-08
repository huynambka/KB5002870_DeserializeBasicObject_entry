using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.MicroService;

internal static class ShortUrlServiceManager
{
	internal const string BaseDomain = "sharept.ms";

	internal const string AmericasPrefix = "";

	internal const string ApacPrefix = "";

	internal const string EmeaPrefix = "";

	private static readonly Dictionary<string, string> FriendlyRegionToDomainMapping;

	private static readonly Dictionary<string, string> RegionToDomainMapping;

	internal static string ShortUrlServiceHostUrl
	{
		get
		{
			List<string> microservicesRegions = MicroServiceUtilities.getMicroservicesRegions();
			return GetShortUrlServiceHostUrlFromRegions(microservicesRegions);
		}
	}

	static ShortUrlServiceManager()
	{
		FriendlyRegionToDomainMapping = new Dictionary<string, string>
		{
			{ "East US", "sharept.ms" },
			{ "East US 2", "sharept.ms" },
			{ "Central US", "sharept.ms" },
			{ "North Central US", "sharept.ms" },
			{ "South Central US", "sharept.ms" },
			{ "Canada East", "sharept.ms" },
			{ "Canada Central", "sharept.ms" },
			{ "Brazil South", "sharept.ms" },
			{ "Australia East", "sharept.ms" },
			{ "Australia Southeast", "sharept.ms" },
			{ "North Europe", "sharept.ms" },
			{ "West Europe", "sharept.ms" },
			{ "Southeast Asia", "sharept.ms" },
			{ "East Asia", "sharept.ms" },
			{ "West India", "sharept.ms" },
			{ "South India", "sharept.ms" },
			{ "Japan East", "sharept.ms" },
			{ "Japan West", "sharept.ms" },
			{ "Korea Central", "sharept.ms" },
			{ "Korea South", "sharept.ms" }
		};
		RegionToDomainMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, string> item in FriendlyRegionToDomainMapping)
		{
			RegionToDomainMapping.Add(item.Key.Replace(" ", ""), item.Value);
		}
	}

	internal static string GetShortUrlServiceHostUrlFromRegions(List<string> regions)
	{
		if (regions == null || regions.Count == 0)
		{
			ULS.SendTraceTag(20833121u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Can't get list of microservice region locations to determine sharing URL base domain.");
			return null;
		}
		string text = null;
		foreach (string region in regions)
		{
			if (RegionToDomainMapping.TryGetValue(region, out var value))
			{
				if (text == null)
				{
					text = value;
				}
				else if (!text.Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(20833122u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Microservice regions map to conflicting short-url base domains");
					return null;
				}
			}
			else
			{
				ULS.SendTraceTag(20833123u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Short-url domain mapping could not be found for microservice region: " + region);
			}
		}
		if (text == null)
		{
			return null;
		}
		return new UriBuilder("https", text).ToString();
	}
}
