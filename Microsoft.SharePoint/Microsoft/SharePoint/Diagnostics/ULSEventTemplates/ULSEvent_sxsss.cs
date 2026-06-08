using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C87 RID: 11399
	internal sealed class ULSEvent_sxsss : ULSEvent
	{
		// Token: 0x0601BA82 RID: 113282 RVA: 0x0096C2E9 File Offset: 0x0096A4E9
		public ULSEvent_sxsss(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA83 RID: 113283 RVA: 0x0096C2F4 File Offset: 0x0096A4F4
		public void Send(string string0, int int1, string string2, string string3, string string4)
		{
			base.Send(new object[] { string0, int1, string2, string3, string4 });
		}
	}
}
