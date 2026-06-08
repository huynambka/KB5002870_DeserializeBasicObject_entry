using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B12 RID: 11026
	internal sealed class BrokerTransmissionObjectWorktableLoadBegin : SqlExtendedEvent
	{
		// Token: 0x17008631 RID: 34353
		// (get) Token: 0x0601A908 RID: 108808 RVA: 0x0094A146 File Offset: 0x00948346
		// (set) Token: 0x0601A909 RID: 108809 RVA: 0x0094A14E File Offset: 0x0094834E
		public ulong AsbId { get; set; }

		// Token: 0x17008632 RID: 34354
		// (get) Token: 0x0601A90A RID: 108810 RVA: 0x0094A157 File Offset: 0x00948357
		// (set) Token: 0x0601A90B RID: 108811 RVA: 0x0094A15F File Offset: 0x0094835F
		public uint DatabaseId { get; set; }

		// Token: 0x17008633 RID: 34355
		// (get) Token: 0x0601A90C RID: 108812 RVA: 0x0094A168 File Offset: 0x00948368
		// (set) Token: 0x0601A90D RID: 108813 RVA: 0x0094A170 File Offset: 0x00948370
		public bool InitiatorFlag { get; set; }

		// Token: 0x17008634 RID: 34356
		// (get) Token: 0x0601A90E RID: 108814 RVA: 0x0094A179 File Offset: 0x00948379
		// (set) Token: 0x0601A90F RID: 108815 RVA: 0x0094A181 File Offset: 0x00948381
		public ulong UniqueId { get; set; }

		// Token: 0x17008635 RID: 34357
		// (get) Token: 0x0601A910 RID: 108816 RVA: 0x0094A18A File Offset: 0x0094838A
		// (set) Token: 0x0601A911 RID: 108817 RVA: 0x0094A192 File Offset: 0x00948392
		public Guid DialogId { get; set; }

		// Token: 0x17008636 RID: 34358
		// (get) Token: 0x0601A912 RID: 108818 RVA: 0x0094A19B File Offset: 0x0094839B
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_object_worktable_load_begin";
			}
		}

		// Token: 0x0601A913 RID: 108819 RVA: 0x0094A1A4 File Offset: 0x009483A4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AsbId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.InitiatorFlag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.UniqueId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
