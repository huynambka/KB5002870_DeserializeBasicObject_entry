using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C5B RID: 11355
	internal sealed class ULSEvent_si : ULSEvent
	{
		// Token: 0x0601BA2A RID: 113194 RVA: 0x0096B538 File Offset: 0x00969738
		public ULSEvent_si(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA2B RID: 113195 RVA: 0x0096B544 File Offset: 0x00969744
		public void Send(string string0, int int1)
		{
			base.Send(new object[] { string0, int1 });
		}
	}
}
