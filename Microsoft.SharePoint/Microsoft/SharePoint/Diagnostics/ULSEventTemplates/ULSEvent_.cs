using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C55 RID: 11349
	internal sealed class ULSEvent_ : ULSEvent
	{
		// Token: 0x0601BA1E RID: 113182 RVA: 0x0096B27C File Offset: 0x0096947C
		public ULSEvent_(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA1F RID: 113183 RVA: 0x0096B285 File Offset: 0x00969485
		public void Send()
		{
			base.Send(new object[0]);
		}
	}
}
