using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C84 RID: 11396
	internal sealed class ULSEvent_ssxsis : ULSEvent
	{
		// Token: 0x0601BA7C RID: 113276 RVA: 0x0096C229 File Offset: 0x0096A429
		public ULSEvent_ssxsis(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA7D RID: 113277 RVA: 0x0096C234 File Offset: 0x0096A434
		public void Send(string string0, string string1, int int2, string string3, int int4, string string5)
		{
			base.Send(new object[] { string0, string1, int2, string3, int4, string5 });
		}
	}
}
