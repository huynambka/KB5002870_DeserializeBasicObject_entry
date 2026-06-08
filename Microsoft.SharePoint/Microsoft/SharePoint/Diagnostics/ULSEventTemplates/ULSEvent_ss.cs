using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C5D RID: 11357
	internal sealed class ULSEvent_ss : ULSEvent
	{
		// Token: 0x0601BA2E RID: 113198 RVA: 0x0096B5AE File Offset: 0x009697AE
		public ULSEvent_ss(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA2F RID: 113199 RVA: 0x0096B5B8 File Offset: 0x009697B8
		public void Send(string string0, string string1)
		{
			base.Send(new object[] { string0, string1 });
		}
	}
}
