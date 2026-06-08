using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002902 RID: 10498
	internal sealed class ErrorlogWritten : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A88 RID: 31368
		// (get) Token: 0x06018FE5 RID: 102373 RVA: 0x0092F2F3 File Offset: 0x0092D4F3
		// (set) Token: 0x06018FE6 RID: 102374 RVA: 0x0092F2FB File Offset: 0x0092D4FB
		public string Message { get; set; }

		// Token: 0x17007A89 RID: 31369
		// (get) Token: 0x06018FE7 RID: 102375 RVA: 0x0092F304 File Offset: 0x0092D504
		public override string EventName
		{
			get
			{
				return "sqlserver.errorlog_written";
			}
		}

		// Token: 0x06018FE8 RID: 102376 RVA: 0x0092F30C File Offset: 0x0092D50C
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
