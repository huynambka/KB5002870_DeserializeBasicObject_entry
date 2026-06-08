using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A56 RID: 10838
	internal sealed class SpCacheHit : SqlDenaliExtendedEvent
	{
		// Token: 0x170082DE RID: 33502
		// (get) Token: 0x0601A1E5 RID: 106981 RVA: 0x0094263D File Offset: 0x0094083D
		// (set) Token: 0x0601A1E6 RID: 106982 RVA: 0x00942645 File Offset: 0x00940845
		public uint DatabaseId { get; set; }

		// Token: 0x170082DF RID: 33503
		// (get) Token: 0x0601A1E7 RID: 106983 RVA: 0x0094264E File Offset: 0x0094084E
		// (set) Token: 0x0601A1E8 RID: 106984 RVA: 0x00942656 File Offset: 0x00940856
		public int ObjectId { get; set; }

		// Token: 0x170082E0 RID: 33504
		// (get) Token: 0x0601A1E9 RID: 106985 RVA: 0x0094265F File Offset: 0x0094085F
		// (set) Token: 0x0601A1EA RID: 106986 RVA: 0x00942667 File Offset: 0x00940867
		public SqlserverObjectType ObjectType { get; set; }

		// Token: 0x170082E1 RID: 33505
		// (get) Token: 0x0601A1EB RID: 106987 RVA: 0x00942670 File Offset: 0x00940870
		// (set) Token: 0x0601A1EC RID: 106988 RVA: 0x00942678 File Offset: 0x00940878
		public string CachedText { get; set; }

		// Token: 0x170082E2 RID: 33506
		// (get) Token: 0x0601A1ED RID: 106989 RVA: 0x00942681 File Offset: 0x00940881
		// (set) Token: 0x0601A1EE RID: 106990 RVA: 0x00942689 File Offset: 0x00940889
		public string ObjectName { get; set; }

		// Token: 0x170082E3 RID: 33507
		// (get) Token: 0x0601A1EF RID: 106991 RVA: 0x00942692 File Offset: 0x00940892
		// (set) Token: 0x0601A1F0 RID: 106992 RVA: 0x0094269A File Offset: 0x0094089A
		public string DatabaseName { get; set; }

		// Token: 0x170082E4 RID: 33508
		// (get) Token: 0x0601A1F1 RID: 106993 RVA: 0x009426A3 File Offset: 0x009408A3
		// (set) Token: 0x0601A1F2 RID: 106994 RVA: 0x009426AB File Offset: 0x009408AB
		public byte[] PlanHandle { get; set; }

		// Token: 0x170082E5 RID: 33509
		// (get) Token: 0x0601A1F3 RID: 106995 RVA: 0x009426B4 File Offset: 0x009408B4
		public override string EventName
		{
			get
			{
				return "sqlserver.sp_cache_hit";
			}
		}

		// Token: 0x0601A1F4 RID: 106996 RVA: 0x009426BC File Offset: 0x009408BC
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
			case 6:
				this.PlanHandle = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
