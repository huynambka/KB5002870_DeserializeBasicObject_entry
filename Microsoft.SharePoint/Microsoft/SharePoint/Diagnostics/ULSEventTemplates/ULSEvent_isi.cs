using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C89 RID: 11401
	internal sealed class ULSEvent_isi : ULSEvent
	{
		// Token: 0x0601BA86 RID: 113286 RVA: 0x0096C36F File Offset: 0x0096A56F
		public ULSEvent_isi(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA87 RID: 113287 RVA: 0x0096C378 File Offset: 0x0096A578
		public void Send(int int0, string string1, int int2)
		{
			base.Send(new object[] { int0, string1, int2 });
		}
	}
}
