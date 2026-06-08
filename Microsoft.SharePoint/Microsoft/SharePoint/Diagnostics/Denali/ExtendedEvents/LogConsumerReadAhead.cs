using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029A2 RID: 10658
	internal sealed class LogConsumerReadAhead : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F06 RID: 32518
		// (get) Token: 0x06019981 RID: 104833 RVA: 0x009397DF File Offset: 0x009379DF
		// (set) Token: 0x06019982 RID: 104834 RVA: 0x009397E7 File Offset: 0x009379E7
		public uint DatabaseId { get; set; }

		// Token: 0x17007F07 RID: 32519
		// (get) Token: 0x06019983 RID: 104835 RVA: 0x009397F0 File Offset: 0x009379F0
		// (set) Token: 0x06019984 RID: 104836 RVA: 0x009397F8 File Offset: 0x009379F8
		public ulong ConsumerId { get; set; }

		// Token: 0x17007F08 RID: 32520
		// (get) Token: 0x06019985 RID: 104837 RVA: 0x00939801 File Offset: 0x00937A01
		// (set) Token: 0x06019986 RID: 104838 RVA: 0x00939809 File Offset: 0x00937A09
		public ulong LogBlockId { get; set; }

		// Token: 0x17007F09 RID: 32521
		// (get) Token: 0x06019987 RID: 104839 RVA: 0x00939812 File Offset: 0x00937A12
		public override string EventName
		{
			get
			{
				return "sqlserver.log_consumer_read_ahead";
			}
		}

		// Token: 0x06019988 RID: 104840 RVA: 0x0093981C File Offset: 0x00937A1C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ConsumerId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
