using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C81 RID: 11393
	internal sealed class ULSEvent_issi : ULSEvent
	{
		// Token: 0x0601BA76 RID: 113270 RVA: 0x0096C17B File Offset: 0x0096A37B
		public ULSEvent_issi(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA77 RID: 113271 RVA: 0x0096C184 File Offset: 0x0096A384
		public void Send(int int0, string string1, string string2, int int3)
		{
			base.Send(new object[] { int0, string1, string2, int3 });
		}
	}
}
