using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C83 RID: 11395
	internal sealed class ULSEvent_DD : ULSEvent
	{
		// Token: 0x0601BA7A RID: 113274 RVA: 0x0096C1F0 File Offset: 0x0096A3F0
		public ULSEvent_DD(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA7B RID: 113275 RVA: 0x0096C1FC File Offset: 0x0096A3FC
		public void Send(DateTime DateTime0, DateTime DateTime1)
		{
			base.Send(new object[] { DateTime0, DateTime1 });
		}
	}
}
