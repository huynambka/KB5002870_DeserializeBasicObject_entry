using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C5A RID: 11354
	internal sealed class ULSEvent_ssiiiiiiiiiiiiiis : ULSEvent
	{
		// Token: 0x0601BA28 RID: 113192 RVA: 0x0096B473 File Offset: 0x00969673
		public ULSEvent_ssiiiiiiiiiiiiiis(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA29 RID: 113193 RVA: 0x0096B47C File Offset: 0x0096967C
		public void Send(string string0, string string1, int int2, int int3, int int4, int int5, int int6, int int7, int int8, int int9, int int10, int int11, int int12, int int13, int int14, int int15, string string16)
		{
			base.Send(new object[]
			{
				string0, string1, int2, int3, int4, int5, int6, int7, int8, int9,
				int10, int11, int12, int13, int14, int15, string16
			});
		}
	}
}
