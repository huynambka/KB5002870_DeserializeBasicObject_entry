using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C7C RID: 11388
	internal sealed class ULSEvent_ssx : ULSEvent
	{
		// Token: 0x0601BA6C RID: 113260 RVA: 0x0096C035 File Offset: 0x0096A235
		public ULSEvent_ssx(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA6D RID: 113261 RVA: 0x0096C040 File Offset: 0x0096A240
		public void Send(string string0, string string1, int int2)
		{
			base.Send(new object[] { string0, string1, int2 });
		}
	}
}
