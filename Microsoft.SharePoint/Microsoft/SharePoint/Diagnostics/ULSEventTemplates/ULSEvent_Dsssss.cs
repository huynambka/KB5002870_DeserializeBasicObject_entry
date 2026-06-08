using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C6E RID: 11374
	internal sealed class ULSEvent_Dsssss : ULSEvent
	{
		// Token: 0x0601BA50 RID: 113232 RVA: 0x0096BC01 File Offset: 0x00969E01
		public ULSEvent_Dsssss(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA51 RID: 113233 RVA: 0x0096BC0C File Offset: 0x00969E0C
		public void Send(DateTime DateTime0, string string1, string string2, string string3, string string4, string string5)
		{
			base.Send(new object[] { DateTime0, string1, string2, string3, string4, string5 });
		}
	}
}
