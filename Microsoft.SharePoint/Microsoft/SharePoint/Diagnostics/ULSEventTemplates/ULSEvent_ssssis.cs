using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C6C RID: 11372
	internal sealed class ULSEvent_ssssis : ULSEvent
	{
		// Token: 0x0601BA4C RID: 113228 RVA: 0x0096BB82 File Offset: 0x00969D82
		public ULSEvent_ssssis(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA4D RID: 113229 RVA: 0x0096BB8C File Offset: 0x00969D8C
		public void Send(string string0, string string1, string string2, string string3, int int4, string string5)
		{
			base.Send(new object[] { string0, string1, string2, string3, int4, string5 });
		}
	}
}
