using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AD1 RID: 10961
	internal sealed class ExTerminatorCalled : SqlExtendedEvent
	{
		// Token: 0x1700845D RID: 33885
		// (get) Token: 0x0601A51F RID: 107807 RVA: 0x00945C59 File Offset: 0x00943E59
		// (set) Token: 0x0601A520 RID: 107808 RVA: 0x00945C61 File Offset: 0x00943E61
		public bool IsStackUnwind { get; set; }

		// Token: 0x1700845E RID: 33886
		// (get) Token: 0x0601A521 RID: 107809 RVA: 0x00945C6A File Offset: 0x00943E6A
		public override string EventName
		{
			get
			{
				return "sqlos.ex_terminator_called";
			}
		}

		// Token: 0x0601A522 RID: 107810 RVA: 0x00945C74 File Offset: 0x00943E74
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.IsStackUnwind = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
	}
}
