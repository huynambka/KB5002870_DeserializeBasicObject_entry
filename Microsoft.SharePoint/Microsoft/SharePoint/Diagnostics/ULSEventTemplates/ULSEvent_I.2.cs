using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C8B RID: 11403
	internal sealed class ULSEvent_I : ULSEvent
	{
		// Token: 0x0601BA8A RID: 113290 RVA: 0x0096C3D8 File Offset: 0x0096A5D8
		public ULSEvent_I(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA8B RID: 113291 RVA: 0x0096C3E4 File Offset: 0x0096A5E4
		public void Send(uint uint0)
		{
			base.Send(new object[] { uint0 });
		}
	}
}
