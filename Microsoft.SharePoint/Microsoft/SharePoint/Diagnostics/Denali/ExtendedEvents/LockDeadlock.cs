using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200298F RID: 10639
	internal sealed class LockDeadlock : SqlDenaliExtendedEvent
	{
		// Token: 0x17007E3F RID: 32319
		// (get) Token: 0x060197E0 RID: 104416 RVA: 0x00937AC7 File Offset: 0x00935CC7
		// (set) Token: 0x060197E1 RID: 104417 RVA: 0x00937ACF File Offset: 0x00935CCF
		public SqlserverLockResourceType ResourceType { get; set; }

		// Token: 0x17007E40 RID: 32320
		// (get) Token: 0x060197E2 RID: 104418 RVA: 0x00937AD8 File Offset: 0x00935CD8
		// (set) Token: 0x060197E3 RID: 104419 RVA: 0x00937AE0 File Offset: 0x00935CE0
		public SqlserverLockMode Mode { get; set; }

		// Token: 0x17007E41 RID: 32321
		// (get) Token: 0x060197E4 RID: 104420 RVA: 0x00937AE9 File Offset: 0x00935CE9
		// (set) Token: 0x060197E5 RID: 104421 RVA: 0x00937AF1 File Offset: 0x00935CF1
		public SqlserverLockOwnerType OwnerType { get; set; }

		// Token: 0x17007E42 RID: 32322
		// (get) Token: 0x060197E6 RID: 104422 RVA: 0x00937AFA File Offset: 0x00935CFA
		// (set) Token: 0x060197E7 RID: 104423 RVA: 0x00937B02 File Offset: 0x00935D02
		public long TransactionId { get; set; }

		// Token: 0x17007E43 RID: 32323
		// (get) Token: 0x060197E8 RID: 104424 RVA: 0x00937B0B File Offset: 0x00935D0B
		// (set) Token: 0x060197E9 RID: 104425 RVA: 0x00937B13 File Offset: 0x00935D13
		public uint DatabaseId { get; set; }

		// Token: 0x17007E44 RID: 32324
		// (get) Token: 0x060197EA RID: 104426 RVA: 0x00937B1C File Offset: 0x00935D1C
		// (set) Token: 0x060197EB RID: 104427 RVA: 0x00937B24 File Offset: 0x00935D24
		public string LockspaceWorkspaceId { get; set; }

		// Token: 0x17007E45 RID: 32325
		// (get) Token: 0x060197EC RID: 104428 RVA: 0x00937B2D File Offset: 0x00935D2D
		// (set) Token: 0x060197ED RID: 104429 RVA: 0x00937B35 File Offset: 0x00935D35
		public uint LockspaceSubId { get; set; }

		// Token: 0x17007E46 RID: 32326
		// (get) Token: 0x060197EE RID: 104430 RVA: 0x00937B3E File Offset: 0x00935D3E
		// (set) Token: 0x060197EF RID: 104431 RVA: 0x00937B46 File Offset: 0x00935D46
		public uint LockspaceNestId { get; set; }

		// Token: 0x17007E47 RID: 32327
		// (get) Token: 0x060197F0 RID: 104432 RVA: 0x00937B4F File Offset: 0x00935D4F
		// (set) Token: 0x060197F1 RID: 104433 RVA: 0x00937B57 File Offset: 0x00935D57
		public uint Resource0 { get; set; }

		// Token: 0x17007E48 RID: 32328
		// (get) Token: 0x060197F2 RID: 104434 RVA: 0x00937B60 File Offset: 0x00935D60
		// (set) Token: 0x060197F3 RID: 104435 RVA: 0x00937B68 File Offset: 0x00935D68
		public uint Resource1 { get; set; }

		// Token: 0x17007E49 RID: 32329
		// (get) Token: 0x060197F4 RID: 104436 RVA: 0x00937B71 File Offset: 0x00935D71
		// (set) Token: 0x060197F5 RID: 104437 RVA: 0x00937B79 File Offset: 0x00935D79
		public uint Resource2 { get; set; }

		// Token: 0x17007E4A RID: 32330
		// (get) Token: 0x060197F6 RID: 104438 RVA: 0x00937B82 File Offset: 0x00935D82
		// (set) Token: 0x060197F7 RID: 104439 RVA: 0x00937B8A File Offset: 0x00935D8A
		public uint DeadlockId { get; set; }

		// Token: 0x17007E4B RID: 32331
		// (get) Token: 0x060197F8 RID: 104440 RVA: 0x00937B93 File Offset: 0x00935D93
		// (set) Token: 0x060197F9 RID: 104441 RVA: 0x00937B9B File Offset: 0x00935D9B
		public int ObjectId { get; set; }

		// Token: 0x17007E4C RID: 32332
		// (get) Token: 0x060197FA RID: 104442 RVA: 0x00937BA4 File Offset: 0x00935DA4
		// (set) Token: 0x060197FB RID: 104443 RVA: 0x00937BAC File Offset: 0x00935DAC
		public ulong AssociatedObjectId { get; set; }

		// Token: 0x17007E4D RID: 32333
		// (get) Token: 0x060197FC RID: 104444 RVA: 0x00937BB5 File Offset: 0x00935DB5
		// (set) Token: 0x060197FD RID: 104445 RVA: 0x00937BBD File Offset: 0x00935DBD
		public ulong Duration { get; set; }

		// Token: 0x17007E4E RID: 32334
		// (get) Token: 0x060197FE RID: 104446 RVA: 0x00937BC6 File Offset: 0x00935DC6
		// (set) Token: 0x060197FF RID: 104447 RVA: 0x00937BCE File Offset: 0x00935DCE
		public string ResourceDescription { get; set; }

		// Token: 0x17007E4F RID: 32335
		// (get) Token: 0x06019800 RID: 104448 RVA: 0x00937BD7 File Offset: 0x00935DD7
		// (set) Token: 0x06019801 RID: 104449 RVA: 0x00937BDF File Offset: 0x00935DDF
		public string DatabaseName { get; set; }

		// Token: 0x17007E50 RID: 32336
		// (get) Token: 0x06019802 RID: 104450 RVA: 0x00937BE8 File Offset: 0x00935DE8
		public override string EventName
		{
			get
			{
				return "sqlserver.lock_deadlock";
			}
		}

		// Token: 0x06019803 RID: 104451 RVA: 0x00937BF0 File Offset: 0x00935DF0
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
				this.DeadlockId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.AssociatedObjectId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.ResourceDescription = value;
				return;
			case 16:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
