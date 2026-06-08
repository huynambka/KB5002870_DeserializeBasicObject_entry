using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C7B RID: 11387
	internal sealed class ULSEvent_sssx : ULSEvent
	{
		// Token: 0x0601BA6A RID: 113258 RVA: 0x0096BFFB File Offset: 0x0096A1FB
		public ULSEvent_sssx(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA6B RID: 113259 RVA: 0x0096C004 File Offset: 0x0096A204
		public void Send(string string0, string string1, string string2, int int3)
		{
			base.Send(new object[] { string0, string1, string2, int3 });
		}
	}
}
