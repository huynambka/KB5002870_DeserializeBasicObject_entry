using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C66 RID: 11366
	internal sealed class ULSEvent_ssssii : ULSEvent
	{
		// Token: 0x0601BA40 RID: 113216 RVA: 0x0096B946 File Offset: 0x00969B46
		public ULSEvent_ssssii(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA41 RID: 113217 RVA: 0x0096B950 File Offset: 0x00969B50
		public void Send(string string0, string string1, string string2, string string3, int int4, int int5)
		{
			base.Send(new object[] { string0, string1, string2, string3, int4, int5 });
		}
	}
}
