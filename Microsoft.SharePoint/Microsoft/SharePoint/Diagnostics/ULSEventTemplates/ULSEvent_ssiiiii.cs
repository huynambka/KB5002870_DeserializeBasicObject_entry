using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C72 RID: 11378
	internal sealed class ULSEvent_ssiiiii : ULSEvent
	{
		// Token: 0x0601BA58 RID: 113240 RVA: 0x0096BD35 File Offset: 0x00969F35
		public ULSEvent_ssiiiii(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA59 RID: 113241 RVA: 0x0096BD40 File Offset: 0x00969F40
		public void Send(string string0, string string1, int int2, int int3, int int4, int int5, int int6)
		{
			base.Send(new object[] { string0, string1, int2, int3, int4, int5, int6 });
		}
	}
}
