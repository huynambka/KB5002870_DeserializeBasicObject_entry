using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C78 RID: 11384
	internal sealed class ULSEvent_ix : ULSEvent
	{
		// Token: 0x0601BA64 RID: 113252 RVA: 0x0096BF30 File Offset: 0x0096A130
		public ULSEvent_ix(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA65 RID: 113253 RVA: 0x0096BF3C File Offset: 0x0096A13C
		public void Send(int int0, int int1)
		{
			base.Send(new object[] { int0, int1 });
		}
	}
}
