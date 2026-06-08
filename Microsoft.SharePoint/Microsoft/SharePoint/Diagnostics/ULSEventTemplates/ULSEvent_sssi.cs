using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C71 RID: 11377
	internal sealed class ULSEvent_sssi : ULSEvent
	{
		// Token: 0x0601BA56 RID: 113238 RVA: 0x0096BCFA File Offset: 0x00969EFA
		public ULSEvent_sssi(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA57 RID: 113239 RVA: 0x0096BD04 File Offset: 0x00969F04
		public void Send(string string0, string string1, string string2, int int3)
		{
			base.Send(new object[] { string0, string1, string2, int3 });
		}
	}
}
