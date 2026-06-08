using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B8B RID: 11147
	internal sealed class FastloadcontextEnabled : SqlExtendedEvent
	{
		// Token: 0x17008859 RID: 34905
		// (get) Token: 0x0601ADD1 RID: 110033 RVA: 0x0094F15F File Offset: 0x0094D35F
		// (set) Token: 0x0601ADD2 RID: 110034 RVA: 0x0094F167 File Offset: 0x0094D367
		public uint DatabaseId { get; set; }

		// Token: 0x1700885A RID: 34906
		// (get) Token: 0x0601ADD3 RID: 110035 RVA: 0x0094F170 File Offset: 0x0094D370
		// (set) Token: 0x0601ADD4 RID: 110036 RVA: 0x0094F178 File Offset: 0x0094D378
		public ulong RowsetId { get; set; }

		// Token: 0x1700885B RID: 34907
		// (get) Token: 0x0601ADD5 RID: 110037 RVA: 0x0094F181 File Offset: 0x0094D381
		// (set) Token: 0x0601ADD6 RID: 110038 RVA: 0x0094F189 File Offset: 0x0094D389
		public SqlserverFastloadctxState State { get; set; }

		// Token: 0x1700885C RID: 34908
		// (get) Token: 0x0601ADD7 RID: 110039 RVA: 0x0094F192 File Offset: 0x0094D392
		public override string EventName
		{
			get
			{
				return "sqlserver.fastloadcontext_enabled";
			}
		}

		// Token: 0x0601ADD8 RID: 110040 RVA: 0x0094F19C File Offset: 0x0094D39C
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
