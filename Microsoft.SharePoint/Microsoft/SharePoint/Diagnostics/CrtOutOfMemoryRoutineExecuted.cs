using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002ACD RID: 10957
	internal sealed class CrtOutOfMemoryRoutineExecuted : SqlExtendedEvent
	{
		// Token: 0x17008452 RID: 33874
		// (get) Token: 0x0601A505 RID: 107781 RVA: 0x00945ABF File Offset: 0x00943CBF
		// (set) Token: 0x0601A506 RID: 107782 RVA: 0x00945AC7 File Offset: 0x00943CC7
		public ulong Size { get; set; }

		// Token: 0x17008453 RID: 33875
		// (get) Token: 0x0601A507 RID: 107783 RVA: 0x00945AD0 File Offset: 0x00943CD0
		public override string EventName
		{
			get
			{
				return "sqlos.crt_out_of_memory_routine_executed";
			}
		}

		// Token: 0x0601A508 RID: 107784 RVA: 0x00945AD8 File Offset: 0x00943CD8
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Size = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
