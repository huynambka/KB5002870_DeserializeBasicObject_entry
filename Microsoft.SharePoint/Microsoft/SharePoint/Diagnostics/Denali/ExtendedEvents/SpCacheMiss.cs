using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A58 RID: 10840
	internal sealed class SpCacheMiss : SqlDenaliExtendedEvent
	{
		// Token: 0x170082EE RID: 33518
		// (get) Token: 0x0601A207 RID: 107015 RVA: 0x00942864 File Offset: 0x00940A64
		// (set) Token: 0x0601A208 RID: 107016 RVA: 0x0094286C File Offset: 0x00940A6C
		public uint DatabaseId { get; set; }

		// Token: 0x170082EF RID: 33519
		// (get) Token: 0x0601A209 RID: 107017 RVA: 0x00942875 File Offset: 0x00940A75
		// (set) Token: 0x0601A20A RID: 107018 RVA: 0x0094287D File Offset: 0x00940A7D
		public int ObjectId { get; set; }

		// Token: 0x170082F0 RID: 33520
		// (get) Token: 0x0601A20B RID: 107019 RVA: 0x00942886 File Offset: 0x00940A86
		// (set) Token: 0x0601A20C RID: 107020 RVA: 0x0094288E File Offset: 0x00940A8E
		public SqlserverObjectType ObjectType { get; set; }

		// Token: 0x170082F1 RID: 33521
		// (get) Token: 0x0601A20D RID: 107021 RVA: 0x00942897 File Offset: 0x00940A97
		// (set) Token: 0x0601A20E RID: 107022 RVA: 0x0094289F File Offset: 0x00940A9F
		public string CachedText { get; set; }

		// Token: 0x170082F2 RID: 33522
		// (get) Token: 0x0601A20F RID: 107023 RVA: 0x009428A8 File Offset: 0x00940AA8
		// (set) Token: 0x0601A210 RID: 107024 RVA: 0x009428B0 File Offset: 0x00940AB0
		public string ObjectName { get; set; }

		// Token: 0x170082F3 RID: 33523
		// (get) Token: 0x0601A211 RID: 107025 RVA: 0x009428B9 File Offset: 0x00940AB9
		// (set) Token: 0x0601A212 RID: 107026 RVA: 0x009428C1 File Offset: 0x00940AC1
		public string DatabaseName { get; set; }

		// Token: 0x170082F4 RID: 33524
		// (get) Token: 0x0601A213 RID: 107027 RVA: 0x009428CA File Offset: 0x00940ACA
		public override string EventName
		{
			get
			{
				return "sqlserver.sp_cache_miss";
			}
		}

		// Token: 0x0601A214 RID: 107028 RVA: 0x009428D4 File Offset: 0x00940AD4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ObjectType = (SqlserverObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CachedText = value;
				return;
			case 4:
				this.ObjectName = value;
				return;
			case 5:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
