using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C5F RID: 11359
	internal sealed class ULSEvent_sssss : ULSEvent
	{
		// Token: 0x0601BA32 RID: 113202 RVA: 0x0096B60B File Offset: 0x0096980B
		public ULSEvent_sssss(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA33 RID: 113203 RVA: 0x0096B614 File Offset: 0x00969814
		public void Send(string string0, string string1, string string2, string string3, string string4)
		{
			base.Send(new object[] { string0, string1, string2, string3, string4 });
		}
	}
}
