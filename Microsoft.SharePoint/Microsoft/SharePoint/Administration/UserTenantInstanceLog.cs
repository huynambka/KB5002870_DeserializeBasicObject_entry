using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000AA RID: 170
	internal class UserTenantInstanceLog : SPSimpleUsageEvent
	{
		// Token: 0x06000507 RID: 1287 RVA: 0x000815CC File Offset: 0x0007F7CC
		public UserTenantInstanceLog(Guid pTenantId, Guid pSubscriptionId, Guid pTenantInstanceId, Guid pProvisionedTenantInstanceId, string pLiveId, string pPDL, bool pHasODB, string pProvisionedGeoLocation, Guid pDSGuid)
		{
			this.TenantId = pTenantId;
			this.SubscriptionId = pSubscriptionId;
			this.TenantInstanceId = pTenantInstanceId;
			this.ProvisionedTenantInstanceId = pProvisionedTenantInstanceId;
			this.LiveId = pLiveId;
			this.PDL = pPDL;
			this.HasODB = pHasODB;
			this.ProvisionedGeoLocation = pProvisionedGeoLocation;
			this.DSGuid = pDSGuid;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00081624 File Offset: 0x0007F824
		internal UserTenantInstanceLog()
		{
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x0008162C File Offset: 0x0007F82C
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "TenantId", this.TenantId },
					{ "SubscriptionId", this.SubscriptionId },
					{ "TenantInstanceId", this.TenantInstanceId },
					{ "ProvisionedTenantInstanceId", this.ProvisionedTenantInstanceId },
					{ "LiveId", this.LiveId },
					{ "PDL", this.PDL },
					{ "HasODB", this.HasODB },
					{ "ProvisionedGeoLocation", this.ProvisionedGeoLocation },
					{ "DSGuid", this.DSGuid }
				};
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x000816F7 File Offset: 0x0007F8F7
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("UserTenantInstanceLog", this.PropertyDictionary);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0008170C File Offset: 0x0007F90C
		public static void WriteLog(Guid pTenantId, Guid pSubscriptionId, Guid pTenantInstanceId, Guid pProvisionedTenantInstanceId, string pLiveId, string pPDL, bool pHasODB, string pProvisionedGeoLocation, Guid pDSGuid)
		{
			SPSimpleUsageEventLog.WriteLog("UserTenantInstanceLog", new Dictionary<string, object>
			{
				{ "TenantId", pTenantId },
				{ "SubscriptionId", pSubscriptionId },
				{ "TenantInstanceId", pTenantInstanceId },
				{ "ProvisionedTenantInstanceId", pProvisionedTenantInstanceId },
				{ "LiveId", pLiveId },
				{ "PDL", pPDL },
				{ "HasODB", pHasODB },
				{ "ProvisionedGeoLocation", pProvisionedGeoLocation },
				{ "DSGuid", pDSGuid }
			});
		}

		// Token: 0x0400049C RID: 1180
		internal Guid TenantId;

		// Token: 0x0400049D RID: 1181
		internal Guid SubscriptionId;

		// Token: 0x0400049E RID: 1182
		internal Guid TenantInstanceId;

		// Token: 0x0400049F RID: 1183
		internal Guid ProvisionedTenantInstanceId;

		// Token: 0x040004A0 RID: 1184
		internal string LiveId;

		// Token: 0x040004A1 RID: 1185
		internal string PDL;

		// Token: 0x040004A2 RID: 1186
		internal bool HasODB;

		// Token: 0x040004A3 RID: 1187
		internal string ProvisionedGeoLocation;

		// Token: 0x040004A4 RID: 1188
		internal Guid DSGuid;
	}
}
