using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200298D RID: 10637
	internal sealed class LockAcquired : SqlDenaliExtendedEvent
	{
		// Token: 0x17007E1D RID: 32285
		// (get) Token: 0x0601979A RID: 104346 RVA: 0x009375D7 File Offset: 0x009357D7
		// (set) Token: 0x0601979B RID: 104347 RVA: 0x009375DF File Offset: 0x009357DF
		public SqlserverLockResourceType ResourceType { get; set; }

		// Token: 0x17007E1E RID: 32286
		// (get) Token: 0x0601979C RID: 104348 RVA: 0x009375E8 File Offset: 0x009357E8
		// (set) Token: 0x0601979D RID: 104349 RVA: 0x009375F0 File Offset: 0x009357F0
		public SqlserverLockMode Mode { get; set; }

		// Token: 0x17007E1F RID: 32287
		// (get) Token: 0x0601979E RID: 104350 RVA: 0x009375F9 File Offset: 0x009357F9
		// (set) Token: 0x0601979F RID: 104351 RVA: 0x00937601 File Offset: 0x00935801
		public SqlserverLockOwnerType OwnerType { get; set; }

		// Token: 0x17007E20 RID: 32288
		// (get) Token: 0x060197A0 RID: 104352 RVA: 0x0093760A File Offset: 0x0093580A
		// (set) Token: 0x060197A1 RID: 104353 RVA: 0x00937612 File Offset: 0x00935812
		public long TransactionId { get; set; }

		// Token: 0x17007E21 RID: 32289
		// (get) Token: 0x060197A2 RID: 104354 RVA: 0x0093761B File Offset: 0x0093581B
		// (set) Token: 0x060197A3 RID: 104355 RVA: 0x00937623 File Offset: 0x00935823
		public uint DatabaseId { get; set; }

		// Token: 0x17007E22 RID: 32290
		// (get) Token: 0x060197A4 RID: 104356 RVA: 0x0093762C File Offset: 0x0093582C
		// (set) Token: 0x060197A5 RID: 104357 RVA: 0x00937634 File Offset: 0x00935834
		public string LockspaceWorkspaceId { get; set; }

		// Token: 0x17007E23 RID: 32291
		// (get) Token: 0x060197A6 RID: 104358 RVA: 0x0093763D File Offset: 0x0093583D
		// (set) Token: 0x060197A7 RID: 104359 RVA: 0x00937645 File Offset: 0x00935845
		public uint LockspaceSubId { get; set; }

		// Token: 0x17007E24 RID: 32292
		// (get) Token: 0x060197A8 RID: 104360 RVA: 0x0093764E File Offset: 0x0093584E
		// (set) Token: 0x060197A9 RID: 104361 RVA: 0x00937656 File Offset: 0x00935856
		public uint LockspaceNestId { get; set; }

		// Token: 0x17007E25 RID: 32293
		// (get) Token: 0x060197AA RID: 104362 RVA: 0x0093765F File Offset: 0x0093585F
		// (set) Token: 0x060197AB RID: 104363 RVA: 0x00937667 File Offset: 0x00935867
		public uint Resource0 { get; set; }

		// Token: 0x17007E26 RID: 32294
		// (get) Token: 0x060197AC RID: 104364 RVA: 0x00937670 File Offset: 0x00935870
		// (set) Token: 0x060197AD RID: 104365 RVA: 0x00937678 File Offset: 0x00935878
		public uint Resource1 { get; set; }

		// Token: 0x17007E27 RID: 32295
		// (get) Token: 0x060197AE RID: 104366 RVA: 0x00937681 File Offset: 0x00935881
		// (set) Token: 0x060197AF RID: 104367 RVA: 0x00937689 File Offset: 0x00935889
		public uint Resource2 { get; set; }

		// Token: 0x17007E28 RID: 32296
		// (get) Token: 0x060197B0 RID: 104368 RVA: 0x00937692 File Offset: 0x00935892
		// (set) Token: 0x060197B1 RID: 104369 RVA: 0x0093769A File Offset: 0x0093589A
		public int ObjectId { get; set; }

		// Token: 0x17007E29 RID: 32297
		// (get) Token: 0x060197B2 RID: 104370 RVA: 0x009376A3 File Offset: 0x009358A3
		// (set) Token: 0x060197B3 RID: 104371 RVA: 0x009376AB File Offset: 0x009358AB
		public ulong AssociatedObjectId { get; set; }

		// Token: 0x17007E2A RID: 32298
		// (get) Token: 0x060197B4 RID: 104372 RVA: 0x009376B4 File Offset: 0x009358B4
		// (set) Token: 0x060197B5 RID: 104373 RVA: 0x009376BC File Offset: 0x009358BC
		public ulong Duration { get; set; }

		// Token: 0x17007E2B RID: 32299
		// (get) Token: 0x060197B6 RID: 104374 RVA: 0x009376C5 File Offset: 0x009358C5
		// (set) Token: 0x060197B7 RID: 104375 RVA: 0x009376CD File Offset: 0x009358CD
		public string ResourceDescription { get; set; }

		// Token: 0x17007E2C RID: 32300
		// (get) Token: 0x060197B8 RID: 104376 RVA: 0x009376D6 File Offset: 0x009358D6
		// (set) Token: 0x060197B9 RID: 104377 RVA: 0x009376DE File Offset: 0x009358DE
		public string DatabaseName { get; set; }

		// Token: 0x17007E2D RID: 32301
		// (get) Token: 0x060197BA RID: 104378 RVA: 0x009376E7 File Offset: 0x009358E7
		public override string EventName
		{
			get
			{
				return "sqlserver.lock_acquired";
			}
		}

		// Token: 0x060197BB RID: 104379 RVA: 0x009376F0 File Offset: 0x009358F0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ResourceType = (SqlserverLockResourceType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Mode = (SqlserverLockMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.OwnerType = (SqlserverLockOwnerType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TransactionId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.LockspaceWorkspaceId = value;
				return;
			case 6:
				this.LockspaceSubId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.LockspaceNestId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.Resource0 = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.Resource1 = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.Resource2 = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.AssociatedObjectId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.ResourceDescription = value;
				return;
			case 15:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
