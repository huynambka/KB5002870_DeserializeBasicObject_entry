using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200290B RID: 10507
	internal sealed class FastloadcontextEnabled : SqlDenaliExtendedEvent
	{
		// Token: 0x17007AB3 RID: 31411
		// (get) Token: 0x06019044 RID: 102468 RVA: 0x0092F8B3 File Offset: 0x0092DAB3
		// (set) Token: 0x06019045 RID: 102469 RVA: 0x0092F8BB File Offset: 0x0092DABB
		public uint DatabaseId { get; set; }

		// Token: 0x17007AB4 RID: 31412
		// (get) Token: 0x06019046 RID: 102470 RVA: 0x0092F8C4 File Offset: 0x0092DAC4
		// (set) Token: 0x06019047 RID: 102471 RVA: 0x0092F8CC File Offset: 0x0092DACC
		public ulong RowsetId { get; set; }

		// Token: 0x17007AB5 RID: 31413
		// (get) Token: 0x06019048 RID: 102472 RVA: 0x0092F8D5 File Offset: 0x0092DAD5
		// (set) Token: 0x06019049 RID: 102473 RVA: 0x0092F8DD File Offset: 0x0092DADD
		public SqlserverFastloadctxState State { get; set; }

		// Token: 0x17007AB6 RID: 31414
		// (get) Token: 0x0601904A RID: 102474 RVA: 0x0092F8E6 File Offset: 0x0092DAE6
		public override string EventName
		{
			get
			{
				return "sqlserver.fastloadcontext_enabled";
			}
		}

		// Token: 0x0601904B RID: 102475 RVA: 0x0092F8F0 File Offset: 0x0092DAF0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.State = (SqlserverFastloadctxState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
