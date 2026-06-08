using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.MicroService
{
	// Token: 0x02001D1C RID: 7452
	internal static class ShortUrlServiceManager
	{
		// Token: 0x060126DC RID: 75484 RVA: 0x007136C0 File Offset: 0x007118C0
		static ShortUrlServiceManager()
		{
			foreach (KeyValuePair<string, string> keyValuePair in ShortUrlServiceManager.FriendlyRegionToDomainMapping)
			{
				ShortUrlServiceManager.RegionToDomainMapping.Add(keyValuePair.Key.Replace(" ", ""), keyValuePair.Value);
			}
		}

		// Token: 0x17005974 RID: 22900
		// (get) Token: 0x060126DD RID: 75485 RVA: 0x00713890 File Offset: 0x00711A90
		internal static string ShortUrlServiceHostUrl
		{
			get
			{
				List<string> microservicesRegions = MicroServiceUtilities.getMicroservicesRegions();
				return ShortUrlServiceManager.GetShortUrlServiceHostUrlFromRegions(microservicesRegions);
			}
		}

		// Token: 0x060126DE RID: 75486 RVA: 0x007138AC File Offset: 0x00711AAC
		internal static string GetShortUrlServiceHostUrlFromRegions(List<string> regions)
		{
			if (regions == null || regions.Count == 0)
			{
				ULS.SendTraceTag(20833121U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Can't get list of microservice region locations to determine sharing URL base domain.");
				return null;
			}
			string text = null;
			foreach (string text2 in regions)
			{
				string text3;
				if (ShortUrlServiceManager.RegionToDomainMapping.TryGetValue(text2, out text3))
				{
					if (text == null)
					{
						text = text3;
					}
					else if (!text.Equals(text3, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(20833122U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Microservice regions map to conflicting short-url base domains");
						return null;
					}
				}
				else
				{
					ULS.SendTraceTag(20833123U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Short-url domain mapping could not be found for microservice region: " + text2);
				}
			}
			if (text == null)
			{
				return null;
			}
			return new UriBuilder("https", text).ToString();
		}

		// Token: 0x0400C286 RID: 49798
		internal const string BaseDomain = "sharept.ms";

		// Token: 0x0400C287 RID: 49799
		internal const string AmericasPrefix = "";

		// Token: 0x0400C288 RID: 49800
		internal const string ApacPrefix = "";

		// Token: 0x0400C289 RID: 49801
		internal const string EmeaPrefix = "";

		// Token: 0x0400C28A RID: 49802
		private static readonly Dictionary<string, string> FriendlyRegionToDomainMapping = new Dictionary<string, string>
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

		// Token: 0x0400C28B RID: 49803
		private static readonly Dictionary<string, string> RegionToDomainMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	}
}
