using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000060 RID: 96
	internal class PublicExternalContentSummary : SPSimpleUsageEvent
	{
		// Token: 0x06000395 RID: 917 RVA: 0x000782AF File Offset: 0x000764AF
		public PublicExternalContentSummary(int pTotalLinkCount, int pAddedLinkCount, int pIgnoredLinkCount, double pMaxLinkWeight, double pAverageLinkWeight)
		{
			this.TotalLinkCount = pTotalLinkCount;
			this.AddedLinkCount = pAddedLinkCount;
			this.IgnoredLinkCount = pIgnoredLinkCount;
			this.MaxLinkWeight = pMaxLinkWeight;
			this.AverageLinkWeight = pAverageLinkWeight;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x000782DC File Offset: 0x000764DC
		internal PublicExternalContentSummary()
		{
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000397 RID: 919 RVA: 0x000782E4 File Offset: 0x000764E4
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "TotalLinkCount", this.TotalLinkCount },
					{ "AddedLinkCount", this.AddedLinkCount },
					{ "IgnoredLinkCount", this.IgnoredLinkCount },
					{ "MaxLinkWeight", this.MaxLinkWeight },
					{ "AverageLinkWeight", this.AverageLinkWeight }
				};
			}
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00078366 File Offset: 0x00076566
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("PublicExternalContentSummary", this.PropertyDictionary);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00078378 File Offset: 0x00076578
		public static void WriteLog(int pTotalLinkCount, int pAddedLinkCount, int pIgnoredLinkCount, double pMaxLinkWeight, double pAverageLinkWeight)
		{
			SPSimpleUsageEventLog.WriteLog("PublicExternalContentSummary", new Dictionary<string, object>
			{
				{ "TotalLinkCount", pTotalLinkCount },
				{ "AddedLinkCount", pAddedLinkCount },
				{ "IgnoredLinkCount", pIgnoredLinkCount },
				{ "MaxLinkWeight", pMaxLinkWeight },
				{ "AverageLinkWeight", pAverageLinkWeight }
			});
		}

		// Token: 0x040001DA RID: 474
		internal int TotalLinkCount;

		// Token: 0x040001DB RID: 475
		internal int AddedLinkCount;

		// Token: 0x040001DC RID: 476
		internal int IgnoredLinkCount;

		// Token: 0x040001DD RID: 477
		internal double MaxLinkWeight;

		// Token: 0x040001DE RID: 478
		internal double AverageLinkWeight;
	}
}
