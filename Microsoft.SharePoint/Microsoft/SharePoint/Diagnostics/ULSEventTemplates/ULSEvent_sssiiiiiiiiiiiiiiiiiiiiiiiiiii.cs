using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C62 RID: 11362
	internal sealed class ULSEvent_sssiiiiiiiiiiiiiiiiiiiiiiiiiii : ULSEvent
	{
		// Token: 0x0601BA38 RID: 113208 RVA: 0x0096B6BC File Offset: 0x009698BC
		public ULSEvent_sssiiiiiiiiiiiiiiiiiiiiiiiiiii(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA39 RID: 113209 RVA: 0x0096B6C8 File Offset: 0x009698C8
		public void Send(string string0, string string1, string string2, int int3, int int4, int int5, int int6, int int7, int int8, int int9, int int10, int int11, int int12, int int13, int int14, int int15, int int16, int int17, int int18, int int19, int int20, int int21, int int22, int int23, int int24, int int25, int int26, int int27, int int28, int int29)
		{
			base.Send(new object[]
			{
				string0, string1, string2, int3, int4, int5, int6, int7, int8, int9,
				int10, int11, int12, int13, int14, int15, int16, int17, int18, int19,
				int20, int21, int22, int23, int24, int25, int26, int27, int28, int29
			});
		}
	}
}
