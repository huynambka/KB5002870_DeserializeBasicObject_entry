using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BA0 RID: 11168
	internal sealed class LockDeadlock : SqlExtendedEvent
	{
		// Token: 0x1700890C RID: 35084
		// (get) Token: 0x0601AF4C RID: 110412 RVA: 0x00950B1F File Offset: 0x0094ED1F
		// (set) Token: 0x0601AF4D RID: 110413 RVA: 0x00950B27 File Offset: 0x0094ED27
		public SqlserverLockResourceType ResourceType { get; set; }

		// Token: 0x1700890D RID: 35085
		// (get) Token: 0x0601AF4E RID: 110414 RVA: 0x00950B30 File Offset: 0x0094ED30
		// (set) Token: 0x0601AF4F RID: 110415 RVA: 0x00950B38 File Offset: 0x0094ED38
		public SqlserverLockMode Mode { get; set; }

		// Token: 0x1700890E RID: 35086
		// (get) Token: 0x0601AF50 RID: 110416 RVA: 0x00950B41 File Offset: 0x0094ED41
		// (set) Token: 0x0601AF51 RID: 110417 RVA: 0x00950B49 File Offset: 0x0094ED49
		public SqlserverLockOwnerType OwnerType { get; set; }

		// Token: 0x1700890F RID: 35087
		// (get) Token: 0x0601AF52 RID: 110418 RVA: 0x00950B52 File Offset: 0x0094ED52
		// (set) Token: 0x0601AF53 RID: 110419 RVA: 0x00950B5A File Offset: 0x0094ED5A
		public long TransactionId { get; set; }

		// Token: 0x17008910 RID: 35088
		// (get) Token: 0x0601AF54 RID: 110420 RVA: 0x00950B63 File Offset: 0x0094ED63
		// (set) Token: 0x0601AF55 RID: 110421 RVA: 0x00950B6B File Offset: 0x0094ED6B
		public ushort DatabaseId { get; set; }

		// Token: 0x17008911 RID: 35089
		// (get) Token: 0x0601AF56 RID: 110422 RVA: 0x00950B74 File Offset: 0x0094ED74
		// (set) Token: 0x0601AF57 RID: 110423 RVA: 0x00950B7C File Offset: 0x0094ED7C
		public long LockspaceWorkspaceId { get; set; }

		// Token: 0x17008912 RID: 35090
		// (get) Token: 0x0601AF58 RID: 110424 RVA: 0x00950B85 File Offset: 0x0094ED85
		// (set) Token: 0x0601AF59 RID: 110425 RVA: 0x00950B8D File Offset: 0x0094ED8D
		public uint LockspaceSubId { get; set; }

		// Token: 0x17008913 RID: 35091
		// (get) Token: 0x0601AF5A RID: 110426 RVA: 0x00950B96 File Offset: 0x0094ED96
		// (set) Token: 0x0601AF5B RID: 110427 RVA: 0x00950B9E File Offset: 0x0094ED9E
		public uint LockspaceNestId { get; set; }

		// Token: 0x17008914 RID: 35092
		// (get) Token: 0x0601AF5C RID: 110428 RVA: 0x00950BA7 File Offset: 0x0094EDA7
		// (set) Token: 0x0601AF5D RID: 110429 RVA: 0x00950BAF File Offset: 0x0094EDAF
		public uint Resource0 { get; set; }

		// Token: 0x17008915 RID: 35093
		// (get) Token: 0x0601AF5E RID: 110430 RVA: 0x00950BB8 File Offset: 0x0094EDB8
		// (set) Token: 0x0601AF5F RID: 110431 RVA: 0x00950BC0 File Offset: 0x0094EDC0
		public uint Resource1 { get; set; }

		// Token: 0x17008916 RID: 35094
		// (get) Token: 0x0601AF60 RID: 110432 RVA: 0x00950BC9 File Offset: 0x0094EDC9
		// (set) Token: 0x0601AF61 RID: 110433 RVA: 0x00950BD1 File Offset: 0x0094EDD1
		public uint Resource2 { get; set; }

		// Token: 0x17008917 RID: 35095
		// (get) Token: 0x0601AF62 RID: 110434 RVA: 0x00950BDA File Offset: 0x0094EDDA
		// (set) Token: 0x0601AF63 RID: 110435 RVA: 0x00950BE2 File Offset: 0x0094EDE2
		public uint DeadlockId { get; set; }

		// Token: 0x17008918 RID: 35096
		// (get) Token: 0x0601AF64 RID: 110436 RVA: 0x00950BEB File Offset: 0x0094EDEB
		public override string EventName
		{
			get
			{
				return "sqlserver.lock_deadlock";
			}
		}

		// Token: 0x0601AF65 RID: 110437 RVA: 0x00950BF4 File Offset: 0x0094EDF4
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
			case 11:
				this.DeadlockId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
