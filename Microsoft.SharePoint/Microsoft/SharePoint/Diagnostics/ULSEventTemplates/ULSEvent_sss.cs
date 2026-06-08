using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C5E RID: 11358
	internal sealed class ULSEvent_sss : ULSEvent
	{
		// Token: 0x0601BA30 RID: 113200 RVA: 0x0096B5DB File Offset: 0x009697DB
		public ULSEvent_sss(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA31 RID: 113201 RVA: 0x0096B5E4 File Offset: 0x009697E4
		public void Send(string string0, string string1, string string2)
		{
			base.Send(new object[] { string0, string1, string2 });
		}
	}
}
