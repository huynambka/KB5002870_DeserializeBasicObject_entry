using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A59 RID: 10841
	internal sealed class SpCacheRemove : SqlDenaliExtendedEvent
	{
		// Token: 0x170082F5 RID: 33525
		// (get) Token: 0x0601A216 RID: 107030 RVA: 0x00942957 File Offset: 0x00940B57
		// (set) Token: 0x0601A217 RID: 107031 RVA: 0x0094295F File Offset: 0x00940B5F
		public SqlserverObjectType ObjectType { get; set; }

		// Token: 0x170082F6 RID: 33526
		// (get) Token: 0x0601A218 RID: 107032 RVA: 0x00942968 File Offset: 0x00940B68
		// (set) Token: 0x0601A219 RID: 107033 RVA: 0x00942970 File Offset: 0x00940B70
		public uint DatabaseId { get; set; }

		// Token: 0x170082F7 RID: 33527
		// (get) Token: 0x0601A21A RID: 107034 RVA: 0x00942979 File Offset: 0x00940B79
		// (set) Token: 0x0601A21B RID: 107035 RVA: 0x00942981 File Offset: 0x00940B81
		public int ObjectId { get; set; }

		// Token: 0x170082F8 RID: 33528
		// (get) Token: 0x0601A21C RID: 107036 RVA: 0x0094298A File Offset: 0x00940B8A
		// (set) Token: 0x0601A21D RID: 107037 RVA: 0x00942992 File Offset: 0x00940B92
		public SqlserverSpCacheRemoveMethod RemoveMethod { get; set; }

		// Token: 0x170082F9 RID: 33529
		// (get) Token: 0x0601A21E RID: 107038 RVA: 0x0094299B File Offset: 0x00940B9B
		// (set) Token: 0x0601A21F RID: 107039 RVA: 0x009429A3 File Offset: 0x00940BA3
		public string ObjectName { get; set; }

		// Token: 0x170082FA RID: 33530
		// (get) Token: 0x0601A220 RID: 107040 RVA: 0x009429AC File Offset: 0x00940BAC
		// (set) Token: 0x0601A221 RID: 107041 RVA: 0x009429B4 File Offset: 0x00940BB4
		public string CachedText { get; set; }

		// Token: 0x170082FB RID: 33531
		// (get) Token: 0x0601A222 RID: 107042 RVA: 0x009429BD File Offset: 0x00940BBD
		// (set) Token: 0x0601A223 RID: 107043 RVA: 0x009429C5 File Offset: 0x00940BC5
		public string DatabaseName { get; set; }

		// Token: 0x170082FC RID: 33532
		// (get) Token: 0x0601A224 RID: 107044 RVA: 0x009429CE File Offset: 0x00940BCE
		// (set) Token: 0x0601A225 RID: 107045 RVA: 0x009429D6 File Offset: 0x00940BD6
		public byte[] PlanHandle { get; set; }

		// Token: 0x170082FD RID: 33533
		// (get) Token: 0x0601A226 RID: 107046 RVA: 0x009429DF File Offset: 0x00940BDF
		public override string EventName
		{
			get
			{
				return "sqlserver.sp_cache_remove";
			}
		}

		// Token: 0x0601A227 RID: 107047 RVA: 0x009429E8 File Offset: 0x00940BE8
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
				this.RemoveMethod = (SqlserverSpCacheRemoveMethod)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ObjectName = value;
				return;
			case 5:
				this.CachedText = value;
				return;
			case 6:
				this.DatabaseName = value;
				return;
			case 7:
				this.PlanHandle = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
