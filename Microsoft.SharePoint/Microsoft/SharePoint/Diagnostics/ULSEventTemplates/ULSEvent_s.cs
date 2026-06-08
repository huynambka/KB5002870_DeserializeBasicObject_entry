using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C59 RID: 11353
	internal sealed class ULSEvent_s : ULSEvent
	{
		// Token: 0x0601BA26 RID: 113190 RVA: 0x0096B44B File Offset: 0x0096964B
		public ULSEvent_s(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA27 RID: 113191 RVA: 0x0096B454 File Offset: 0x00969654
		public void Send(string string0)
		{
			base.Send(new object[] { string0 });
		}
	}
}
