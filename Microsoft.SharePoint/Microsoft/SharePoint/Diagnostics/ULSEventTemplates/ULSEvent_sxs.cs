using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C85 RID: 11397
	internal sealed class ULSEvent_sxs : ULSEvent
	{
		// Token: 0x0601BA7E RID: 113278 RVA: 0x0096C274 File Offset: 0x0096A474
		public ULSEvent_sxs(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA7F RID: 113279 RVA: 0x0096C280 File Offset: 0x0096A480
		public void Send(string string0, int int1, string string2)
		{
			base.Send(new object[] { string0, int1, string2 });
		}
	}
}
