using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C80 RID: 11392
	internal sealed class ULSEvent_isssi : ULSEvent
	{
		// Token: 0x0601BA74 RID: 113268 RVA: 0x0096C136 File Offset: 0x0096A336
		public ULSEvent_isssi(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA75 RID: 113269 RVA: 0x0096C140 File Offset: 0x0096A340
		public void Send(int int0, string string1, string string2, string string3, int int4)
		{
			base.Send(new object[] { int0, string1, string2, string3, int4 });
		}
	}
}
