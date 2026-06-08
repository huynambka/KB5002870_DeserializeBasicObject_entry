using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028BE RID: 10430
	internal sealed class ColumnStoreObjectPoolHit : SqlDenaliExtendedEvent
	{
		// Token: 0x17007951 RID: 31057
		// (get) Token: 0x06018D33 RID: 101683 RVA: 0x0092C529 File Offset: 0x0092A729
		// (set) Token: 0x06018D34 RID: 101684 RVA: 0x0092C531 File Offset: 0x0092A731
		public SqlserverColumnstoreObjectType ObjectType { get; set; }

		// Token: 0x17007952 RID: 31058
		// (get) Token: 0x06018D35 RID: 101685 RVA: 0x0092C53A File Offset: 0x0092A73A
		// (set) Token: 0x06018D36 RID: 101686 RVA: 0x0092C542 File Offset: 0x0092A742
		public ulong DatabaseId { get; set; }

		// Token: 0x17007953 RID: 31059
		// (get) Token: 0x06018D37 RID: 101687 RVA: 0x0092C54B File Offset: 0x0092A74B
		// (set) Token: 0x06018D38 RID: 101688 RVA: 0x0092C553 File Offset: 0x0092A753
		public ulong HobtId { get; set; }

		// Token: 0x17007954 RID: 31060
		// (get) Token: 0x06018D39 RID: 101689 RVA: 0x0092C55C File Offset: 0x0092A75C
		// (set) Token: 0x06018D3A RID: 101690 RVA: 0x0092C564 File Offset: 0x0092A764
		public ulong ColumnId { get; set; }

		// Token: 0x17007955 RID: 31061
		// (get) Token: 0x06018D3B RID: 101691 RVA: 0x0092C56D File Offset: 0x0092A76D
		// (set) Token: 0x06018D3C RID: 101692 RVA: 0x0092C575 File Offset: 0x0092A775
		public ulong ObjectId { get; set; }

		// Token: 0x17007956 RID: 31062
		// (get) Token: 0x06018D3D RID: 101693 RVA: 0x0092C57E File Offset: 0x0092A77E
		public override string EventName
		{
			get
			{
				return "sqlserver.column_store_object_pool_hit";
			}
		}

		// Token: 0x06018D3E RID: 101694 RVA: 0x0092C588 File Offset: 0x0092A788
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ObjectType = (SqlserverColumnstoreObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.HobtId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ColumnId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ObjectId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
