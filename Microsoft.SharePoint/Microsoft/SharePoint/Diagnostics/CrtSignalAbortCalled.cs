using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002ACE RID: 10958
	internal sealed class CrtSignalAbortCalled : SqlExtendedEvent
	{
		// Token: 0x17008454 RID: 33876
		// (get) Token: 0x0601A50A RID: 107786 RVA: 0x00945B05 File Offset: 0x00943D05
		// (set) Token: 0x0601A50B RID: 107787 RVA: 0x00945B0D File Offset: 0x00943D0D
		public int Signal { get; set; }

		// Token: 0x17008455 RID: 33877
		// (get) Token: 0x0601A50C RID: 107788 RVA: 0x00945B16 File Offset: 0x00943D16
		public override string EventName
		{
			get
			{
				return "sqlos.crt_signal_abort_called";
			}
		}

		// Token: 0x0601A50D RID: 107789 RVA: 0x00945B20 File Offset: 0x00943D20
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
