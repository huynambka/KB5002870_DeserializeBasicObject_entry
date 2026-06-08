using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200299F RID: 10655
	internal sealed class LogCacheBufferRefcounterChange : SqlDenaliExtendedEvent
	{
		// Token: 0x17007EF7 RID: 32503
		// (get) Token: 0x06019960 RID: 104800 RVA: 0x009395A3 File Offset: 0x009377A3
		// (set) Token: 0x06019961 RID: 104801 RVA: 0x009395AB File Offset: 0x009377AB
		public uint DatabaseId { get; set; }

		// Token: 0x17007EF8 RID: 32504
		// (get) Token: 0x06019962 RID: 104802 RVA: 0x009395B4 File Offset: 0x009377B4
		// (set) Token: 0x06019963 RID: 104803 RVA: 0x009395BC File Offset: 0x009377BC
		public ulong StartLogBlockId { get; set; }

		// Token: 0x17007EF9 RID: 32505
		// (get) Token: 0x06019964 RID: 104804 RVA: 0x009395C5 File Offset: 0x009377C5
		// (set) Token: 0x06019965 RID: 104805 RVA: 0x009395CD File Offset: 0x009377CD
		public ulong LastLogBlockId { get; set; }

		// Token: 0x17007EFA RID: 32506
		// (get) Token: 0x06019966 RID: 104806 RVA: 0x009395D6 File Offset: 0x009377D6
		// (set) Token: 0x06019967 RID: 104807 RVA: 0x009395DE File Offset: 0x009377DE
		public ulong PrivateConsumerId { get; set; }

		// Token: 0x17007EFB RID: 32507
		// (get) Token: 0x06019968 RID: 104808 RVA: 0x009395E7 File Offset: 0x009377E7
		// (set) Token: 0x06019969 RID: 104809 RVA: 0x009395EF File Offset: 0x009377EF
		public byte ChangeType { get; set; }

		// Token: 0x17007EFC RID: 32508
		// (get) Token: 0x0601996A RID: 104810 RVA: 0x009395F8 File Offset: 0x009377F8
		public override string EventName
		{
			get
			{
				return "sqlserver.log_cache_buffer_refcounter_change";
			}
		}

		// Token: 0x0601996B RID: 104811 RVA: 0x00939600 File Offset: 0x00937800
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.StartLogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.LastLogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PrivateConsumerId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ChangeType = Convert.ToByte(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
