using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AE4 RID: 10980
	internal sealed class ProcessKilled : SqlExtendedEvent
	{
		// Token: 0x170084CE RID: 33998
		// (get) Token: 0x0601A614 RID: 108052 RVA: 0x00946D1B File Offset: 0x00944F1B
		// (set) Token: 0x0601A615 RID: 108053 RVA: 0x00946D23 File Offset: 0x00944F23
		public uint ExitCode { get; set; }

		// Token: 0x170084CF RID: 33999
		// (get) Token: 0x0601A616 RID: 108054 RVA: 0x00946D2C File Offset: 0x00944F2C
		public override string EventName
		{
			get
			{
				return "sqlos.process_killed";
			}
		}

		// Token: 0x0601A617 RID: 108055 RVA: 0x00946D34 File Offset: 0x00944F34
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
