using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C8C RID: 11404
	internal sealed class ULSEvent_xs : ULSEvent
	{
		// Token: 0x0601BA8C RID: 113292 RVA: 0x0096C408 File Offset: 0x0096A608
		public ULSEvent_xs(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA8D RID: 113293 RVA: 0x0096C414 File Offset: 0x0096A614
		public void Send(int int0, string string1)
		{
			base.Send(new object[] { int0, string1 });
		}
	}
}
