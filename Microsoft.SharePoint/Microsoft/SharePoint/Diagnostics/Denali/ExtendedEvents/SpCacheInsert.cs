using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A57 RID: 10839
	internal sealed class SpCacheInsert : SqlDenaliExtendedEvent
	{
		// Token: 0x170082E6 RID: 33510
		// (get) Token: 0x0601A1F6 RID: 106998 RVA: 0x00942750 File Offset: 0x00940950
		// (set) Token: 0x0601A1F7 RID: 106999 RVA: 0x00942758 File Offset: 0x00940958
		public SqlserverObjectType ObjectType { get; set; }

		// Token: 0x170082E7 RID: 33511
		// (get) Token: 0x0601A1F8 RID: 107000 RVA: 0x00942761 File Offset: 0x00940961
		// (set) Token: 0x0601A1F9 RID: 107001 RVA: 0x00942769 File Offset: 0x00940969
		public uint DatabaseId { get; set; }

		// Token: 0x170082E8 RID: 33512
		// (get) Token: 0x0601A1FA RID: 107002 RVA: 0x00942772 File Offset: 0x00940972
		// (set) Token: 0x0601A1FB RID: 107003 RVA: 0x0094277A File Offset: 0x0094097A
		public int ObjectId { get; set; }

		// Token: 0x170082E9 RID: 33513
		// (get) Token: 0x0601A1FC RID: 107004 RVA: 0x00942783 File Offset: 0x00940983
		// (set) Token: 0x0601A1FD RID: 107005 RVA: 0x0094278B File Offset: 0x0094098B
		public string ObjectName { get; set; }

		// Token: 0x170082EA RID: 33514
		// (get) Token: 0x0601A1FE RID: 107006 RVA: 0x00942794 File Offset: 0x00940994
		// (set) Token: 0x0601A1FF RID: 107007 RVA: 0x0094279C File Offset: 0x0094099C
		public string CachedText { get; set; }

		// Token: 0x170082EB RID: 33515
		// (get) Token: 0x0601A200 RID: 107008 RVA: 0x009427A5 File Offset: 0x009409A5
		// (set) Token: 0x0601A201 RID: 107009 RVA: 0x009427AD File Offset: 0x009409AD
		public string DatabaseName { get; set; }

		// Token: 0x170082EC RID: 33516
		// (get) Token: 0x0601A202 RID: 107010 RVA: 0x009427B6 File Offset: 0x009409B6
		// (set) Token: 0x0601A203 RID: 107011 RVA: 0x009427BE File Offset: 0x009409BE
		public byte[] PlanHandle { get; set; }

		// Token: 0x170082ED RID: 33517
		// (get) Token: 0x0601A204 RID: 107012 RVA: 0x009427C7 File Offset: 0x009409C7
		public override string EventName
		{
			get
			{
				return "sqlserver.sp_cache_insert";
			}
		}

		// Token: 0x0601A205 RID: 107013 RVA: 0x009427D0 File Offset: 0x009409D0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ObjectType = (SqlserverObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ObjectName = value;
				return;
			case 4:
				this.CachedText = value;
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
