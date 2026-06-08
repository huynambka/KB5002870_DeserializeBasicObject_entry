using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002861 RID: 10337
	internal sealed class SecurityHandlerRoutineExecuted : SqlDenaliExtendedEvent
	{
		// Token: 0x1700771D RID: 30493
		// (get) Token: 0x0601886E RID: 100462 RVA: 0x009274CA File Offset: 0x009256CA
		// (set) Token: 0x0601886F RID: 100463 RVA: 0x009274D2 File Offset: 0x009256D2
		public uint ErrorCode { get; set; }

		// Token: 0x1700771E RID: 30494
		// (get) Token: 0x06018870 RID: 100464 RVA: 0x009274DB File Offset: 0x009256DB
		public override string EventName
		{
			get
			{
				return "sqlos.security_handler_routine_executed";
			}
		}

		// Token: 0x06018871 RID: 100465 RVA: 0x009274E4 File Offset: 0x009256E4
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.ErrorCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
