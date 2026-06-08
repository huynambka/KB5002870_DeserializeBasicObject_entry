using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002854 RID: 10324
	internal sealed class ProcessKilled : SqlDenaliExtendedEvent
	{
		// Token: 0x17007686 RID: 30342
		// (get) Token: 0x06018733 RID: 100147 RVA: 0x00925E77 File Offset: 0x00924077
		// (set) Token: 0x06018734 RID: 100148 RVA: 0x00925E7F File Offset: 0x0092407F
		public uint ExitCode { get; set; }

		// Token: 0x17007687 RID: 30343
		// (get) Token: 0x06018735 RID: 100149 RVA: 0x00925E88 File Offset: 0x00924088
		public override string EventName
		{
			get
			{
				return "sqlos.process_killed";
			}
		}

		// Token: 0x06018736 RID: 100150 RVA: 0x00925E90 File Offset: 0x00924090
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
