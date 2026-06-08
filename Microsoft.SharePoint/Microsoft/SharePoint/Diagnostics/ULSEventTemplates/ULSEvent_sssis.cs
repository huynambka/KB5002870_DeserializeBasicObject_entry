using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C6B RID: 11371
	internal sealed class ULSEvent_sssis : ULSEvent
	{
		// Token: 0x0601BA4A RID: 113226 RVA: 0x0096BB43 File Offset: 0x00969D43
		public ULSEvent_sssis(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA4B RID: 113227 RVA: 0x0096BB4C File Offset: 0x00969D4C
		public void Send(string string0, string string1, string string2, int int3, string string4)
		{
			base.Send(new object[] { string0, string1, string2, int3, string4 });
		}
	}
}
