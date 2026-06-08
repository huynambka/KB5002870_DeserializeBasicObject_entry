using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BAB RID: 11179
	internal sealed class LogreaderApplyFilterProc : SqlExtendedEvent
	{
		// Token: 0x17008956 RID: 35158
		// (get) Token: 0x0601AFEB RID: 110571 RVA: 0x009515EB File Offset: 0x0094F7EB
		// (set) Token: 0x0601AFEC RID: 110572 RVA: 0x009515F3 File Offset: 0x0094F7F3
		public ushort DbId { get; set; }

		// Token: 0x17008957 RID: 35159
		// (get) Token: 0x0601AFED RID: 110573 RVA: 0x009515FC File Offset: 0x0094F7FC
		// (set) Token: 0x0601AFEE RID: 110574 RVA: 0x00951604 File Offset: 0x0094F804
		public uint FilterProcId { get; set; }

		// Token: 0x17008958 RID: 35160
		// (get) Token: 0x0601AFEF RID: 110575 RVA: 0x0095160D File Offset: 0x0094F80D
		// (set) Token: 0x0601AFF0 RID: 110576 RVA: 0x00951615 File Offset: 0x0094F815
		public bool UseRow { get; set; }

		// Token: 0x17008959 RID: 35161
		// (get) Token: 0x0601AFF1 RID: 110577 RVA: 0x0095161E File Offset: 0x0094F81E
		// (set) Token: 0x0601AFF2 RID: 110578 RVA: 0x00951626 File Offset: 0x0094F826
		public string CurrentLsn { get; set; }

		// Token: 0x1700895A RID: 35162
		// (get) Token: 0x0601AFF3 RID: 110579 RVA: 0x0095162F File Offset: 0x0094F82F
		public override string EventName
		{
			get
			{
				return "sqlserver.logreader_apply_filter_proc";
			}
		}

		// Token: 0x0601AFF4 RID: 110580 RVA: 0x00951638 File Offset: 0x0094F838
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DbId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FilterProcId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.UseRow = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CurrentLsn = value;
				return;
			default:
				return;
			}
		}
	}
}
