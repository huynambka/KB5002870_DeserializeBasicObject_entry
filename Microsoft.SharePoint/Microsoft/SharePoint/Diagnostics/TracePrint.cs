using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BC6 RID: 11206
	internal sealed class TracePrint : SqlExtendedEvent
	{
		// Token: 0x17008A14 RID: 35348
		// (get) Token: 0x0601B182 RID: 110978 RVA: 0x0095322F File Offset: 0x0095142F
		// (set) Token: 0x0601B183 RID: 110979 RVA: 0x00953237 File Offset: 0x00951437
		public string Message { get; set; }

		// Token: 0x17008A15 RID: 35349
		// (get) Token: 0x0601B184 RID: 110980 RVA: 0x00953240 File Offset: 0x00951440
		public override string EventName
		{
			get
			{
				return "sqlserver.trace_print";
			}
		}

		// Token: 0x0601B185 RID: 110981 RVA: 0x00953248 File Offset: 0x00951448
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Message = value;
		}
	}
}
