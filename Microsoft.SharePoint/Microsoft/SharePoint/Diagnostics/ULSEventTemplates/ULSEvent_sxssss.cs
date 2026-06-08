using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C88 RID: 11400
	internal sealed class ULSEvent_sxssss : ULSEvent
	{
		// Token: 0x0601BA84 RID: 113284 RVA: 0x0096C32A File Offset: 0x0096A52A
		public ULSEvent_sxssss(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA85 RID: 113285 RVA: 0x0096C334 File Offset: 0x0096A534
		public void Send(string string0, int int1, string string2, string string3, string string4, string string5)
		{
			base.Send(new object[] { string0, int1, string2, string3, string4, string5 });
		}
	}
}
