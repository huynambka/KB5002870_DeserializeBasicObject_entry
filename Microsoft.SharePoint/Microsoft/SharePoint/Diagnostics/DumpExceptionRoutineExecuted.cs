using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AD0 RID: 10960
	internal sealed class DumpExceptionRoutineExecuted : SqlExtendedEvent
	{
		// Token: 0x1700845A RID: 33882
		// (get) Token: 0x0601A518 RID: 107800 RVA: 0x00945BE7 File Offset: 0x00943DE7
		// (set) Token: 0x0601A519 RID: 107801 RVA: 0x00945BEF File Offset: 0x00943DEF
		public uint ExceptionCode { get; set; }

		// Token: 0x1700845B RID: 33883
		// (get) Token: 0x0601A51A RID: 107802 RVA: 0x00945BF8 File Offset: 0x00943DF8
		// (set) Token: 0x0601A51B RID: 107803 RVA: 0x00945C00 File Offset: 0x00943E00
		public long ExceptionAddress { get; set; }

		// Token: 0x1700845C RID: 33884
		// (get) Token: 0x0601A51C RID: 107804 RVA: 0x00945C09 File Offset: 0x00943E09
		public override string EventName
		{
			get
			{
				return "sqlos.dump_exception_routine_executed";
			}
		}

		// Token: 0x0601A51D RID: 107805 RVA: 0x00945C10 File Offset: 0x00943E10
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ExceptionCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ExceptionAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
