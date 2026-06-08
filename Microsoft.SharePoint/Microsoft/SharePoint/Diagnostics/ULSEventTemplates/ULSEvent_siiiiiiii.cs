using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C73 RID: 11379
	internal sealed class ULSEvent_siiiiiiii : ULSEvent
	{
		// Token: 0x0601BA5A RID: 113242 RVA: 0x0096BD94 File Offset: 0x00969F94
		public ULSEvent_siiiiiiii(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA5B RID: 113243 RVA: 0x0096BDA0 File Offset: 0x00969FA0
		public void Send(string string0, int int1, int int2, int int3, int int4, int int5, int int6, int int7, int int8)
		{
			base.Send(new object[] { string0, int1, int2, int3, int4, int5, int6, int7, int8 });
		}
	}
}
