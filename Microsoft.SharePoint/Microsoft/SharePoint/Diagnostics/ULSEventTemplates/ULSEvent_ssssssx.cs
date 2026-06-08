using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C79 RID: 11385
	internal sealed class ULSEvent_ssssssx : ULSEvent
	{
		// Token: 0x0601BA66 RID: 113254 RVA: 0x0096BF69 File Offset: 0x0096A169
		public ULSEvent_ssssssx(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA67 RID: 113255 RVA: 0x0096BF74 File Offset: 0x0096A174
		public void Send(string string0, string string1, string string2, string string3, string string4, string string5, int int6)
		{
			base.Send(new object[] { string0, string1, string2, string3, string4, string5, int6 });
		}
	}
}
