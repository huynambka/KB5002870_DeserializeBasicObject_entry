using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C8A RID: 11402
	internal sealed class ULSEvent_i : ULSEvent
	{
		// Token: 0x0601BA88 RID: 113288 RVA: 0x0096C3A9 File Offset: 0x0096A5A9
		public ULSEvent_i(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA89 RID: 113289 RVA: 0x0096C3B4 File Offset: 0x0096A5B4
		public void Send(int int0)
		{
			base.Send(new object[] { int0 });
		}
	}
}
