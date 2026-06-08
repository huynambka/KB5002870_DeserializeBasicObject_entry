using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C5C RID: 11356
	internal sealed class ULSEvent_siis : ULSEvent
	{
		// Token: 0x0601BA2C RID: 113196 RVA: 0x0096B56C File Offset: 0x0096976C
		public ULSEvent_siis(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA2D RID: 113197 RVA: 0x0096B578 File Offset: 0x00969778
		public void Send(string string0, int int1, int int2, string string3)
		{
			base.Send(new object[] { string0, int1, int2, string3 });
		}
	}
}
