using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002835 RID: 10293
	internal sealed class CrtOutOfMemoryRoutineExecuted : SqlDenaliExtendedEvent
	{
		// Token: 0x170075AD RID: 30125
		// (get) Token: 0x06018562 RID: 99682 RVA: 0x00923F3B File Offset: 0x0092213B
		// (set) Token: 0x06018563 RID: 99683 RVA: 0x00923F43 File Offset: 0x00922143
		public ulong Size { get; set; }

		// Token: 0x170075AE RID: 30126
		// (get) Token: 0x06018564 RID: 99684 RVA: 0x00923F4C File Offset: 0x0092214C
		public override string EventName
		{
			get
			{
				return "sqlos.crt_out_of_memory_routine_executed";
			}
		}

		// Token: 0x06018565 RID: 99685 RVA: 0x00923F54 File Offset: 0x00922154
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
