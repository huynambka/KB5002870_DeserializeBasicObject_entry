using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C58 RID: 11352
	internal sealed class ULSEvent_siiiii : ULSEvent
	{
		// Token: 0x0601BA24 RID: 113188 RVA: 0x0096B3F2 File Offset: 0x009695F2
		public ULSEvent_siiiii(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA25 RID: 113189 RVA: 0x0096B3FC File Offset: 0x009695FC
		public void Send(string string0, int int1, int int2, int int3, int int4, int int5)
		{
			base.Send(new object[] { string0, int1, int2, int3, int4, int5 });
		}
	}
}
