using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002851 RID: 10321
	internal sealed class PageFreed : SqlDenaliExtendedEvent
	{
		// Token: 0x17007674 RID: 30324
		// (get) Token: 0x0601870C RID: 100108 RVA: 0x00925C03 File Offset: 0x00923E03
		// (set) Token: 0x0601870D RID: 100109 RVA: 0x00925C0B File Offset: 0x00923E0B
		public string WorkerAddress { get; set; }

		// Token: 0x17007675 RID: 30325
		// (get) Token: 0x0601870E RID: 100110 RVA: 0x00925C14 File Offset: 0x00923E14
		// (set) Token: 0x0601870F RID: 100111 RVA: 0x00925C1C File Offset: 0x00923E1C
		public ulong NumberPages { get; set; }

		// Token: 0x17007676 RID: 30326
		// (get) Token: 0x06018710 RID: 100112 RVA: 0x00925C25 File Offset: 0x00923E25
		// (set) Token: 0x06018711 RID: 100113 RVA: 0x00925C2D File Offset: 0x00923E2D
		public ulong PageSize { get; set; }

		// Token: 0x17007677 RID: 30327
		// (get) Token: 0x06018712 RID: 100114 RVA: 0x00925C36 File Offset: 0x00923E36
		// (set) Token: 0x06018713 RID: 100115 RVA: 0x00925C3E File Offset: 0x00923E3E
		public ulong PageLocation { get; set; }

		// Token: 0x17007678 RID: 30328
		// (get) Token: 0x06018714 RID: 100116 RVA: 0x00925C47 File Offset: 0x00923E47
		// (set) Token: 0x06018715 RID: 100117 RVA: 0x00925C4F File Offset: 0x00923E4F
		public SqlosPageAllocatorType AllocatorType { get; set; }

		// Token: 0x17007679 RID: 30329
		// (get) Token: 0x06018716 RID: 100118 RVA: 0x00925C58 File Offset: 0x00923E58
		// (set) Token: 0x06018717 RID: 100119 RVA: 0x00925C60 File Offset: 0x00923E60
		public uint PoolId { get; set; }

		// Token: 0x1700767A RID: 30330
		// (get) Token: 0x06018718 RID: 100120 RVA: 0x00925C69 File Offset: 0x00923E69
		// (set) Token: 0x06018719 RID: 100121 RVA: 0x00925C71 File Offset: 0x00923E71
		public string MemoryClerkAddress { get; set; }

		// Token: 0x1700767B RID: 30331
		// (get) Token: 0x0601871A RID: 100122 RVA: 0x00925C7A File Offset: 0x00923E7A
		// (set) Token: 0x0601871B RID: 100123 RVA: 0x00925C82 File Offset: 0x00923E82
		public string MemoryClerkName { get; set; }

		// Token: 0x1700767C RID: 30332
		// (get) Token: 0x0601871C RID: 100124 RVA: 0x00925C8B File Offset: 0x00923E8B
		public override string EventName
		{
			get
			{
				return "sqlos.page_freed";
			}
		}

		// Token: 0x0601871D RID: 100125 RVA: 0x00925C94 File Offset: 0x00923E94
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.WorkerAddress = value;
				return;
			case 1:
				this.NumberPages = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PageSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PageLocation = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.AllocatorType = (SqlosPageAllocatorType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.PoolId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.MemoryClerkAddress = value;
				return;
			case 7:
				this.MemoryClerkName = value;
				return;
			default:
				return;
			}
		}
	}
}
