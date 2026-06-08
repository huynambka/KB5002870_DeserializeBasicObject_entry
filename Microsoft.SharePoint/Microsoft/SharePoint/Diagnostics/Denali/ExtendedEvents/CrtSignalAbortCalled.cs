using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002836 RID: 10294
	internal sealed class CrtSignalAbortCalled : SqlDenaliExtendedEvent
	{
		// Token: 0x170075AF RID: 30127
		// (get) Token: 0x06018567 RID: 99687 RVA: 0x00923F81 File Offset: 0x00922181
		// (set) Token: 0x06018568 RID: 99688 RVA: 0x00923F89 File Offset: 0x00922189
		public int Signal { get; set; }

		// Token: 0x170075B0 RID: 30128
		// (get) Token: 0x06018569 RID: 99689 RVA: 0x00923F92 File Offset: 0x00922192
		public override string EventName
		{
			get
			{
				return "sqlos.crt_signal_abort_called";
			}
		}

		// Token: 0x0601856A RID: 99690 RVA: 0x00923F9C File Offset: 0x0092219C
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Signal = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
