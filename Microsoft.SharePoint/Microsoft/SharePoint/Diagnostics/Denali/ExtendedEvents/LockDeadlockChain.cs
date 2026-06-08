using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002990 RID: 10640
	internal sealed class LockDeadlockChain : SqlDenaliExtendedEvent
	{
		// Token: 0x17007E51 RID: 32337
		// (get) Token: 0x06019805 RID: 104453 RVA: 0x00937D65 File Offset: 0x00935F65
		// (set) Token: 0x06019806 RID: 104454 RVA: 0x00937D6D File Offset: 0x00935F6D
		public SqlserverLockResourceType ResourceType { get; set; }

		// Token: 0x17007E52 RID: 32338
		// (get) Token: 0x06019807 RID: 104455 RVA: 0x00937D76 File Offset: 0x00935F76
		// (set) Token: 0x06019808 RID: 104456 RVA: 0x00937D7E File Offset: 0x00935F7E
		public SqlserverLockMode Mode { get; set; }

		// Token: 0x17007E53 RID: 32339
		// (get) Token: 0x06019809 RID: 104457 RVA: 0x00937D87 File Offset: 0x00935F87
		// (set) Token: 0x0601980A RID: 104458 RVA: 0x00937D8F File Offset: 0x00935F8F
		public SqlserverLockOwnerType OwnerType { get; set; }

		// Token: 0x17007E54 RID: 32340
		// (get) Token: 0x0601980B RID: 104459 RVA: 0x00937D98 File Offset: 0x00935F98
		// (set) Token: 0x0601980C RID: 104460 RVA: 0x00937DA0 File Offset: 0x00935FA0
		public long TransactionId { get; set; }

		// Token: 0x17007E55 RID: 32341
		// (get) Token: 0x0601980D RID: 104461 RVA: 0x00937DA9 File Offset: 0x00935FA9
		// (set) Token: 0x0601980E RID: 104462 RVA: 0x00937DB1 File Offset: 0x00935FB1
		public uint DatabaseId { get; set; }

		// Token: 0x17007E56 RID: 32342
		// (get) Token: 0x0601980F RID: 104463 RVA: 0x00937DBA File Offset: 0x00935FBA
		// (set) Token: 0x06019810 RID: 104464 RVA: 0x00937DC2 File Offset: 0x00935FC2
		public string LockspaceWorkspaceId { get; set; }

		// Token: 0x17007E57 RID: 32343
		// (get) Token: 0x06019811 RID: 104465 RVA: 0x00937DCB File Offset: 0x00935FCB
		// (set) Token: 0x06019812 RID: 104466 RVA: 0x00937DD3 File Offset: 0x00935FD3
		public uint LockspaceSubId { get; set; }

		// Token: 0x17007E58 RID: 32344
		// (get) Token: 0x06019813 RID: 104467 RVA: 0x00937DDC File Offset: 0x00935FDC
		// (set) Token: 0x06019814 RID: 104468 RVA: 0x00937DE4 File Offset: 0x00935FE4
		public uint LockspaceNestId { get; set; }

		// Token: 0x17007E59 RID: 32345
		// (get) Token: 0x06019815 RID: 104469 RVA: 0x00937DED File Offset: 0x00935FED
		// (set) Token: 0x06019816 RID: 104470 RVA: 0x00937DF5 File Offset: 0x00935FF5
		public uint Resource0 { get; set; }

		// Token: 0x17007E5A RID: 32346
		// (get) Token: 0x06019817 RID: 104471 RVA: 0x00937DFE File Offset: 0x00935FFE
		// (set) Token: 0x06019818 RID: 104472 RVA: 0x00937E06 File Offset: 0x00936006
		public uint Resource1 { get; set; }

		// Token: 0x17007E5B RID: 32347
		// (get) Token: 0x06019819 RID: 104473 RVA: 0x00937E0F File Offset: 0x0093600F
		// (set) Token: 0x0601981A RID: 104474 RVA: 0x00937E17 File Offset: 0x00936017
		public uint Resource2 { get; set; }

		// Token: 0x17007E5C RID: 32348
		// (get) Token: 0x0601981B RID: 104475 RVA: 0x00937E20 File Offset: 0x00936020
		// (set) Token: 0x0601981C RID: 104476 RVA: 0x00937E28 File Offset: 0x00936028
		public uint DeadlockId { get; set; }

		// Token: 0x17007E5D RID: 32349
		// (get) Token: 0x0601981D RID: 104477 RVA: 0x00937E31 File Offset: 0x00936031
		// (set) Token: 0x0601981E RID: 104478 RVA: 0x00937E39 File Offset: 0x00936039
		public int ObjectId { get; set; }

		// Token: 0x17007E5E RID: 32350
		// (get) Token: 0x0601981F RID: 104479 RVA: 0x00937E42 File Offset: 0x00936042
		// (set) Token: 0x06019820 RID: 104480 RVA: 0x00937E4A File Offset: 0x0093604A
		public ulong AssociatedObjectId { get; set; }

		// Token: 0x17007E5F RID: 32351
		// (get) Token: 0x06019821 RID: 104481 RVA: 0x00937E53 File Offset: 0x00936053
		// (set) Token: 0x06019822 RID: 104482 RVA: 0x00937E5B File Offset: 0x0093605B
		public short SessionId { get; set; }

		// Token: 0x17007E60 RID: 32352
		// (get) Token: 0x06019823 RID: 104483 RVA: 0x00937E64 File Offset: 0x00936064
		// (set) Token: 0x06019824 RID: 104484 RVA: 0x00937E6C File Offset: 0x0093606C
		public SqlserverResourceOwnerType ResourceOwnerType { get; set; }

		// Token: 0x17007E61 RID: 32353
		// (get) Token: 0x06019825 RID: 104485 RVA: 0x00937E75 File Offset: 0x00936075
		// (set) Token: 0x06019826 RID: 104486 RVA: 0x00937E7D File Offset: 0x0093607D
		public string ResourceDescription { get; set; }

		// Token: 0x17007E62 RID: 32354
		// (get) Token: 0x06019827 RID: 104487 RVA: 0x00937E86 File Offset: 0x00936086
		// (set) Token: 0x06019828 RID: 104488 RVA: 0x00937E8E File Offset: 0x0093608E
		public string DatabaseName { get; set; }

		// Token: 0x17007E63 RID: 32355
		// (get) Token: 0x06019829 RID: 104489 RVA: 0x00937E97 File Offset: 0x00936097
		public override string EventName
		{
			get
			{
				return "sqlserver.lock_deadlock_chain";
			}
		}

		// Token: 0x0601982A RID: 104490 RVA: 0x00937EA0 File Offset: 0x009360A0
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
				this.SessionId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.ResourceOwnerType = (SqlserverResourceOwnerType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.ResourceDescription = value;
				return;
			case 17:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
