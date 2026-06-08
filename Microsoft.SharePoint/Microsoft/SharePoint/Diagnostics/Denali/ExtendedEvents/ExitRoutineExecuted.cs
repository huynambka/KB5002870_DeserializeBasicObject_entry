using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200283B RID: 10299
	internal sealed class ExitRoutineExecuted : SqlDenaliExtendedEvent
	{
		// Token: 0x170075C4 RID: 30148
		// (get) Token: 0x06018596 RID: 99734 RVA: 0x00924288 File Offset: 0x00922488
		// (set) Token: 0x06018597 RID: 99735 RVA: 0x00924290 File Offset: 0x00922490
		public uint ExitCode { get; set; }

		// Token: 0x170075C5 RID: 30149
		// (get) Token: 0x06018598 RID: 99736 RVA: 0x00924299 File Offset: 0x00922499
		public override string EventName
		{
			get
			{
				return "sqlos.exit_routine_executed";
			}
		}

		// Token: 0x06018599 RID: 99737 RVA: 0x009242A0 File Offset: 0x009224A0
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
