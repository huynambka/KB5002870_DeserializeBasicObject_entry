using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C57 RID: 11351
	internal sealed class ULSEvent_ssiiiiii : ULSEvent
	{
		// Token: 0x0601BA22 RID: 113186 RVA: 0x0096B389 File Offset: 0x00969589
		public ULSEvent_ssiiiiii(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA23 RID: 113187 RVA: 0x0096B394 File Offset: 0x00969594
		public void Send(string string0, string string1, int int2, int int3, int int4, int int5, int int6, int int7)
		{
			base.Send(new object[] { string0, string1, int2, int3, int4, int5, int6, int7 });
		}
	}
}
