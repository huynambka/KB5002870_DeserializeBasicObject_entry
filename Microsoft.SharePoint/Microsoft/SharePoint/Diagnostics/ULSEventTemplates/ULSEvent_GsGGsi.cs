using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C75 RID: 11381
	internal sealed class ULSEvent_GsGGsi : ULSEvent
	{
		// Token: 0x0601BA5E RID: 113246 RVA: 0x0096BE58 File Offset: 0x0096A058
		public ULSEvent_GsGGsi(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA5F RID: 113247 RVA: 0x0096BE64 File Offset: 0x0096A064
		public void Send(Guid Guid0, string string1, Guid Guid2, Guid Guid3, string string4, int int5)
		{
			base.Send(new object[] { Guid0, string1, Guid2, Guid3, string4, int5 });
		}
	}
}
