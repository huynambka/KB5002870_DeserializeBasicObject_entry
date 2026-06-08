using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "SiteUrl", ServerTypeId = "D7DA1187-8020-42EC-97F4-823AC965AC75")]
[DataContract]
[SubsetCallableType]
public class SPSiteUrl
{
	[DataMember]
	public Uri Url { get; set; }

	[DataMember]
	public SPUrlZone Zone { get; set; }

	[DataMember]
	internal string AppSiteDomainId { get; set; }

	public SPSiteUrl()
	{
		Zone = SPUrlZone.Default;
		AppSiteDomainId = null;
	}

	internal static SPUrlZone GetZoneFromByte(byte zone)
	{
		return zone switch
		{
			1 => SPUrlZone.Intranet, 
			2 => SPUrlZone.Internet, 
			3 => SPUrlZone.Custom, 
			4 => SPUrlZone.Extranet, 
			_ => SPUrlZone.Default, 
		};
	}

	internal static string AppSiteDomainIdsToCsv(string primaryAppSiteDomainId, List<SPSiteUrl> siteUrls)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(primaryAppSiteDomainId))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}", new object[1] { primaryAppSiteDomainId });
		}
		if (siteUrls != null && siteUrls.Count != 0)
		{
			foreach (SPSiteUrl siteUrl in siteUrls)
			{
				if (!string.IsNullOrEmpty(siteUrl.AppSiteDomainId))
				{
					if (stringBuilder.Length == 0)
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}", new object[1] { primaryAppSiteDomainId });
					}
					else
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ",{0}", new object[1] { siteUrl.AppSiteDomainId });
					}
				}
			}
		}
		return stringBuilder.ToString();
	}

	internal bool EqualsTo(object obj)
	{
		if (!(obj is SPSiteUrl sPSiteUrl))
		{
			return false;
		}
		if (Url.Equals(sPSiteUrl.Url) && Zone == sPSiteUrl.Zone)
		{
			return 0 == string.Compare(AppSiteDomainId, sPSiteUrl.AppSiteDomainId, StringComparison.InvariantCultureIgnoreCase);
		}
		return false;
	}
}
