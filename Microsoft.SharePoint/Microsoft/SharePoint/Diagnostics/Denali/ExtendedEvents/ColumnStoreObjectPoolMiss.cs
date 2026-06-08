using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028BF RID: 10431
	internal sealed class ColumnStoreObjectPoolMiss : SqlDenaliExtendedEvent
	{
		// Token: 0x17007957 RID: 31063
		// (get) Token: 0x06018D40 RID: 101696 RVA: 0x0092C613 File Offset: 0x0092A813
		// (set) Token: 0x06018D41 RID: 101697 RVA: 0x0092C61B File Offset: 0x0092A81B
		public SqlserverColumnstoreObjectType ObjectType { get; set; }

		// Token: 0x17007958 RID: 31064
		// (get) Token: 0x06018D42 RID: 101698 RVA: 0x0092C624 File Offset: 0x0092A824
		// (set) Token: 0x06018D43 RID: 101699 RVA: 0x0092C62C File Offset: 0x0092A82C
		public ulong DatabaseId { get; set; }

		// Token: 0x17007959 RID: 31065
		// (get) Token: 0x06018D44 RID: 101700 RVA: 0x0092C635 File Offset: 0x0092A835
		// (set) Token: 0x06018D45 RID: 101701 RVA: 0x0092C63D File Offset: 0x0092A83D
		public ulong HobtId { get; set; }

		// Token: 0x1700795A RID: 31066
		// (get) Token: 0x06018D46 RID: 101702 RVA: 0x0092C646 File Offset: 0x0092A846
		// (set) Token: 0x06018D47 RID: 101703 RVA: 0x0092C64E File Offset: 0x0092A84E
		public ulong ColumnId { get; set; }

		// Token: 0x1700795B RID: 31067
		// (get) Token: 0x06018D48 RID: 101704 RVA: 0x0092C657 File Offset: 0x0092A857
		// (set) Token: 0x06018D49 RID: 101705 RVA: 0x0092C65F File Offset: 0x0092A85F
		public ulong ObjectId { get; set; }

		// Token: 0x1700795C RID: 31068
		// (get) Token: 0x06018D4A RID: 101706 RVA: 0x0092C668 File Offset: 0x0092A868
		public override string EventName
		{
			get
			{
				return "sqlserver.column_store_object_pool_miss";
			}
		}

		// Token: 0x06018D4B RID: 101707 RVA: 0x0092C670 File Offset: 0x0092A870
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
