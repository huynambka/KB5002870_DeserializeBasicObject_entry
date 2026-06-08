using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014B4 RID: 5300
	[DataContract]
	[SubsetCallableType]
	[ClientCallableType(Name = "SiteUrl", ServerTypeId = "D7DA1187-8020-42EC-97F4-823AC965AC75")]
	public class SPSiteUrl
	{
		// Token: 0x170041AC RID: 16812
		// (get) Token: 0x0600D6CB RID: 54987 RVA: 0x0054E3EC File Offset: 0x0054C5EC
		// (set) Token: 0x0600D6CC RID: 54988 RVA: 0x0054E3F4 File Offset: 0x0054C5F4
		[DataMember]
		public Uri Url { get; set; }

		// Token: 0x170041AD RID: 16813
		// (get) Token: 0x0600D6CD RID: 54989 RVA: 0x0054E3FD File Offset: 0x0054C5FD
		// (set) Token: 0x0600D6CE RID: 54990 RVA: 0x0054E405 File Offset: 0x0054C605
		[DataMember]
		public SPUrlZone Zone { get; set; }

		// Token: 0x170041AE RID: 16814
		// (get) Token: 0x0600D6CF RID: 54991 RVA: 0x0054E40E File Offset: 0x0054C60E
		// (set) Token: 0x0600D6D0 RID: 54992 RVA: 0x0054E416 File Offset: 0x0054C616
		[DataMember]
		internal string AppSiteDomainId { get; set; }

		// Token: 0x0600D6D1 RID: 54993 RVA: 0x0054E41F File Offset: 0x0054C61F
		public SPSiteUrl()
		{
			this.Zone = SPUrlZone.Default;
			this.AppSiteDomainId = null;
		}

		// Token: 0x0600D6D2 RID: 54994 RVA: 0x0054E438 File Offset: 0x0054C638
		internal static SPUrlZone GetZoneFromByte(byte zone)
		{
			switch (zone)
			{
			case 1:
				return SPUrlZone.Intranet;
			case 2:
				return SPUrlZone.Internet;
			case 3:
				return SPUrlZone.Custom;
			case 4:
				return SPUrlZone.Extranet;
			default:
				return SPUrlZone.Default;
			}
		}

		// Token: 0x0600D6D3 RID: 54995 RVA: 0x0054E46C File Offset: 0x0054C66C
		internal static string AppSiteDomainIdsToCsv(string primaryAppSiteDomainId, List<SPSiteUrl> siteUrls)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(primaryAppSiteDomainId))
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}", new object[] { primaryAppSiteDomainId });
			}
			if (siteUrls != null && siteUrls.Count != 0)
			{
				foreach (SPSiteUrl spsiteUrl in siteUrls)
				{
					if (!string.IsNullOrEmpty(spsiteUrl.AppSiteDomainId))
					{
						if (stringBuilder.Length == 0)
						{
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}", new object[] { primaryAppSiteDomainId });
						}
						else
						{
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ",{0}", new object[] { spsiteUrl.AppSiteDomainId });
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600D6D4 RID: 54996 RVA: 0x0054E554 File Offset: 0x0054C754
		internal bool EqualsTo(object obj)
		{
			SPSiteUrl spsiteUrl = obj as SPSiteUrl;
			return spsiteUrl != null && (this.Url.Equals(spsiteUrl.Url) && this.Zone == spsiteUrl.Zone) && 0 == string.Compare(this.AppSiteDomainId, spsiteUrl.AppSiteDomainId, StringComparison.InvariantCultureIgnoreCase);
		}
	}
}
