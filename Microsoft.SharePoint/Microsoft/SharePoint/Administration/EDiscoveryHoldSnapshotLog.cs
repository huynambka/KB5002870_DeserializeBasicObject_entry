using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000095 RID: 149
	internal class EDiscoveryHoldSnapshotLog : SPSimpleUsageEvent
	{
		// Token: 0x0600049E RID: 1182 RVA: 0x0007EC80 File Offset: 0x0007CE80
		public EDiscoveryHoldSnapshotLog(Guid pSiteSubscriptionId, Guid pEDiscoverySiteId, Guid pCaseId, int pContainerType, Guid pHoldId, int pSourceType, int pSourceId, Guid pSiteId, Guid pWebId, string pExchangeDN, int pHoldStatus, string pEmail, Guid pExchangeGuid)
		{
			this.SiteSubscriptionId = pSiteSubscriptionId;
			this.EDiscoverySiteId = pEDiscoverySiteId;
			this.CaseId = pCaseId;
			this.ContainerType = pContainerType;
			this.HoldId = pHoldId;
			this.SourceType = pSourceType;
			this.SourceId = pSourceId;
			this.SiteId = pSiteId;
			this.WebId = pWebId;
			this.ExchangeDN = pExchangeDN;
			this.HoldStatus = pHoldStatus;
			this.Email = pEmail;
			this.ExchangeGuid = pExchangeGuid;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0007ECF8 File Offset: 0x0007CEF8
		internal EDiscoveryHoldSnapshotLog()
		{
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x0007ED00 File Offset: 0x0007CF00
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SiteSubscriptionId", this.SiteSubscriptionId },
					{ "EDiscoverySiteId", this.EDiscoverySiteId },
					{ "CaseId", this.CaseId },
					{ "ContainerType", this.ContainerType },
					{ "HoldId", this.HoldId },
					{ "SourceType", this.SourceType },
					{ "SourceId", this.SourceId },
					{ "SiteId", this.SiteId },
					{ "WebId", this.WebId },
					{ "ExchangeDN", this.ExchangeDN },
					{ "HoldStatus", this.HoldStatus },
					{ "Email", this.Email },
					{ "ExchangeGuid", this.ExchangeGuid }
				};
			}
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0007EE28 File Offset: 0x0007D028
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("EDiscoveryHoldSnapshotLog", this.PropertyDictionary);
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0007EE3C File Offset: 0x0007D03C
		public static void WriteLog(Guid pSiteSubscriptionId, Guid pEDiscoverySiteId, Guid pCaseId, int pContainerType, Guid pHoldId, int pSourceType, int pSourceId, Guid pSiteId, Guid pWebId, string pExchangeDN, int pHoldStatus, string pEmail, Guid pExchangeGuid)
		{
			SPSimpleUsageEventLog.WriteLog("EDiscoveryHoldSnapshotLog", new Dictionary<string, object>
			{
				{ "SiteSubscriptionId", pSiteSubscriptionId },
				{ "EDiscoverySiteId", pEDiscoverySiteId },
				{ "CaseId", pCaseId },
				{ "ContainerType", pContainerType },
				{ "HoldId", pHoldId },
				{ "SourceType", pSourceType },
				{ "SourceId", pSourceId },
				{ "SiteId", pSiteId },
				{ "WebId", pWebId },
				{ "ExchangeDN", pExchangeDN },
				{ "HoldStatus", pHoldStatus },
				{ "Email", pEmail },
				{ "ExchangeGuid", pExchangeGuid }
			});
		}

		// Token: 0x040003DB RID: 987
		internal Guid SiteSubscriptionId;

		// Token: 0x040003DC RID: 988
		internal Guid EDiscoverySiteId;

		// Token: 0x040003DD RID: 989
		internal Guid CaseId;

		// Token: 0x040003DE RID: 990
		internal int ContainerType;

		// Token: 0x040003DF RID: 991
		internal Guid HoldId;

		// Token: 0x040003E0 RID: 992
		internal int SourceType;

		// Token: 0x040003E1 RID: 993
		internal int SourceId;

		// Token: 0x040003E2 RID: 994
		internal Guid SiteId;

		// Token: 0x040003E3 RID: 995
		internal Guid WebId;

		// Token: 0x040003E4 RID: 996
		internal string ExchangeDN;

		// Token: 0x040003E5 RID: 997
		internal int HoldStatus;

		// Token: 0x040003E6 RID: 998
		internal string Email;

		// Token: 0x040003E7 RID: 999
		internal Guid ExchangeGuid;
	}
}
