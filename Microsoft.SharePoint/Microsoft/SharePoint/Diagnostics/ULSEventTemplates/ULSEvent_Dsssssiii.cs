using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C65 RID: 11365
	internal sealed class ULSEvent_Dsssssiii : ULSEvent
	{
		// Token: 0x0601BA3E RID: 113214 RVA: 0x0096B8E1 File Offset: 0x00969AE1
		public ULSEvent_Dsssssiii(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA3F RID: 113215 RVA: 0x0096B8EC File Offset: 0x00969AEC
		public void Send(DateTime DateTime0, string string1, string string2, string string3, string string4, string string5, int int6, int int7, int int8)
		{
			base.Send(new object[] { DateTime0, string1, string2, string3, string4, string5, int6, int7, int8 });
		}
	}
}
