using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C6D RID: 11373
	internal sealed class ULSEvent_ssis : ULSEvent
	{
		// Token: 0x0601BA4E RID: 113230 RVA: 0x0096BBC7 File Offset: 0x00969DC7
		public ULSEvent_ssis(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA4F RID: 113231 RVA: 0x0096BBD0 File Offset: 0x00969DD0
		public void Send(string string0, string string1, int int2, string string3)
		{
			base.Send(new object[] { string0, string1, int2, string3 });
		}
	}
}
