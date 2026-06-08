using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C7D RID: 11389
	internal sealed class ULSEvent_sx : ULSEvent
	{
		// Token: 0x0601BA6E RID: 113262 RVA: 0x0096C06C File Offset: 0x0096A26C
		public ULSEvent_sx(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA6F RID: 113263 RVA: 0x0096C078 File Offset: 0x0096A278
		public void Send(string string0, int int1)
		{
			base.Send(new object[] { string0, int1 });
		}
	}
}
