using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C7E RID: 11390
	internal sealed class ULSEvent_x : ULSEvent
	{
		// Token: 0x0601BA70 RID: 113264 RVA: 0x0096C0A0 File Offset: 0x0096A2A0
		public ULSEvent_x(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA71 RID: 113265 RVA: 0x0096C0AC File Offset: 0x0096A2AC
		public void Send(int int0)
		{
			base.Send(new object[] { int0 });
		}
	}
}
