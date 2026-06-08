using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002994 RID: 10644
	internal sealed class LockReleased : SqlDenaliExtendedEvent
	{
		// Token: 0x17007E99 RID: 32409
		// (get) Token: 0x06019899 RID: 104601 RVA: 0x009387DF File Offset: 0x009369DF
		// (set) Token: 0x0601989A RID: 104602 RVA: 0x009387E7 File Offset: 0x009369E7
		public SqlserverLockResourceType ResourceType { get; set; }

		// Token: 0x17007E9A RID: 32410
		// (get) Token: 0x0601989B RID: 104603 RVA: 0x009387F0 File Offset: 0x009369F0
		// (set) Token: 0x0601989C RID: 104604 RVA: 0x009387F8 File Offset: 0x009369F8
		public SqlserverLockMode Mode { get; set; }

		// Token: 0x17007E9B RID: 32411
		// (get) Token: 0x0601989D RID: 104605 RVA: 0x00938801 File Offset: 0x00936A01
		// (set) Token: 0x0601989E RID: 104606 RVA: 0x00938809 File Offset: 0x00936A09
		public SqlserverLockOwnerType OwnerType { get; set; }

		// Token: 0x17007E9C RID: 32412
		// (get) Token: 0x0601989F RID: 104607 RVA: 0x00938812 File Offset: 0x00936A12
		// (set) Token: 0x060198A0 RID: 104608 RVA: 0x0093881A File Offset: 0x00936A1A
		public long TransactionId { get; set; }

		// Token: 0x17007E9D RID: 32413
		// (get) Token: 0x060198A1 RID: 104609 RVA: 0x00938823 File Offset: 0x00936A23
		// (set) Token: 0x060198A2 RID: 104610 RVA: 0x0093882B File Offset: 0x00936A2B
		public uint DatabaseId { get; set; }

		// Token: 0x17007E9E RID: 32414
		// (get) Token: 0x060198A3 RID: 104611 RVA: 0x00938834 File Offset: 0x00936A34
		// (set) Token: 0x060198A4 RID: 104612 RVA: 0x0093883C File Offset: 0x00936A3C
		public string LockspaceWorkspaceId { get; set; }

		// Token: 0x17007E9F RID: 32415
		// (get) Token: 0x060198A5 RID: 104613 RVA: 0x00938845 File Offset: 0x00936A45
		// (set) Token: 0x060198A6 RID: 104614 RVA: 0x0093884D File Offset: 0x00936A4D
		public uint LockspaceSubId { get; set; }

		// Token: 0x17007EA0 RID: 32416
		// (get) Token: 0x060198A7 RID: 104615 RVA: 0x00938856 File Offset: 0x00936A56
		// (set) Token: 0x060198A8 RID: 104616 RVA: 0x0093885E File Offset: 0x00936A5E
		public uint LockspaceNestId { get; set; }

		// Token: 0x17007EA1 RID: 32417
		// (get) Token: 0x060198A9 RID: 104617 RVA: 0x00938867 File Offset: 0x00936A67
		// (set) Token: 0x060198AA RID: 104618 RVA: 0x0093886F File Offset: 0x00936A6F
		public uint Resource0 { get; set; }

		// Token: 0x17007EA2 RID: 32418
		// (get) Token: 0x060198AB RID: 104619 RVA: 0x00938878 File Offset: 0x00936A78
		// (set) Token: 0x060198AC RID: 104620 RVA: 0x00938880 File Offset: 0x00936A80
		public uint Resource1 { get; set; }

		// Token: 0x17007EA3 RID: 32419
		// (get) Token: 0x060198AD RID: 104621 RVA: 0x00938889 File Offset: 0x00936A89
		// (set) Token: 0x060198AE RID: 104622 RVA: 0x00938891 File Offset: 0x00936A91
		public uint Resource2 { get; set; }

		// Token: 0x17007EA4 RID: 32420
		// (get) Token: 0x060198AF RID: 104623 RVA: 0x0093889A File Offset: 0x00936A9A
		// (set) Token: 0x060198B0 RID: 104624 RVA: 0x009388A2 File Offset: 0x00936AA2
		public int ObjectId { get; set; }

		// Token: 0x17007EA5 RID: 32421
		// (get) Token: 0x060198B1 RID: 104625 RVA: 0x009388AB File Offset: 0x00936AAB
		// (set) Token: 0x060198B2 RID: 104626 RVA: 0x009388B3 File Offset: 0x00936AB3
		public ulong AssociatedObjectId { get; set; }

		// Token: 0x17007EA6 RID: 32422
		// (get) Token: 0x060198B3 RID: 104627 RVA: 0x009388BC File Offset: 0x00936ABC
		// (set) Token: 0x060198B4 RID: 104628 RVA: 0x009388C4 File Offset: 0x00936AC4
		public ulong Duration { get; set; }

		// Token: 0x17007EA7 RID: 32423
		// (get) Token: 0x060198B5 RID: 104629 RVA: 0x009388CD File Offset: 0x00936ACD
		// (set) Token: 0x060198B6 RID: 104630 RVA: 0x009388D5 File Offset: 0x00936AD5
		public string ResourceDescription { get; set; }

		// Token: 0x17007EA8 RID: 32424
		// (get) Token: 0x060198B7 RID: 104631 RVA: 0x009388DE File Offset: 0x00936ADE
		// (set) Token: 0x060198B8 RID: 104632 RVA: 0x009388E6 File Offset: 0x00936AE6
		public string DatabaseName { get; set; }

		// Token: 0x17007EA9 RID: 32425
		// (get) Token: 0x060198B9 RID: 104633 RVA: 0x009388EF File Offset: 0x00936AEF
		public override string EventName
		{
			get
			{
				return "sqlserver.lock_released";
			}
		}

		// Token: 0x060198BA RID: 104634 RVA: 0x009388F8 File Offset: 0x00936AF8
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
