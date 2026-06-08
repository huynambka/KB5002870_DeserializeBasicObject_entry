using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AF0 RID: 10992
	internal sealed class SecurityHandlerRoutineExecuted : SqlExtendedEvent
	{
		// Token: 0x1700855D RID: 34141
		// (get) Token: 0x0601A73E RID: 108350 RVA: 0x00948294 File Offset: 0x00946494
		// (set) Token: 0x0601A73F RID: 108351 RVA: 0x0094829C File Offset: 0x0094649C
		public uint ErrorCode { get; set; }

		// Token: 0x1700855E RID: 34142
		// (get) Token: 0x0601A740 RID: 108352 RVA: 0x009482A5 File Offset: 0x009464A5
		public override string EventName
		{
			get
			{
				return "sqlos.security_handler_routine_executed";
			}
		}

		// Token: 0x0601A741 RID: 108353 RVA: 0x009482AC File Offset: 0x009464AC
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
