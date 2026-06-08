using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C67 RID: 11367
	internal sealed class ULSEvent_Dsssssii : ULSEvent
	{
		// Token: 0x0601BA42 RID: 113218 RVA: 0x0096B990 File Offset: 0x00969B90
		public ULSEvent_Dsssssii(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA43 RID: 113219 RVA: 0x0096B99C File Offset: 0x00969B9C
		public void Send(DateTime DateTime0, string string1, string string2, string string3, string string4, string string5, int int6, int int7)
		{
			base.Send(new object[] { DateTime0, string1, string2, string3, string4, string5, int6, int7 });
		}
	}
}
