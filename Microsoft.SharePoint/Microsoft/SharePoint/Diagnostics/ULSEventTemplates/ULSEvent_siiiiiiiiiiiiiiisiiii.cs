using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C56 RID: 11350
	internal sealed class ULSEvent_siiiiiiiiiiiiiiisiiii : ULSEvent
	{
		// Token: 0x0601BA20 RID: 113184 RVA: 0x0096B293 File Offset: 0x00969493
		public ULSEvent_siiiiiiiiiiiiiiisiiii(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA21 RID: 113185 RVA: 0x0096B29C File Offset: 0x0096949C
		public void Send(string string0, int int1, int int2, int int3, int int4, int int5, int int6, int int7, int int8, int int9, int int10, int int11, int int12, int int13, int int14, int int15, string string16, int int17, int int18, int int19, int int20)
		{
			base.Send(new object[]
			{
				string0, int1, int2, int3, int4, int5, int6, int7, int8, int9,
				int10, int11, int12, int13, int14, int15, string16, int17, int18, int19,
				int20
			});
		}
	}
}
