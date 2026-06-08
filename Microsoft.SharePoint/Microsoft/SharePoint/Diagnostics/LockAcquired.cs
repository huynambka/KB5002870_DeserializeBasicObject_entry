using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B9F RID: 11167
	internal sealed class LockAcquired : SqlExtendedEvent
	{
		// Token: 0x17008900 RID: 35072
		// (get) Token: 0x0601AF33 RID: 110387 RVA: 0x0095094B File Offset: 0x0094EB4B
		// (set) Token: 0x0601AF34 RID: 110388 RVA: 0x00950953 File Offset: 0x0094EB53
		public SqlserverLockResourceType ResourceType { get; set; }

		// Token: 0x17008901 RID: 35073
		// (get) Token: 0x0601AF35 RID: 110389 RVA: 0x0095095C File Offset: 0x0094EB5C
		// (set) Token: 0x0601AF36 RID: 110390 RVA: 0x00950964 File Offset: 0x0094EB64
		public SqlserverLockMode Mode { get; set; }

		// Token: 0x17008902 RID: 35074
		// (get) Token: 0x0601AF37 RID: 110391 RVA: 0x0095096D File Offset: 0x0094EB6D
		// (set) Token: 0x0601AF38 RID: 110392 RVA: 0x00950975 File Offset: 0x0094EB75
		public SqlserverLockOwnerType OwnerType { get; set; }

		// Token: 0x17008903 RID: 35075
		// (get) Token: 0x0601AF39 RID: 110393 RVA: 0x0095097E File Offset: 0x0094EB7E
		// (set) Token: 0x0601AF3A RID: 110394 RVA: 0x00950986 File Offset: 0x0094EB86
		public long TransactionId { get; set; }

		// Token: 0x17008904 RID: 35076
		// (get) Token: 0x0601AF3B RID: 110395 RVA: 0x0095098F File Offset: 0x0094EB8F
		// (set) Token: 0x0601AF3C RID: 110396 RVA: 0x00950997 File Offset: 0x0094EB97
		public ushort DatabaseId { get; set; }

		// Token: 0x17008905 RID: 35077
		// (get) Token: 0x0601AF3D RID: 110397 RVA: 0x009509A0 File Offset: 0x0094EBA0
		// (set) Token: 0x0601AF3E RID: 110398 RVA: 0x009509A8 File Offset: 0x0094EBA8
		public long LockspaceWorkspaceId { get; set; }

		// Token: 0x17008906 RID: 35078
		// (get) Token: 0x0601AF3F RID: 110399 RVA: 0x009509B1 File Offset: 0x0094EBB1
		// (set) Token: 0x0601AF40 RID: 110400 RVA: 0x009509B9 File Offset: 0x0094EBB9
		public uint LockspaceSubId { get; set; }

		// Token: 0x17008907 RID: 35079
		// (get) Token: 0x0601AF41 RID: 110401 RVA: 0x009509C2 File Offset: 0x0094EBC2
		// (set) Token: 0x0601AF42 RID: 110402 RVA: 0x009509CA File Offset: 0x0094EBCA
		public uint LockspaceNestId { get; set; }

		// Token: 0x17008908 RID: 35080
		// (get) Token: 0x0601AF43 RID: 110403 RVA: 0x009509D3 File Offset: 0x0094EBD3
		// (set) Token: 0x0601AF44 RID: 110404 RVA: 0x009509DB File Offset: 0x0094EBDB
		public uint Resource0 { get; set; }

		// Token: 0x17008909 RID: 35081
		// (get) Token: 0x0601AF45 RID: 110405 RVA: 0x009509E4 File Offset: 0x0094EBE4
		// (set) Token: 0x0601AF46 RID: 110406 RVA: 0x009509EC File Offset: 0x0094EBEC
		public uint Resource1 { get; set; }

		// Token: 0x1700890A RID: 35082
		// (get) Token: 0x0601AF47 RID: 110407 RVA: 0x009509F5 File Offset: 0x0094EBF5
		// (set) Token: 0x0601AF48 RID: 110408 RVA: 0x009509FD File Offset: 0x0094EBFD
		public uint Resource2 { get; set; }

		// Token: 0x1700890B RID: 35083
		// (get) Token: 0x0601AF49 RID: 110409 RVA: 0x00950A06 File Offset: 0x0094EC06
		public override string EventName
		{
			get
			{
				return "sqlserver.lock_acquired";
			}
		}

		// Token: 0x0601AF4A RID: 110410 RVA: 0x00950A10 File Offset: 0x0094EC10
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
