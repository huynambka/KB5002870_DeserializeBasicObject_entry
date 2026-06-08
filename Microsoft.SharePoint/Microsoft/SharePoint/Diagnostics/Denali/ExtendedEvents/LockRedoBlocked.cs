using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002992 RID: 10642
	internal sealed class LockRedoBlocked : SqlDenaliExtendedEvent
	{
		// Token: 0x17007E77 RID: 32375
		// (get) Token: 0x06019853 RID: 104531 RVA: 0x009382EF File Offset: 0x009364EF
		// (set) Token: 0x06019854 RID: 104532 RVA: 0x009382F7 File Offset: 0x009364F7
		public SqlserverLockResourceType ResourceType { get; set; }

		// Token: 0x17007E78 RID: 32376
		// (get) Token: 0x06019855 RID: 104533 RVA: 0x00938300 File Offset: 0x00936500
		// (set) Token: 0x06019856 RID: 104534 RVA: 0x00938308 File Offset: 0x00936508
		public SqlserverLockMode Mode { get; set; }

		// Token: 0x17007E79 RID: 32377
		// (get) Token: 0x06019857 RID: 104535 RVA: 0x00938311 File Offset: 0x00936511
		// (set) Token: 0x06019858 RID: 104536 RVA: 0x00938319 File Offset: 0x00936519
		public SqlserverLockOwnerType OwnerType { get; set; }

		// Token: 0x17007E7A RID: 32378
		// (get) Token: 0x06019859 RID: 104537 RVA: 0x00938322 File Offset: 0x00936522
		// (set) Token: 0x0601985A RID: 104538 RVA: 0x0093832A File Offset: 0x0093652A
		public long TransactionId { get; set; }

		// Token: 0x17007E7B RID: 32379
		// (get) Token: 0x0601985B RID: 104539 RVA: 0x00938333 File Offset: 0x00936533
		// (set) Token: 0x0601985C RID: 104540 RVA: 0x0093833B File Offset: 0x0093653B
		public uint DatabaseId { get; set; }

		// Token: 0x17007E7C RID: 32380
		// (get) Token: 0x0601985D RID: 104541 RVA: 0x00938344 File Offset: 0x00936544
		// (set) Token: 0x0601985E RID: 104542 RVA: 0x0093834C File Offset: 0x0093654C
		public string LockspaceWorkspaceId { get; set; }

		// Token: 0x17007E7D RID: 32381
		// (get) Token: 0x0601985F RID: 104543 RVA: 0x00938355 File Offset: 0x00936555
		// (set) Token: 0x06019860 RID: 104544 RVA: 0x0093835D File Offset: 0x0093655D
		public uint LockspaceSubId { get; set; }

		// Token: 0x17007E7E RID: 32382
		// (get) Token: 0x06019861 RID: 104545 RVA: 0x00938366 File Offset: 0x00936566
		// (set) Token: 0x06019862 RID: 104546 RVA: 0x0093836E File Offset: 0x0093656E
		public uint LockspaceNestId { get; set; }

		// Token: 0x17007E7F RID: 32383
		// (get) Token: 0x06019863 RID: 104547 RVA: 0x00938377 File Offset: 0x00936577
		// (set) Token: 0x06019864 RID: 104548 RVA: 0x0093837F File Offset: 0x0093657F
		public uint Resource0 { get; set; }

		// Token: 0x17007E80 RID: 32384
		// (get) Token: 0x06019865 RID: 104549 RVA: 0x00938388 File Offset: 0x00936588
		// (set) Token: 0x06019866 RID: 104550 RVA: 0x00938390 File Offset: 0x00936590
		public uint Resource1 { get; set; }

		// Token: 0x17007E81 RID: 32385
		// (get) Token: 0x06019867 RID: 104551 RVA: 0x00938399 File Offset: 0x00936599
		// (set) Token: 0x06019868 RID: 104552 RVA: 0x009383A1 File Offset: 0x009365A1
		public uint Resource2 { get; set; }

		// Token: 0x17007E82 RID: 32386
		// (get) Token: 0x06019869 RID: 104553 RVA: 0x009383AA File Offset: 0x009365AA
		// (set) Token: 0x0601986A RID: 104554 RVA: 0x009383B2 File Offset: 0x009365B2
		public int ObjectId { get; set; }

		// Token: 0x17007E83 RID: 32387
		// (get) Token: 0x0601986B RID: 104555 RVA: 0x009383BB File Offset: 0x009365BB
		// (set) Token: 0x0601986C RID: 104556 RVA: 0x009383C3 File Offset: 0x009365C3
		public ulong AssociatedObjectId { get; set; }

		// Token: 0x17007E84 RID: 32388
		// (get) Token: 0x0601986D RID: 104557 RVA: 0x009383CC File Offset: 0x009365CC
		// (set) Token: 0x0601986E RID: 104558 RVA: 0x009383D4 File Offset: 0x009365D4
		public ulong Duration { get; set; }

		// Token: 0x17007E85 RID: 32389
		// (get) Token: 0x0601986F RID: 104559 RVA: 0x009383DD File Offset: 0x009365DD
		// (set) Token: 0x06019870 RID: 104560 RVA: 0x009383E5 File Offset: 0x009365E5
		public string ResourceDescription { get; set; }

		// Token: 0x17007E86 RID: 32390
		// (get) Token: 0x06019871 RID: 104561 RVA: 0x009383EE File Offset: 0x009365EE
		// (set) Token: 0x06019872 RID: 104562 RVA: 0x009383F6 File Offset: 0x009365F6
		public string DatabaseName { get; set; }

		// Token: 0x17007E87 RID: 32391
		// (get) Token: 0x06019873 RID: 104563 RVA: 0x009383FF File Offset: 0x009365FF
		public override string EventName
		{
			get
			{
				return "sqlserver.lock_redo_blocked";
			}
		}

		// Token: 0x06019874 RID: 104564 RVA: 0x00938408 File Offset: 0x00936608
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
