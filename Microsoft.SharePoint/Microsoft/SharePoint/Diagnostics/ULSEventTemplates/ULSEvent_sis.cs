using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C82 RID: 11394
	internal sealed class ULSEvent_sis : ULSEvent
	{
		// Token: 0x0601BA78 RID: 113272 RVA: 0x0096C1BA File Offset: 0x0096A3BA
		public ULSEvent_sis(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA79 RID: 113273 RVA: 0x0096C1C4 File Offset: 0x0096A3C4
		public void Send(string string0, int int1, string string2)
		{
			base.Send(new object[] { string0, int1, string2 });
		}
	}
}
