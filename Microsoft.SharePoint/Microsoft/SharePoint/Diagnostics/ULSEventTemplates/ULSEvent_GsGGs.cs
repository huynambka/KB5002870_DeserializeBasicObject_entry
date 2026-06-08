using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C74 RID: 11380
	internal sealed class ULSEvent_GsGGs : ULSEvent
	{
		// Token: 0x0601BA5C RID: 113244 RVA: 0x0096BE0E File Offset: 0x0096A00E
		public ULSEvent_GsGGs(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA5D RID: 113245 RVA: 0x0096BE18 File Offset: 0x0096A018
		public void Send(Guid Guid0, string string1, Guid Guid2, Guid Guid3, string string4)
		{
			base.Send(new object[] { Guid0, string1, Guid2, Guid3, string4 });
		}
	}
}
