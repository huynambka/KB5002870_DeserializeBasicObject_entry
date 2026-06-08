using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B88 RID: 11144
	internal sealed class ErrorlogWritten : SqlExtendedEvent
	{
		// Token: 0x17008852 RID: 34898
		// (get) Token: 0x0601ADC0 RID: 110016 RVA: 0x0094F072 File Offset: 0x0094D272
		// (set) Token: 0x0601ADC1 RID: 110017 RVA: 0x0094F07A File Offset: 0x0094D27A
		public string Message { get; set; }

		// Token: 0x17008853 RID: 34899
		// (get) Token: 0x0601ADC2 RID: 110018 RVA: 0x0094F083 File Offset: 0x0094D283
		public override string EventName
		{
			get
			{
				return "sqlserver.errorlog_written";
			}
		}

		// Token: 0x0601ADC3 RID: 110019 RVA: 0x0094F08C File Offset: 0x0094D28C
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
