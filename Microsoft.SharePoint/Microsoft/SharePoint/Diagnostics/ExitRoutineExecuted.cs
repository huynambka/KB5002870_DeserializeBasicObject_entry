using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AD3 RID: 10963
	internal sealed class ExitRoutineExecuted : SqlExtendedEvent
	{
		// Token: 0x17008468 RID: 33896
		// (get) Token: 0x0601A537 RID: 107831 RVA: 0x00945DF8 File Offset: 0x00943FF8
		// (set) Token: 0x0601A538 RID: 107832 RVA: 0x00945E00 File Offset: 0x00944000
		public uint ExitCode { get; set; }

		// Token: 0x17008469 RID: 33897
		// (get) Token: 0x0601A539 RID: 107833 RVA: 0x00945E09 File Offset: 0x00944009
		public override string EventName
		{
			get
			{
				return "sqlos.exit_routine_executed";
			}
		}

		// Token: 0x0601A53A RID: 107834 RVA: 0x00945E10 File Offset: 0x00944010
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.ExitCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
