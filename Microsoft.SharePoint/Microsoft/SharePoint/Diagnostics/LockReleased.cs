using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BA1 RID: 11169
	internal sealed class LockReleased : SqlExtendedEvent
	{
		// Token: 0x17008919 RID: 35097
		// (get) Token: 0x0601AF67 RID: 110439 RVA: 0x00950D19 File Offset: 0x0094EF19
		// (set) Token: 0x0601AF68 RID: 110440 RVA: 0x00950D21 File Offset: 0x0094EF21
		public SqlserverLockResourceType ResourceType { get; set; }

		// Token: 0x1700891A RID: 35098
		// (get) Token: 0x0601AF69 RID: 110441 RVA: 0x00950D2A File Offset: 0x0094EF2A
		// (set) Token: 0x0601AF6A RID: 110442 RVA: 0x00950D32 File Offset: 0x0094EF32
		public SqlserverLockMode Mode { get; set; }

		// Token: 0x1700891B RID: 35099
		// (get) Token: 0x0601AF6B RID: 110443 RVA: 0x00950D3B File Offset: 0x0094EF3B
		// (set) Token: 0x0601AF6C RID: 110444 RVA: 0x00950D43 File Offset: 0x0094EF43
		public SqlserverLockOwnerType OwnerType { get; set; }

		// Token: 0x1700891C RID: 35100
		// (get) Token: 0x0601AF6D RID: 110445 RVA: 0x00950D4C File Offset: 0x0094EF4C
		// (set) Token: 0x0601AF6E RID: 110446 RVA: 0x00950D54 File Offset: 0x0094EF54
		public long TransactionId { get; set; }

		// Token: 0x1700891D RID: 35101
		// (get) Token: 0x0601AF6F RID: 110447 RVA: 0x00950D5D File Offset: 0x0094EF5D
		// (set) Token: 0x0601AF70 RID: 110448 RVA: 0x00950D65 File Offset: 0x0094EF65
		public ushort DatabaseId { get; set; }

		// Token: 0x1700891E RID: 35102
		// (get) Token: 0x0601AF71 RID: 110449 RVA: 0x00950D6E File Offset: 0x0094EF6E
		// (set) Token: 0x0601AF72 RID: 110450 RVA: 0x00950D76 File Offset: 0x0094EF76
		public long LockspaceWorkspaceId { get; set; }

		// Token: 0x1700891F RID: 35103
		// (get) Token: 0x0601AF73 RID: 110451 RVA: 0x00950D7F File Offset: 0x0094EF7F
		// (set) Token: 0x0601AF74 RID: 110452 RVA: 0x00950D87 File Offset: 0x0094EF87
		public uint LockspaceSubId { get; set; }

		// Token: 0x17008920 RID: 35104
		// (get) Token: 0x0601AF75 RID: 110453 RVA: 0x00950D90 File Offset: 0x0094EF90
		// (set) Token: 0x0601AF76 RID: 110454 RVA: 0x00950D98 File Offset: 0x0094EF98
		public uint LockspaceNestId { get; set; }

		// Token: 0x17008921 RID: 35105
		// (get) Token: 0x0601AF77 RID: 110455 RVA: 0x00950DA1 File Offset: 0x0094EFA1
		// (set) Token: 0x0601AF78 RID: 110456 RVA: 0x00950DA9 File Offset: 0x0094EFA9
		public uint Resource0 { get; set; }

		// Token: 0x17008922 RID: 35106
		// (get) Token: 0x0601AF79 RID: 110457 RVA: 0x00950DB2 File Offset: 0x0094EFB2
		// (set) Token: 0x0601AF7A RID: 110458 RVA: 0x00950DBA File Offset: 0x0094EFBA
		public uint Resource1 { get; set; }

		// Token: 0x17008923 RID: 35107
		// (get) Token: 0x0601AF7B RID: 110459 RVA: 0x00950DC3 File Offset: 0x0094EFC3
		// (set) Token: 0x0601AF7C RID: 110460 RVA: 0x00950DCB File Offset: 0x0094EFCB
		public uint Resource2 { get; set; }

		// Token: 0x17008924 RID: 35108
		// (get) Token: 0x0601AF7D RID: 110461 RVA: 0x00950DD4 File Offset: 0x0094EFD4
		public override string EventName
		{
			get
			{
				return "sqlserver.lock_released";
			}
		}

		// Token: 0x0601AF7E RID: 110462 RVA: 0x00950DDC File Offset: 0x0094EFDC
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
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.LockspaceWorkspaceId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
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
			default:
				return;
			}
		}
	}
}
